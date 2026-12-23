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
        private const string TargetWindowLostMessage = "找不到原本鎖定的目標視窗，腳本已停止。請重新鎖定視窗後再執行。";
        #endregion

        #region 欄位
        double waitSeconds = 0;
        private IntPtr targetWindow;
        private uint targetProcessId;
        private ScriptWindowTarget targetIdentity;
        string keyType = string.Empty;
        private CancellationTokenSource scriptCancellation;
        public bool IsScriptRun => scriptCancellation != null;
        public DateTime WaitUntil { get; private set; }
        public DateTime NextRunTime;
        public DateTime EndTime;
        private AutoHotkeyEngine ahk;
        public ScriptCommand CurrentCommand = new ScriptCommand();
        public ScriptCommand NextCommand = new ScriptCommand();
        public BindingList<ScriptCommand> Commands { get; } = new BindingList<ScriptCommand>();
        ILog log;
        private readonly MainForm mainForm;
        #endregion
        #region 初始化與位置
        public frmScriptEditor(MainForm owner)
        {
            InitializeComponent();
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;

            WindowSnap.AttachFollower(this, owner, DockedEdge.Right, rememberPlacement: true, panelTitleBar, labCaption);
            IniSettings.TrackWindow(this, trackBounds: false);
            dgvCommand.AutoGenerateColumns = false;
            // 指令清單只供檢視與選取，內容一律透過「編輯」修改，不允許點兩下直接編輯儲存格。
            dgvCommand.ReadOnly = true;
            dgvCommand.EditMode = DataGridViewEditMode.EditProgrammatically;
            dgvCommand.DataSource = Commands;
            foreach (var button in new[] { btnMoveUp, btnMoveDown, btnRemove, btnCopyCommand })
                button.Enabled = false;
            // 停用的按鈕一律灰底灰字；標題列的關閉鈕只把文字變灰。
            ButtonStyles.AttachAll(this, btnClose);
            // 指令清單操作按鈕可用時（已選取資料列）改用較深的底色。
            foreach (var button in new[] { btnMoveUp, btnMoveDown, btnRemove, btnEditCommand, btnCopyCommand, btnCancelEdit })
                ButtonStyles.SetEnabledLook(button, Color.FromArgb(218, 235, 255), Color.FromArgb(19, 68, 130),
                    Color.FromArgb(103, 153, 214), Color.FromArgb(198, 222, 252));
            dgvCommand.SelectionChanged += (sender, args) => OnCommandSelectionChanged();
            dgvCommand.MouseClick += dgvCommand_MouseClick;
            dgvCommand.CanDragRows = () => !IsScriptRun && !IsEditingCommand && !mainForm.IsExecutionLocked;
            dgvCommand.RowsDropped += OnCommandRowsDropped;
            VisibleChanged += (sender, args) =>
            {
                if (!Visible)
                    StopCoordinateCapture();
            };
            mainForm = owner;
            this.Icon = Resources.Icon;
            //滑鼠點擊事件處理
            MouseHook.MouseClick += MouseHook_MouseClick;
            FormClosed += (sender, args) =>
            {
                StopScript();
                MouseHook.MouseClick -= MouseHook_MouseClick;
                StopWindowSelection();
                StopCoordinateCapture();
            };
            log = mainForm.log;
            targetAvailabilityTimer = new System.Windows.Forms.Timer(components) { Interval = 350 };
            targetAvailabilityTimer.Tick += (sender, args) =>
            {
                if (targetWindow != IntPtr.Zero && !HasTargetWindow())
                    DetachTargetWindow();
                else if (targetWindow != IntPtr.Zero &&
                    chbLockPoint.Enabled != (chbLockWindow.Checked && IsTargetVisible(targetWindow)))
                    RefreshWindowOptions();
            };
        }

        private void frmScriptEditor_Load(object sender, EventArgs e)
        {
            try
            {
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

        internal void FitCommandPanel()
        {
            Rectangle area = Screen.FromControl(mainForm).WorkingArea;
            int extraHeight = commandEditor.Height + panelAddCommand.Padding.Vertical - panelAddCommand.ClientSize.Height;
            if (extraHeight > 0 && Height < area.Height)
                Height += Math.Min(extraHeight, area.Height - Height);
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
                    SetTargetWindow(candidate, processId, new ScriptWindowTarget(process.ProcessName, title.ToString()));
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

        private void SetTargetWindow(IntPtr handle, uint processId, ScriptWindowTarget identity)
        {
            if (!applyingScriptSettings && chbLockPoint.Checked &&
                (targetIdentity != identity || targetWindow != handle))
                ClearCapturedCoordinates();
            targetIdentity = identity;
            targetWindow = handle;
            targetAvailabilityTimer?.Start();
            targetProcessId = processId;
            RefreshWindowOptions();
        }

        // 同時檢查 HWND 與程序 ID，避免使用已失效或被其他程序重用的控制代碼。
        private bool HasTargetWindow() =>
            targetWindow != IntPtr.Zero &&
            GetWindowThreadProcessId(targetWindow, out uint processId) != 0 && processId == targetProcessId;

        private readonly System.Windows.Forms.Timer targetAvailabilityTimer;
        private volatile bool selectingWindow;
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

            StopCoordinateCapture();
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
            if (!applyingScriptSettings && !chbLockWindow.Checked)
            {
                StopWindowSelection();
                targetIdentity = null;
                DetachTargetWindow();
                chbStop.Checked = false;
            }
            RefreshWindowOptions();
        }

        private void DetachTargetWindow()
        {
            targetAvailabilityTimer?.Stop();
            targetWindow = IntPtr.Zero;
            targetProcessId = 0;
            RefreshWindowOptions();
        }

        private void RefreshWindowOptions()
        {
            panelLock.Enabled = chbLockWindow.Checked;
            bool available = HasTargetWindow();
            bool targetLocked = chbLockWindow.Checked && available;
            bool canCaptureWindowCoordinates = targetLocked && IsTargetVisible(targetWindow);
            chbStop.Enabled = chbBringTargetForward.Enabled = targetLocked;
            chbLockPoint.Enabled = canCaptureWindowCoordinates;
            if (!canCaptureWindowCoordinates)
                chbLockPoint.Checked = false;
            txtWindowName.Text = !chbLockWindow.Checked || targetIdentity == null ? "" :
                available ? targetIdentity.ProcessName : $"{targetIdentity.ProcessName}（未找到）";
        }

        private bool UseWindowCoordinatesForDraft()
        {
            if (chbLockPoint.Checked &&
                (!chbLockWindow.Checked || !HasTargetWindow() || !IsTargetVisible(targetWindow)))
                RefreshWindowOptions();

            return chbLockPoint.Checked;
        }

        private void chbLockPoint_CheckedChanged(object sender, EventArgs e)
        {
            if (!applyingScriptSettings && !IsEditingCommand)
                ClearCapturedCoordinates();
        }

        #endregion

        #region 腳本執行與目標前景
        internal void StopScript() => scriptCancellation?.Cancel();

        internal bool CanRunWithCurrentTarget()
        {
            if (HasTargetWindow() || TryRestoreTargetWindow())
                return true;
            bool lockRequired = chbLockWindow.Checked &&
                (chbStop.Checked || (chbBringTargetForward.Checked && targetIdentity != null));
            return !lockRequired &&
                !Commands.Any(command => command.IsMouse && command.IsLockPoint);
        }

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

                    // 第一輪直接執行。有指定目標時，先啟用目標再最小化程式視窗。
                    if (!bringTargetForward)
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
            if (command.IsMouse)
            {
                Point point = ResolveMouseScreenPosition(command);
                bool rightButton = IsRightMouseButton(command.Function);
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
                await ClipboardTextInput.PasteAsync(command.Command,
                    () => mainForm.DispatchKeyboardInput(() => SendKeys.SendWait("^{v}")),
                    ex => log.Warn("文字輸入後無法還原剪貼簿。", ex), cancellation);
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
                SubmitCommand(sc);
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

                SubmitCommand(sc);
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
                bool relative = EditingMouseCoordinateMode ?? UseWindowCoordinatesForDraft();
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
                    var command = new ScriptCommand
                    {
                        Type = "滑鼠",
                        Function = cmbMouseType.Text,
                        Command = $"{txtPointX.Text},{txtPointY.Text}",
                        IsLockPoint = relative
                    };
                    command.Info = command.DisplayInfo;
                    SubmitCommand(command);
                }
            }
            catch (Exception ex)
            {
                log.Error(ex);
            }
        }

        private Point ResolveMouseScreenPosition(ScriptCommand command)
        {
            Point point = ParseMousePoint(command.Command);
            if (!command.IsLockPoint)
                return point;

            Rectangle bounds = GetTargetBounds();
            if (point.X < 0 || point.Y < 0 || point.X >= bounds.Width || point.Y >= bounds.Height)
                throw new InvalidOperationException($"滑鼠座標 ({point.X}, {point.Y}) 超出目前鎖定視窗的範圍。");

            point.Offset(bounds.Location);
            return point;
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

            Rectangle bounds = GetTargetBounds();
            if (!bounds.Contains(cursor))
                return false;

            point.Offset(-bounds.Left, -bounds.Top);
            return true;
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

        [DllImport("user32.dll")]
        private static extern bool PhysicalToLogicalPointForPerMonitorDPI(IntPtr window, ref Point point);

        [DllImport("user32.dll")]
        private static extern bool GetWindowRect(IntPtr window, out NativeWindowRect rectangle);

        [StructLayout(LayoutKind.Sequential)]
        private struct NativeWindowRect
        {
            public int Left, Top, Right, Bottom;
        }

        private Rectangle GetTargetBounds()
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
                    return Rectangle.FromLTRB(topLeft.X, topLeft.Y, bottomRight.X, bottomRight.Y);
                }
            }

            // GetWindowRect uses the caller's logical coordinate space, like GetCursorPos.
            if (!GetWindowRect(targetWindow, out var bounds) || bounds.Right <= bounds.Left || bounds.Bottom <= bounds.Top)
                throw new InvalidOperationException("無法取得鎖定視窗的有效範圍。");
            return Rectangle.FromLTRB(bounds.Left, bounds.Top, bounds.Right, bounds.Bottom);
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
                bool editing = IsEditingCommand;
                SubmitCommand(sc);
                if (!editing)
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
                if (hitTestInfo.Type == DataGridViewHitTestType.None && !IsEditingCommand)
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
            mainForm.BeginHotKeyCapture(this, capturingKeyField);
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
            mainForm.EndHotKeyCapture((TextBox)sender);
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
                {
                    txtSetPoint.Text = key;
                    mainForm.UpdateGlobalHotKeys();
                }
                cmbMouseType.Focus();
                if (!allowed || duplicate)
                    mainForm.ShowRejectedHotKey(allowed);
                return true;
            }

            txtKeyCommand.Text = key;
            btnAddKey.Focus();
            return true;
        }

        #endregion

        #region 指令清單操作
        private void btnMoveUp_Click(object sender, EventArgs e) => MoveSelectedCommand(-1);

        private void btnMoveDown_Click(object sender, EventArgs e) => MoveSelectedCommand(1);

        private int selectionUpdateDepth;

        // 指令清單只允許連續選取。
        private (int Start, int Count) SelectedRange => dgvCommand.SelectedRange();

        private int SelectedCommandIndex => SelectedRange is (int start, 1) ? start : -1;

        private void OnCommandSelectionChanged()
        {
            if (selectionUpdateDepth > 0)
                return;

            // 用 Ctrl 點選不相鄰的列時，補滿成連續範圍。
            var (start, count) = SelectedRange;
            if (count > 0 && dgvCommand.SelectedRows.Count != count)
            {
                selectionUpdateDepth++;
                try
                {
                    for (int i = start; i < start + count; i++)
                        dgvCommand.Rows[i].Selected = true;
                }
                finally
                {
                    selectionUpdateDepth--;
                }
            }
            RefreshCommandActions();
        }

        private void RefreshCommandActions()
        {
            if (HandleEditingSelection())
                return;

            var (start, count) = SelectedRange;
            bool available = !IsScriptRun && count > 0;
            btnEditCommand.Enabled = available && count == 1;
            btnCopyCommand.Enabled = available;
            btnRemove.Enabled = available;
            btnMoveUp.Enabled = available && start > 0;
            btnMoveDown.Enabled = available && start + count < Commands.Count;
        }

        private bool CanChangeCommandList => !IsScriptRun && !IsEditingCommand;

        private void MoveSelectedCommand(int offset)
        {
            var (start, count) = SelectedRange;
            int destination = start + offset;
            if (count == 0 || !CanChangeCommandList || destination < 0 || destination + count > Commands.Count)
                return;
            MoveCommands(start, count, destination);
        }

        // 拖曳放開：insertIndex 是以原本清單計算的插入位置。
        private void OnCommandRowsDropped(int start, int count, int insertIndex)
        {
            if (!CanChangeCommandList || count <= 0 || start < 0 || start + count > Commands.Count ||
                (insertIndex >= start && insertIndex <= start + count))
                return;
            MoveCommands(start, count, insertIndex > start ? insertIndex - count : insertIndex);
        }

        private void MoveCommands(int start, int count, int destination)
        {
            var moving = Commands.Skip(start).Take(count).ToList();
            int firstVisible = dgvCommand.FirstDisplayedScrollingRowIndex;
            UpdateCommandList(() =>
            {
                for (int i = 0; i < count; i++)
                    Commands.RemoveAt(start);
                for (int i = 0; i < count; i++)
                    Commands.Insert(destination + i, moving[i]);
            });
            // 保持原本的捲動位置，只在移動的列看不到時才捲動。
            if (firstVisible >= 0 && firstVisible < dgvCommand.RowCount)
                dgvCommand.FirstDisplayedScrollingRowIndex = firstVisible;
            SelectCommands(destination, count);
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            var (start, count) = SelectedRange;
            if (count == 0 || !CanChangeCommandList)
                return;

            UpdateCommandList(() =>
            {
                for (int i = 0; i < count; i++)
                    Commands.RemoveAt(start);
            });
            SelectCommand(Math.Min(start, Commands.Count - 1));
        }

        // 複製選取的指令（含備註），插入在選取範圍最後一列之後，並改為選取複製出來的列。
        private void btnCopyCommand_Click(object sender, EventArgs e)
        {
            var (start, count) = SelectedRange;
            if (count == 0 || !CanChangeCommandList)
                return;

            var copies = Commands.Skip(start).Take(count).Select(command => command.Copy()).ToList();
            UpdateCommandList(() =>
            {
                for (int i = 0; i < count; i++)
                    Commands.Insert(start + count + i, copies[i]);
            });
            SelectCommands(start + count, count);
        }

        private void UpdateCommandList(Action update)
        {
            selectionUpdateDepth++;
            try
            {
                update();
            }
            finally
            {
                selectionUpdateDepth--;
            }
        }

        private void SelectCommand(int index) => SelectCommands(index, index < 0 ? 0 : 1);

        private void SelectCommands(int start, int count)
        {
            selectionUpdateDepth++;
            try
            {
                if (count <= 0 || start < 0 || start >= dgvCommand.RowCount)
                {
                    dgvCommand.CurrentCell = null;
                    dgvCommand.ClearSelection();
                }
                else
                {
                    count = Math.Min(count, dgvCommand.RowCount - start);
                    // 先設定最後一列再設回第一列，讓整個範圍都捲到可見位置。
                    dgvCommand.CurrentCell = dgvCommand.Rows[start + count - 1].Cells[0];
                    dgvCommand.CurrentCell = dgvCommand.Rows[start].Cells[0];
                    dgvCommand.ClearSelection();
                    for (int i = start; i < start + count; i++)
                        dgvCommand.Rows[i].Selected = true;
                }
            }
            finally
            {
                selectionUpdateDepth--;
            }
            RefreshCommandActions();
        }

        #endregion

        #region 視窗關閉與執行狀態
        private void btnClose_Click(object sender, EventArgs e)
        {
            if (IsEditingCommand)
                return;
            StopWindowSelection();
            this.Hide();
        }

        private void frmScriptEditor_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason != CloseReason.UserClosing)
                return;

            e.Cancel = true;
            if (mainForm.IsExecutionLocked || IsEditingCommand)
                return;

            StopWindowSelection();
            Hide();
        }

        internal void SetEditorRunning(bool running)
        {
            if (running)
                StopCoordinateCapture();
            btnClose.Enabled = !running;
            panelMain.Enabled = !running;
            if (!running)
                RefreshCommandActions();
        }
        #endregion
    }
}
