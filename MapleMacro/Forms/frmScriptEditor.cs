using AutoHotkey.Interop;
using log4net;
using MapleMacro.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Automation;
using System.Windows.Forms;

namespace MapleMacro
{
    public partial class frmScriptEditor : Form
    {
        #region 引用Win32
        [DllImport("User32.dll")]
        private static extern bool ShowWindowAsync(IntPtr hWnd, int cmdShow);
        [DllImport("user32.dll")]
        private static extern bool PostMessage(IntPtr hWnd, uint message, IntPtr wParam, IntPtr lParam);
        [DllImport("user32.dll")]
        private static extern bool IsIconic(IntPtr hWnd);
        [DllImport("user32.dll")]
        private static extern bool IsWindowVisible(IntPtr hWnd);
        [DllImport("user32.dll")]
        private static extern bool SetForegroundWindow(IntPtr hWnd);
        [DllImport("user32.dll")]
        private static extern IntPtr GetForegroundWindow();
        [DllImport("user32.dll", SetLastError = true)]
        public static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);

        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern int GetWindowText(IntPtr hWnd, StringBuilder lpString, int nMaxCount);
        private const uint WmSysCommand = 0x0112;
        private const int ScRestore = 0xF120;
        private const int SwShow = 5;
        private const int SwRestore = 9;
        private const string BringTargetForwardSetting = "BringTargetForward";
        private const string TargetWindowLostMessage = "找不到原本鎖定的目標視窗，腳本已停止。請重新鎖定視窗後再執行。";
        #endregion

        #region 欄位
        double waitSeconds = 0;
        public string scriptFileName = string.Empty;
        public string ScriptFilePath = string.Empty;
        private IntPtr targetWindow;
        private uint targetProcessId;
        string keyType = string.Empty;
        private CancellationTokenSource scriptCancellation;
        public bool IsScriptRun => scriptCancellation != null;
        public DateTime WaitUntil { get; private set; }
        public DateTime NextRunTime;
        public DateTime EndTime;
        System.Windows.Rect WindowRect;
        private AutoHotkeyEngine ahk;
        public ScriptCommand CurrentCommand = new ScriptCommand();
        public ScriptCommand NextCommand = new ScriptCommand();
        public BindingList<ScriptCommand> Commands = new BindingList<ScriptCommand>();
        ILog log;
        private readonly MainForm mainForm;
        #endregion
        #region 初始化與位置
        public frmScriptEditor(MainForm owner)
        {
            InitializeComponent();
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;

            WindowSnap.Attach(this);
            labCaption.MouseDown += panelTitleBar_MouseDown;
            dgvCommand.AutoGenerateColumns = false;
            dgvCommand.DataSource = Commands;
            foreach (var button in new[] { btnMoveUp, btnMoveDown, btnRemove })
                button.Enabled = false;
            dgvCommand.SelectionChanged += (sender, args) => RefreshCommandActions();
            dgvCommand.MouseClick += dgvCommand_MouseClick;
            mainForm = owner;
            this.Icon = Resources.Icon;
            //滑鼠點擊事件處理
            MouseHook.MouseClick += MouseHook_MouseClick;
            FormClosed += (sender, args) =>
            {
                StopScript();
                MouseHook.MouseClick -= MouseHook_MouseClick;
                StopWindowSelection();
            };
            log = mainForm.log;
            targetAvailabilityTimer = new System.Windows.Forms.Timer(components) { Interval = 350 };
            targetAvailabilityTimer.Tick += (sender, args) =>
            {
                if (targetWindow != IntPtr.Zero && !HasTargetWindow())
                    ClearTargetWindow();
            };
            IniSettings.BindField("HotKeys", "設定座標", txtSetPoint);
            chbBringTargetForward.Checked = IniSettings.ReadBool("Editor", BringTargetForwardSetting, true);
            chbBringTargetForward.CheckedChanged += (sender, args) =>
                IniSettings.Set("Editor", BringTargetForwardSetting, chbBringTargetForward.Checked.ToString());
        }

        private void frmScriptEditor_Load(object sender, EventArgs e)
        {
            try
            {
                SetInitialLocation();
                cmbMouseType.SelectedIndex = 0;
                cmbKeyType.SelectedIndex = 0;
                RefreshWindowOptions();

            }
            catch (Exception ex)
            {
                log.Error(ex);
                AppPrompt.Show(this, ex.Message, "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        internal void RestorePreviousScript()
        {
            try
            {
                if (File.Exists(IniSettings.LastScript))
                {
                    if (AppPrompt.Show(mainForm, "是否恢復上一次使用的腳本?", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                    {
                        OpenScript(IniSettings.LastScript);
                    }
                    else
                    {
                        IniSettings.SaveLastScripts(null);
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error(ex);
                AppPrompt.Show(this, ex.Message, "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetInitialLocation()
        {
            Rectangle area = Screen.FromControl(mainForm).WorkingArea;
            int right = mainForm.Right + WindowSnap.SnapGap;
            int left = mainForm.Left - Width - WindowSnap.SnapGap;
            int x = right + Width <= area.Right ? right : left >= area.Left ? left : right;
            WindowLayout.FitToWorkingArea(this, area, new Point(x, mainForm.Top));
        }

        internal void FitCommandPanel()
        {
            Rectangle area = Screen.FromControl(this).WorkingArea;
            int extraHeight = commandEditor.Height + panelAddCommand.Padding.Vertical - panelAddCommand.ClientSize.Height;
            if (extraHeight > 0 && Height < area.Height)
            {
                Height += Math.Min(extraHeight, area.Height - Height);
                WindowLayout.FitToWorkingArea(this, area, Location);
            }
        }

        #endregion

        #region 鎖定視窗相關

        private void MouseHook_MouseClick(object sender, MouseEventArgs e)
        {
            if (selectingWindow)
                selectedWindow = GetAncestor(WindowFromPoint(e.Location), 2);
        }

        [DllImport("user32.dll")]
        private static extern IntPtr WindowFromPoint(Point point);

        [DllImport("user32.dll")]
        private static extern IntPtr GetAncestor(IntPtr window, uint flags);

        [DllImport("user32.dll")]
        private static extern short GetAsyncKeyState(int key);

        private void tmrFindWindow_Tick(object sender, EventArgs e)
        {
            if (!selectingWindow)
                return;
            if ((GetAsyncKeyState((int)Keys.Escape) & 0x8000) != 0)
            {
                StopWindowSelection();
                return;
            }
            selectionHint?.Follow(MouseInput.CurrentPosition());
            if (selectedWindow != IntPtr.Zero)
            {
                IntPtr candidate = selectedWindow;
                selectedWindow = IntPtr.Zero;
                AcceptWindowSelection(candidate);
            }
        }

        private bool AcceptWindowSelection(IntPtr candidate)
        {
            var title = new StringBuilder(256);
            if (!selectingWindow || candidate == IntPtr.Zero ||
                GetWindowThreadProcessId(candidate, out uint processId) == 0 || processId == currentProcessId ||
                GetWindowText(candidate, title, title.Capacity) == 0)
                return false;

            try
            {
                using (var process = Process.GetProcessById((int)processId))
                    SetTargetWindow(candidate, processId, process.ProcessName);
                StopWindowSelection();
                return true;
            }
            catch (ArgumentException)
            {
                // The candidate closed before it could be locked.
                return false;
            }
        }

        private static readonly uint currentProcessId = GetCurrentProcessId();

        [DllImport("kernel32.dll")]
        private static extern uint GetCurrentProcessId();

        private void SetTargetWindow(IntPtr handle, uint processId, string name)
        {
            if (targetWindow != handle && chbLockPoint.Checked)
                ClearCapturedCoordinates();
            targetWindow = handle;
            targetAvailabilityTimer?.Start();
            targetProcessId = processId;
            txtWindowName.Text = name;
            RefreshWindowOptions();
        }

        // 同時檢查 HWND 與程序 ID，避免使用已失效或被其他程序重用的控制代碼。
        private bool HasTargetWindow() =>
            targetWindow != IntPtr.Zero &&
            GetWindowThreadProcessId(targetWindow, out uint processId) != 0 && processId == targetProcessId;

        private readonly System.Windows.Forms.Timer targetAvailabilityTimer;
        private bool selectingWindow;
        internal bool IsSelectingWindow => selectingWindow;
        private IntPtr selectedWindow;
        private FormWindowState previousMainState;
        private FormWindowState previousEditorState;
        private frmWindowSelectionHint selectionHint;

        private void btnLock_Click(object sender, EventArgs e)
        {
            if (selectingWindow)
            {
                StopWindowSelection();
                return;
            }
            if (!MouseHook.Start())
            {
                AppPrompt.Show(this, "Windows 無法啟用滑鼠偵測。", "視窗鎖定", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            selectingWindow = true;
            selectedWindow = IntPtr.Zero;
            previousMainState = mainForm.WindowState;
            previousEditorState = WindowState;
            IniSettings.WindowTrackingPaused = true;
            try
            {
                btnLock.Text = "取消";
                WindowState = FormWindowState.Minimized;
                mainForm.WindowState = FormWindowState.Minimized;
                selectionHint = new frmWindowSelectionHint();
                selectionHint.Follow(MouseInput.CurrentPosition());
                selectionHint.Show();
                tmrFindWindow.Start();
            }
            catch
            {
                StopWindowSelection();
                throw;
            }
        }

        internal void StopWindowSelection()
        {
            if (!selectingWindow)
                return;

            tmrFindWindow.Stop();
            MouseHook.Stop();
            selectionHint?.Dispose();
            selectionHint = null;
            selectedWindow = IntPtr.Zero;
            try
            {
                if (!mainForm.IsDisposed && !mainForm.Disposing)
                    mainForm.WindowState = previousMainState;
                if (!IsDisposed && !Disposing)
                {
                    WindowState = previousEditorState;
                    btnLock.Text = "鎖定";
                    Activate();
                }
            }
            finally
            {
                selectingWindow = false;
                IniSettings.WindowTrackingPaused = false;
            }
        }

        private void chbLock_CheckedChanged(object sender, EventArgs e)
        {
            if (!chbLockWindow.Checked)
            {
                StopWindowSelection();
                ClearTargetWindow();
            }
            RefreshWindowOptions();
        }

        private void ClearTargetWindow()
        {
            targetAvailabilityTimer?.Stop();
            targetWindow = IntPtr.Zero;
            targetProcessId = 0;
            txtWindowName.Clear();
            chbLockPoint.Checked = false;
            chbStop.Checked = false;
            RefreshWindowOptions();
        }

        private void RefreshWindowOptions()
        {
            panelLock.Enabled = chbLockWindow.Checked;
            chbLockPoint.Enabled = chbStop.Enabled = chbBringTargetForward.Enabled =
                chbLockWindow.Checked && HasTargetWindow();
        }

        private void chbLockPoint_CheckedChanged(object sender, EventArgs e)
        {
            ClearCapturedCoordinates();
            var toConvert = Commands.Where(command =>
                command.Type == "滑鼠" && command.IsLockPoint != chbLockPoint.Checked).ToArray();
            if (toConvert.Length == 0 || !HasTargetWindow())
                return;

            try
            {
                ReadTargetBounds();
                int direction = chbLockPoint.Checked ? -1 : 1;
                var points = toConvert.Select(command =>
                {
                    var values = command.Command.Split(',');
                    Point point = ConvertStringToPoint(values[0], values[1]);
                    point.Offset(direction * (int)WindowRect.Left, direction * (int)WindowRect.Top);
                    return point;
                }).ToArray();
                for (int index = 0; index < toConvert.Length; index++)
                {
                    var command = toConvert[index];
                    var point = points[index];
                    command.Command = $"{point.X},{point.Y}";
                    command.IsLockPoint = chbLockPoint.Checked;
                    command.Info = $"{(command.IsLockPoint ? "視窗內座標" : "座標")}({point.X}, {point.Y})";
                }
                ((CurrencyManager)BindingContext[Commands]).Refresh();
            }
            catch (Exception ex)
            {
                log.Error(ex);
                AppPrompt.Show(this, ex.Message, "無法轉換座標", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtWindowName_TextChanged(object sender, EventArgs e) => RefreshWindowOptions();

        #endregion

        #region 腳本執行與目標前景
        internal void StopScript() => scriptCancellation?.Cancel();

        internal bool CanRunWithCurrentTarget() =>
            HasTargetWindow() ||
            (!chbLockPoint.Checked && !chbStop.Checked &&
                !Commands.Any(command => command.IsLockPoint && IsMouseCommand(command)));

        private static bool IsMouseCommand(ScriptCommand command) => command.Type.Contains("滑鼠");

        private async Task BringTargetForwardAsync(CancellationToken cancellation)
        {
            if (!HasTargetWindow())
                throw new InvalidOperationException(TargetWindowLostMessage);

            IntPtr handle = targetWindow;
            if (IsIconic(handle))
            {
                ShowWindowAsync(handle, SwRestore);
                await WaitForTargetAsync(() => IsTargetVisible(handle), 400, cancellation);
                if (HasTargetWindow() && IsIconic(handle))
                    PostMessage(handle, WmSysCommand, new IntPtr(ScRestore), IntPtr.Zero);
            }
            else if (GetForegroundWindow() != handle)
            {
                ShowWindowAsync(handle, SwShow);
            }

            bool activated = await WaitForTargetAsync(() =>
            {
                if (!IsTargetVisible(handle))
                    return false;
                if (GetForegroundWindow() != handle)
                    SetForegroundWindow(handle);
                return GetForegroundWindow() == handle;
            }, 800, cancellation);

            cancellation.ThrowIfCancellationRequested();
            if (!HasTargetWindow())
                throw new InvalidOperationException(TargetWindowLostMessage);
            if (!activated)
                throw new InvalidOperationException("無法將鎖定視窗切換到前景，腳本已停止。");
        }

        private static bool IsTargetVisible(IntPtr handle) => IsWindowVisible(handle) && !IsIconic(handle);

        private async Task<bool> WaitForTargetAsync(Func<bool> condition, int timeoutMilliseconds,
            CancellationToken cancellation)
        {
            var elapsed = Stopwatch.StartNew();
            while (HasTargetWindow())
            {
                cancellation.ThrowIfCancellationRequested();
                if (condition())
                    return true;
                if (elapsed.ElapsedMilliseconds >= timeoutMilliseconds)
                    break;
                await Task.Delay(50, cancellation);
            }
            return false;
        }

        internal async Task RunScriptAsync(int intervalSeconds, bool singleRun, int? durationSeconds,
            Action prepareRunWindows)
        {
            if (IsScriptRun)
                return;

            // Capture the edit state once. The runner owns the list until it completes.
            var commands = Commands.Select(command => command.Copy()).ToArray();
            StopWindowSelection();
            if (!CanRunWithCurrentTarget())
                throw new InvalidOperationException("請先鎖定要執行腳本的視窗。");
            bool stopWithWindow = chbStop.Checked && chbLockWindow.Checked;
            bool bringTargetForward = chbBringTargetForward.Checked && chbLockWindow.Checked &&
                targetWindow != IntPtr.Zero;
            bool monitorTarget = stopWithWindow || bringTargetForward;
            bool targetLost = false;
            bool runWindowsPrepared = false;
            var cancellation = new CancellationTokenSource();
            scriptCancellation = cancellation;
            WaitUntil = NextRunTime = DateTime.MinValue;
            EndTime = DateTime.MaxValue;
            CurrentCommand = null;
            NextCommand = commands.FirstOrDefault();
            using (var windowMonitor = new System.Windows.Forms.Timer { Interval = 350 })
            {
                windowMonitor.Tick += (sender, args) =>
                {
                    if (!cancellation.IsCancellationRequested && !HasTargetWindow())
                    {
                        targetLost = true;
                        cancellation.Cancel();
                    }
                };

                void PrepareRunWindowsOnce()
                {
                    if (runWindowsPrepared)
                        return;
                    prepareRunWindows();
                    runWindowsPrepared = true;
                }

                async Task PrepareCycleAsync(CancellationToken token)
                {
                    EnsureTargetAvailable();
                    if (bringTargetForward)
                        await BringTargetForwardAsync(token);
                    token.ThrowIfCancellationRequested();
                    PrepareRunWindowsOnce();
                }

                void EnsureTargetAvailable()
                {
                    if (monitorTarget && !HasTargetWindow())
                        throw new InvalidOperationException(TargetWindowLostMessage);
                }

                try
                {
                    await Task.Yield();
                    cancellation.Token.ThrowIfCancellationRequested();
                    if (monitorTarget)
                    {
                        EnsureTargetAvailable();
                        windowMonitor.Start();
                    }

                    // With no initial wait, activate the first target before minimizing our own forms.
                    if (intervalSeconds > 0 || !bringTargetForward)
                        PrepareRunWindowsOnce();
                    EndTime = durationSeconds.HasValue ? DateTime.Now.AddSeconds(durationSeconds.Value) : DateTime.MaxValue;
                    var runner = new ScriptRunner(
                        (current, next) => { CurrentCommand = current; NextCommand = next; },
                        nextRun => NextRunTime = nextRun,
                        waitUntil => WaitUntil = waitUntil,
                        (command, token) =>
                        {
                            EnsureTargetAvailable();
                            return ExecuteInputAsync(command, token);
                        });
                    await runner.RunAsync(commands, TimeSpan.FromSeconds(intervalSeconds), singleRun,
                        durationSeconds.HasValue ? TimeSpan.FromSeconds(durationSeconds.Value) : (TimeSpan?)null,
                        PrepareCycleAsync, cancellation.Token);
                }
                catch (OperationCanceledException) when (cancellation.IsCancellationRequested)
                {
                    if (targetLost)
                        throw new InvalidOperationException(TargetWindowLostMessage);
                }
                finally
                {
                    windowMonitor.Stop();
                    // 不論正常結束或取消，都要釋放腳本尚未放開的按鍵。
                    foreach (string key in pressedKeys)
                    {
                        try { mainForm.DispatchKeyboardInput(() => ahk.ExecRaw("Send, {" + key + " up}")); }
                        catch (Exception ex) { log.Error(ex); }
                    }
                    pressedKeys.Clear();
                    scriptCancellation = null;
                    cancellation.Dispose();
                }
            }
        }

        private readonly HashSet<string> pressedKeys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        private static readonly Dictionary<char, string> PunctuationKeys = new Dictionary<char, string>
        {
            ['.'] = "vkBE", ['+'] = "vk6B", [';'] = "vkBA", ['\\'] = "vkDC",
            [']'] = "vkDD", ['\''] = "vkDE", ['/'] = "vkBF", ['['] = "vkDB",
            ['='] = "vkBB", ['-'] = "vkBD", [','] = "vkBC", ['`'] = "vkC0", ['*'] = "vk6A"
        };

        private async Task ExecuteInputAsync(ScriptCommand command, CancellationToken cancellation)
        {
            if (IsMouseCommand(command))
            {
                Point point = ParseMousePoint(command.Command);
                bool rightButton = IsRightMouseButton(command.Function);
                if (command.IsLockPoint)
                {
                    ReadTargetBounds();
                    if (point.X < 0 || point.Y < 0 || point.X >= WindowRect.Width || point.Y >= WindowRect.Height)
                        throw new InvalidOperationException($"滑鼠座標 ({point.X}, {point.Y}) 超出目前鎖定視窗的範圍。");
                    point.Offset((int)WindowRect.Left, (int)WindowRect.Top);
                }

                await MouseInput.ClickAsync(point, rightButton, cancellation);
                return;
            }

            if (command.Type.Contains("鍵盤"))
            {
                string key = command.Command.Length == 1 ? command.Command.ToLowerInvariant() : command.Command;
                if (key.Length == 1 && PunctuationKeys.TryGetValue(key[0], out string virtualKey))
                    key = virtualKey;
                if (!System.Text.RegularExpressions.Regex.IsMatch(key, @"\A[0-9A-Za-z_]+\z"))
                    throw new InvalidDataException("無效的鍵盤指令：" + key);

                string suffix = command.Function == "按下" ? " down" : (command.Function == "放開" || command.Function == "彈起") ? " up" : "";
                if (string.Equals(key, "Win", StringComparison.OrdinalIgnoreCase))
                    key = "LWin";
                else if (string.Equals(key, "Menu", StringComparison.OrdinalIgnoreCase))
                    key = "AppsKey";

                if (ahk == null)
                    ahk = new AutoHotkeyEngine();
                mainForm.DispatchKeyboardInput(() => ahk.ExecRaw("Send, {" + key + suffix + "}"));
                if (suffix == " down")
                    pressedKeys.Add(key);
                else
                    pressedKeys.Remove(key);
                return;
            }

            if (command.Type.Contains("其他") && command.Function.Contains("文字") &&
                !string.IsNullOrEmpty(command.Command))
            {
                var previous = Clipboard.GetDataObject();
                try
                {
                    Clipboard.SetText(command.Command);
                    mainForm.DispatchKeyboardInput(() => SendKeys.SendWait("^{v}"));
                    await Task.Delay(100, cancellation);
                }
                finally
                {
                    if (previous == null)
                        Clipboard.Clear();
                    else
                        Clipboard.SetDataObject(previous, true);
                }
            }
        }

        #endregion

        #region 等待時間欄位
        int parsedTime = 0;
        TextBox timeField;
        private void TextBoxOnlyNumber_TextChanged(object sender, EventArgs e)
        {
            timeField = sender as TextBox;
            parsedTime = 0;
            int.TryParse(timeField.Text, out parsedTime);
            timeField.Text = Math.Max(0, Math.Min(999, parsedTime)).ToString();
            timeField.SelectionStart = (sender as TextBox).Text.Length;
            //計算等待秒數
            if (timeField.Name == "txtSleepHours" || timeField.Name == "txtSleepMinutes" || timeField.Name == "txtSleepSeconds" || timeField.Name == "txtSleepMilliseconds")
            {
                waitSeconds = int.Parse(txtSleepHours.Text) * 3600 + int.Parse(txtSleepMinutes.Text) * 60 + int.Parse(txtSleepSeconds.Text) + double.Parse(txtSleepMilliseconds.Text) / (double)1000;
                labSleepSeconds.Text = $"(總共 {waitSeconds} 秒)";
            }
        }

        private void TextBoxOnlyNumber_KeyPress(object sender, KeyPressEventArgs e)
        {

            if ((e.KeyChar >= (Char)48 && e.KeyChar <= (Char)57) || e.KeyChar == (Char)13 || e.KeyChar == (Char)8)
                e.Handled = false;
            else
                e.Handled = true;
        }
        #endregion

        #region 建立與編輯指令
        private void AddCommand(ScriptCommand sc)
        {
            try
            {
                int index = -1;
                if (dgvCommand.SelectedRows.Count > 0 && dgvCommand.CurrentCell != null)
                    index = dgvCommand.CurrentCell.RowIndex;
                //新增
                if (index == -1)
                    Commands.Add(sc);
                else
                    Commands.Insert(index, sc);
                dgvCommand.DataSource = Commands;
                //原本若沒選擇就清除Selection，有選擇就往後推移一個位置
                if (index == -1)
                {
                    dgvCommand.CurrentCell = null;
                    dgvCommand.FirstDisplayedScrollingRowIndex = dgvCommand.Rows.Count - 1;
                }
                else
                    dgvCommand.CurrentCell = dgvCommand.Rows[index + 1].Cells[0];
            }
            catch (Exception ex)
            {
                log.Error(ex);
                AppPrompt.Show(this, ex.Message, "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAddSleepTime_Click(object sender, EventArgs e)
        {
            if (waitSeconds == 0)
            {
                AppPrompt.Show(this, "等待時間不能為「0」!", "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                ScriptCommand sc = new ScriptCommand()
                {
                    Type = "其他",
                    Function = "等待",
                    Command = waitSeconds.ToString(),
                    Info = $"等待 {waitSeconds} 秒"
                };
                AddCommand(sc);
            }
        }

        #region 設定鍵盤指令
        private void cmbKeyType_SelectedIndexChanged(object sender, EventArgs e)
        {
            keyType = cmbKeyType.Text;
        }

        private void btnAddKey_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtKeyCommand.Text))
            {
                AppPrompt.Show(this, "按鍵指令不得為空!", "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                ScriptCommand sc = new ScriptCommand()
                {
                    Type = "鍵盤",
                    Function = keyType,
                    Command = txtKeyCommand.Text,
                    Info = $"{keyType} {txtKeyCommand.Text}",
                };

                AddCommand(sc);
            }
        }
        #endregion

        #region 設定滑鼠指令
        private void btnAddMouse_Click(object sender, EventArgs e)
        {
            if (IsScriptRun)
                return;

            try
            {
                if (chbLockPoint.Checked && !HasTargetWindow())
                {
                    AppPrompt.Show(this, "請先鎖定要擷取座標的視窗。", "座標設定");
                    return;
                }
                if (string.IsNullOrEmpty(cmbMouseType.Text))
                {
                    AppPrompt.Show(this, "滑鼠模式不得為空!", "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else if (string.IsNullOrEmpty(txtPointX.Text) || string.IsNullOrEmpty(txtPointY.Text))
                {
                    AppPrompt.Show(this, "滑鼠座標不得為空!", "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    ScriptCommand sc = new ScriptCommand()
                    {
                        Type = "滑鼠",
                        Function = cmbMouseType.Text,
                        Command = $"{txtPointX.Text},{txtPointY.Text}",
                        Info = chbLockPoint.Checked ? $"視窗內座標({txtPointX.Text}, {txtPointY.Text})" : $"座標({txtPointX.Text}, {txtPointY.Text})",
                        IsLockPoint = chbLockPoint.Checked
                    };
                    AddCommand(sc);
                }
            }
            catch (Exception ex)
            {
                log.Error(ex);
            }
        }

        private static Point ConvertStringToPoint(string x, string y)
        {
            return new Point(Convert.ToInt32(x), Convert.ToInt32(y));
        }

        private static Point ParseMousePoint(string coordinates)
        {
            var parts = coordinates?.Split(',');
            if (parts == null || parts.Length != 2 ||
                !int.TryParse(parts[0], out int x) || !int.TryParse(parts[1], out int y))
                throw new InvalidDataException($"滑鼠指令的座標無效：{coordinates}");
            return new Point(x, y);
        }

        private static bool IsRightMouseButton(string function)
        {
            if (function != null && (function.Contains("右鍵") || function.Equals("Right Click", StringComparison.OrdinalIgnoreCase)))
                return true;
            if (function != null && (function.Contains("左鍵") || function.Equals("Left Click", StringComparison.OrdinalIgnoreCase)))
                return false;
            throw new InvalidDataException($"滑鼠指令沒有有效的左右鍵設定：{function}");
        }

        private bool TryResolveCoordinate(Point cursor, bool relative, out Point point)
        {
            point = cursor;
            if (!relative)
                return true;
            if (!HasTargetWindow())
                return false;

            ReadTargetBounds();
            point.Offset(-(int)WindowRect.Left, -(int)WindowRect.Top);
            return point.X >= 0 && point.Y >= 0 && point.X < WindowRect.Width && point.Y < WindowRect.Height;
        }

        private void UpdateCoordinateFields(Point point)
        {
            string x = point.X.ToString();
            string y = point.Y.ToString();
            if (txtPointX.Text != x)
                txtPointX.Text = x;
            if (txtPointY.Text != y)
                txtPointY.Text = y;
        }

        private void ClearCapturedCoordinates()
        {
            txtPointX.Clear();
            txtPointY.Clear();
        }

        private void SetPoint(Point position)
        {
            try
            {
                if (!TryResolveCoordinate(position, chbLockPoint.Checked, out position))
                {
                    if (!IsScriptRun)
                        AppPrompt.Show(this, "請將滑鼠移到已鎖定的視窗內。", "座標設定");
                    return;
                }
                UpdateCoordinateFields(position);
            }
            catch (Exception ex)
            {
                log.Error(ex);
            }
        }

        [DllImport("user32.dll")]
        private static extern bool PhysicalToLogicalPointForPerMonitorDPI(IntPtr window, ref Point point);

        [DllImport("user32.dll")]
        private static extern bool GetWindowRect(IntPtr window, out NativeWindowRect rectangle);

        [StructLayout(LayoutKind.Sequential)]
        private struct NativeWindowRect
        {
            public int Left, Top, Right, Bottom;
        }

        private void ReadTargetBounds()
        {
            if (!HasTargetWindow())
                throw new InvalidOperationException("已鎖定的視窗已關閉，請重新鎖定。");

            var physicalBounds = AutomationElement.FromHandle(targetWindow).Current.BoundingRectangle;
            if (!physicalBounds.IsEmpty && physicalBounds.Width > 0 && physicalBounds.Height > 0)
            {
                // Preserve the existing UI Automation window edges when they can be converted.
                var topLeft = new Point((int)physicalBounds.Left, (int)physicalBounds.Top);
                var bottomRight = new Point((int)physicalBounds.Right, (int)physicalBounds.Bottom);
                if (PhysicalToLogicalPointForPerMonitorDPI(mainForm.Handle, ref topLeft) &&
                    PhysicalToLogicalPointForPerMonitorDPI(mainForm.Handle, ref bottomRight) &&
                    bottomRight.X > topLeft.X && bottomRight.Y > topLeft.Y)
                {
                    WindowRect = new System.Windows.Rect(topLeft.X, topLeft.Y, bottomRight.X - topLeft.X, bottomRight.Y - topLeft.Y);
                    return;
                }
            }

            // GetWindowRect uses the caller's logical coordinate space, like GetCursorPos.
            if (!GetWindowRect(targetWindow, out var bounds) || bounds.Right <= bounds.Left || bounds.Bottom <= bounds.Top)
                throw new InvalidOperationException("無法取得鎖定視窗的有效範圍。");
            WindowRect = new System.Windows.Rect(bounds.Left, bounds.Top, bounds.Right - bounds.Left, bounds.Bottom - bounds.Top);
        }

        #endregion

        private void btnAddText_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtKeyinText.Text))
            {
                AppPrompt.Show(this, "輸入文字不得為空!", "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                ScriptCommand sc = new ScriptCommand()
                {
                    Type = "其他",
                    Function = "輸入文字",
                    Command = txtKeyinText.Text,
                    Info = $"{txtKeyinText.Text}"
                };
                AddCommand(sc);
                txtKeyinText.Text = string.Empty;
            }
        }

        private void dgvCommand_MouseClick(object sender, MouseEventArgs e)
        {
            // 檢查滑鼠左鍵點擊
            if (e.Button == MouseButtons.Left)
            {
                // 取得滑鼠點擊的位置
                Point clickLocation = e.Location;

                // 檢查是否在空白區域
                DataGridView.HitTestInfo hitTestInfo = dgvCommand.HitTest(clickLocation.X, clickLocation.Y);
                if (hitTestInfo.Type == DataGridViewHitTestType.None)
                {
                    dgvCommand.ClearSelection();
                }
            }
        }

        #endregion

        #region 熱鍵擷取與座標設定
        internal string CoordinateHotKey
        {
            get => txtSetPoint.Text;
            set => txtSetPoint.Text = value;
        }
        internal bool IsCapturingKey => capturingKeyField?.Focused == true;

        private TextBox capturingKeyField;

        private void txtControl_Enter(object sender, EventArgs e)
        {
            capturingKeyField = (TextBox)sender;
        }

        private void txtControl_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {
            e.IsInputKey = true;
        }

        private void txtControl_KeyDown(object sender, KeyEventArgs e)
        {
            if (ReferenceEquals(sender, capturingKeyField) && mainForm.CaptureFocusedKey(e.KeyCode))
                e.SuppressKeyPress = true;
        }

        private void txtControl_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = true;
        }

        private void txtControl_Leave(object sender, EventArgs e)
        {
            if (ReferenceEquals(capturingKeyField, sender))
                capturingKeyField = null;
        }

        internal bool CaptureKey(string key)
        {
            if (!IsCapturingKey)
                return false;

            if (capturingKeyField == txtSetPoint)
            {
                bool duplicate = mainForm.IsExecutionHotKey(key);
                bool allowed = MainForm.IsAllowedHotKey(key);
                if (allowed && !duplicate)
                    txtSetPoint.Text = key;
                cmbMouseType.Focus();
                if (!allowed || duplicate)
                    mainForm.ShowRejectedHotKey(allowed);
                return true;
            }

            txtKeyCommand.Text = key;
            btnAddKey.Focus();
            return true;
        }

        internal bool HandleCoordinateHotKey(string key)
        {
            if (!MainForm.SameKey(key, txtSetPoint.Text) || mainForm.IsExecutionLocked || selectingWindow || !mainForm.IsHandleCreated)
                return false;

            Point position = MouseInput.CurrentPosition();
            mainForm.BeginInvoke(new Action(() =>
            {
                if (!mainForm.IsExecutionLocked && !selectingWindow && !IsDisposed)
                    SetPoint(position);
            }));
            return true;
        }

        #endregion

        #region 指令清單操作
        private void btnMoveUp_Click(object sender, EventArgs e) => MoveSelectedCommand(-1);

        private void btnMoveDown_Click(object sender, EventArgs e) => MoveSelectedCommand(1);

        private int SelectedCommandIndex => dgvCommand.SelectedRows.Count == 0 ? -1 : dgvCommand.SelectedRows[0].Index;

        private void RefreshCommandActions()
        {
            int index = SelectedCommandIndex;
            btnRemove.Enabled = !IsScriptRun && index >= 0;
            btnMoveUp.Enabled = !IsScriptRun && index > 0;
            btnMoveDown.Enabled = !IsScriptRun && index >= 0 && index + 1 < Commands.Count;
        }

        private void MoveSelectedCommand(int offset)
        {
            int index = SelectedCommandIndex;
            int destination = index + offset;
            if (index < 0 || destination < 0 || destination >= Commands.Count || IsScriptRun)
                return;

            var command = Commands[index];
            Commands.RemoveAt(index);
            Commands.Insert(destination, command);
            SelectCommand(destination);
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            int index = SelectedCommandIndex;
            if (index < 0 || IsScriptRun)
                return;

            Commands.RemoveAt(index);
            SelectCommand(Math.Min(index, Commands.Count - 1));
        }

        private void SelectCommand(int index)
        {
            dgvCommand.CurrentCell = index < 0 ? null : dgvCommand.Rows[index].Cells[0];
            if (index >= 0)
                dgvCommand.Rows[index].Selected = true;
            RefreshCommandActions();
        }

        #endregion

        #region 拖曳視窗
        [DllImport("user32.DLL", EntryPoint = "SendMessage")]
        private extern static void SendMessage(System.IntPtr hWnd, int wMsg, int wParam, int lParam);
        [DllImport("user32.DLL", EntryPoint = "ReleaseCapture")]
        private extern static void ReleaseCapture();
        private void panelTitleBar_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
                return;
            ReleaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);
        }
        #endregion

        #region 腳本載入與儲存
        private void menuLoadScript_Click(object sender, EventArgs e)
        {
            LoadScript();
        }

        public void LoadScript()
        {
            using (var dialog = new OpenFileDialog
            {
                InitialDirectory = AppDataPaths.ScriptsDirectory,
                Filter = "腳本設定檔 (*.json)|*.json"
            })
            {
                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;
                try
                {
                    OpenScript(dialog.FileName);
                }
                catch (Exception ex)
                {
                    log.Error(ex);
                    AppPrompt.Show(this, ex.Message, "無法載入腳本", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void OpenScript(string path)
        {
            var commands = ScriptFile.Read(path, out bool converted);
            Commands = new BindingList<ScriptCommand>(commands);
            dgvCommand.DataSource = Commands;
            dgvCommand.CurrentCell = null;
            ScriptFilePath = converted ? "" : path;
            txtScriptFileName.Text = scriptFileName = converted ? "" : Path.GetFileName(path);
            IniSettings.SaveLastScripts(ScriptFilePath);
            if (converted)
                AppPrompt.Show(this, "已轉換舊版腳本。請另存為新版格式。", "腳本編輯器");
        }

        private void menuSaveScript_Click(object sender, EventArgs e)
        {
            SaveScripts();
        }

        internal DialogResult SaveScripts()
        {
            using (var dialog = new SaveFileDialog
            {
                Filter = "腳本設定檔 (*.json)|*.json",
                Title = "儲存腳本",
                InitialDirectory = AppDataPaths.ScriptsDirectory,
                FileName = string.IsNullOrEmpty(scriptFileName) ? "ScriptsCommand" : scriptFileName
            })
            {
                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return DialogResult.Cancel;

                try
                {
                    ScriptFile.Write(dialog.FileName, Commands);
                    ScriptFilePath = dialog.FileName;
                    txtScriptFileName.Text = scriptFileName = Path.GetFileName(ScriptFilePath);
                    IniSettings.SaveLastScripts(ScriptFilePath);
                    return DialogResult.OK;
                }
                catch (Exception ex)
                {
                    log.Error(ex);
                    AppPrompt.Show(this, ex.Message, "無法儲存腳本", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return DialogResult.Cancel;
                }
            }
        }

        private void menuClearScript_Click(object sender, EventArgs e)
        {
            Commands.Clear();
            dgvCommand.DataSource = Commands;
            txtScriptFileName.Text = scriptFileName = ScriptFilePath = string.Empty;
            IniSettings.SaveLastScripts(null);
        }

        #endregion

        #region 視窗關閉與執行狀態
        private void btnClose_Click(object sender, EventArgs e)
        {
            StopWindowSelection();
            this.Hide();
        }

        private void frmScriptEditor_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason != CloseReason.UserClosing)
                return;

            e.Cancel = true;
            if (mainForm.IsExecutionLocked)
                return;

            StopWindowSelection();
            Hide();
        }

        internal void SetEditorRunning(bool running)
        {
            // Keep the title bar enabled so the borderless editor can still be moved.
            // Lock the editor surface and window actions while a script is running.
            panelTitleBar.Enabled = true;
            btnClose.Enabled = !running;
            tbMenuBar.Enabled = panelMain.Enabled = !running;
            dgvCommand.ReadOnly = running;
            if (!running)
                RefreshCommandActions();
        }
        #endregion
    }
}
