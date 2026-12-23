using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using log4net;
using MapleMacro.Properties;

namespace MapleMacro
{
    public partial class MainForm : Form
    {
        #region 欄位
        int loopIntervalSeconds = 0;
        int runDurationSeconds = 0;
        private readonly KeyboardHook kbHook = new KeyboardHook();
        private bool globalHotKeysAvailable;
        private readonly UpdateService update = UpdateService.Instance;
        private frmScriptEditor scriptEditor;
        private frmReleaseNotes releaseNotes;
        internal bool HasBeenShown { get; private set; }
        public ILog log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        #endregion

        #region 初始化與模式切換
        public MainForm()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;

            WindowSnap.Attach(this, panelTitleBar, labCaption);
            IniSettings.TrackWindow(this);
            this.Icon = Resources.Icon;
            // 停用的按鈕一律灰底灰字；標題列按鈕只把文字變灰。
            ButtonStyles.AttachAll(this, btnClose, btnMinimum);
            btnScriptEditor.EnabledChanged += (sender, args) => UpdateScriptEditorButton();
            scriptMenu.EnabledChanged += (sender, args) => UpdateScriptEditorButton();
            //鍵盤事件處理
            kbHook.CaptureKeyDown = HandleGlobalKeyDown;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            try
            {
                IniSettings.ReadConfigFile();
                ScriptPreferences.RemoveStoredDraftFields();

                AppDataPaths.InitializeScriptsDirectory();
                if (!File.Exists(AppDataPaths.LogConfiguration))
                    File.WriteAllText(AppDataPaths.LogConfiguration, Resources.log4net_config);
                log4net.Config.XmlConfigurator.ConfigureAndWatch(new FileInfo(AppDataPaths.LogConfiguration));

                labVersion.Text = update.CurrentVersion;

                IniSettings.Set("Session", "Version", update.CurrentVersion);
                IniSettings.SaveConfigFile();
            }
            catch (Exception ex)
            {
                log.Error(ex);
                AppPrompt.Show(this, ex.Message, "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void MainForm_Shown(object sender, EventArgs e)
        {
            HasBeenShown = true;
            SetStartupScriptControlsEnabled(false);
            try
            {
                scriptEditor = new frmScriptEditor(this);
                scriptEditor.InitializeScriptSession();
                UpdateGlobalHotKeys();
                scriptEditor.VisibleChanged += (editor, args) =>
                {
                    if (!IsExecutionLocked && WindowState != FormWindowState.Minimized && Visible &&
                        !scriptEditor.IsSelectingWindow)
                        UpdateScriptEditorButton();
                };

                scriptEditor.RestorePreviousScript();
                if (IniSettings.WasOpen("frmScriptEditor", true))
                    ShowScriptEditor();
                UpdateScriptEditorButton();
                ShowInstalledReleaseNotes();

                globalHotKeysAvailable = kbHook.Start();
                if (!globalHotKeysAvailable)
                {
                    labStatus.Text = $"全域熱鍵未啟用 ({kbHook.InstallError})";
                    log.Warn($"全域鍵盤掛鉤安裝失敗，Win32 錯誤 {kbHook.InstallError}。");
                }
            }
            catch (Exception ex)
            {
                log.Error(ex);
                if (!IsDisposed && !Disposing)
                    AppPrompt.Show(this, ex.Message, "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (!IsDisposed && !Disposing)
                    SetStartupScriptControlsEnabled(scriptEditor != null);
            }

            // 介面就緒後才檢查更新，避免網路緩慢時無法操作。
            if (!appLifetime.IsCancellationRequested && !IsDisposed && !Disposing)
                await CheckUpdateAsync(false);
        }

        private void SetStartupScriptControlsEnabled(bool enabled)
        {
            startButton.Enabled = executionSettings.Enabled = scriptMenu.Enabled = btnScriptEditor.Enabled = enabled;
        }

        private void ScriptType_CheckedChanged(object sender, EventArgs e)
        {
            if (!(sender is RadioButton option) || !option.Checked)
                return;

            intervalRow.Visible = rbtnLoop.Checked;
            durationRow.Visible = rbtnLoopInTime.Checked;
            labLoopSeconds.Visible = rbtnLoop.Checked;

            scriptEditor?.UpdateScriptSettings();
        }

        #endregion

        #region 啟動、停止腳本
        private volatile bool scriptControlsLocked;
        private frmScriptRunStatus runStatus;
        internal bool GlobalHotKeysAvailable => globalHotKeysAvailable;
        internal bool IsExecutionLocked => installingUpdate || IsScriptActive;
        private bool IsScriptActive => scriptControlsLocked || scriptEditor?.IsScriptRun == true;

        private async void ScriptStart()
        {
            if (scriptEditor == null || IsExecutionLocked || scriptEditor.IsSelectingWindow ||
                scriptEditor.IsEditingCommand || !Enabled)
                return;

            if (scriptEditor.Commands.Count == 0)
            {
                AppPrompt.Show(this, "請先在腳本編輯器加入指令。", "尚無指令", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!scriptEditor.CanRunWithCurrentTarget())
            {
                AppPrompt.Show(this, "此腳本需要鎖定視窗。請先在腳本編輯器選擇目標視窗，再開始執行。",
                    "尚未鎖定視窗", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var visibleWindows = Application.OpenForms.Cast<Form>().Where(window => window.Visible)
                .Select(window => new { Window = window, State = window.WindowState }).ToArray();
            bool trackingWasPaused = IniSettings.WindowTrackingPaused;
            Exception failure = null;
            scriptControlsLocked = true;
            try
            {
                SetDashboardRunning(true);
                SetSecondaryWindowsRunning(true);
                int intervalSeconds = rbtnLoop.Checked ? loopIntervalSeconds : 0;
                Task execution = scriptEditor.RunScriptAsync(intervalSeconds, rbtnSingle.Checked,
                    rbtnLoopInTime.Checked ? runDurationSeconds : (int?)null, () =>
                    {
                        IniSettings.WindowTrackingPaused = true;
                        // Minimize owned windows before their owners hide them.
                        foreach (var entry in visibleWindows.Reverse())
                            if (!entry.Window.IsDisposed)
                                entry.Window.WindowState = FormWindowState.Minimized;

                        runStatus = new frmScriptRunStatus(txtStart.Text, txtStop.Text);
                        runStatus.Show();
                    });
                tmrUpdateLabel_Tick(this, EventArgs.Empty);
                tmrUpdateLabel.Start();
                await execution;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                failure = ex;
            }
            finally
            {
                try
                {
                    runStatus?.Dispose();
                    runStatus = null;
                    if (!IsDisposed && !Disposing)
                    {
                        IntPtr foreground = GetForegroundWindow();
                        foreach (var entry in visibleWindows)
                            if (!entry.Window.IsDisposed)
                                RestoreWithoutActivation(entry.Window, entry.State, foreground);
                        ResetScriptStatus();
                    }
                }
                finally
                {
                    IniSettings.WindowTrackingPaused = trackingWasPaused;
                    scriptControlsLocked = false;
                }
            }
            if (failure != null && !IsDisposed && !Disposing)
                AppPrompt.Show(this, failure.Message, "腳本執行失敗", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void ScriptStop() => scriptEditor?.StopScript();

        private const int SwShowNoActivate = 4;
        private const uint SwpNoSize = 0x0001;
        private const uint SwpNoMove = 0x0002;
        private const uint SwpNoActivate = 0x0010;

        [DllImport("user32.dll")]
        private static extern bool ShowWindow(IntPtr window, int command);

        [DllImport("user32.dll")]
        private static extern bool SetWindowPos(IntPtr window, IntPtr insertAfter, int x, int y, int width, int height, uint flags);

        [DllImport("user32.dll")]
        private static extern uint GetWindowThreadProcessId(IntPtr window, out uint processId);

        // 停止腳本後還原視窗，但不啟用，也不蓋過目前的前景視窗（例如遊戲）。
        private static void RestoreWithoutActivation(Form window, FormWindowState state, IntPtr foreground)
        {
            if (state != FormWindowState.Normal || window.WindowState != FormWindowState.Minimized)
            {
                window.WindowState = state;
                return;
            }

            ShowWindow(window.Handle, SwShowNoActivate);
            if (foreground != IntPtr.Zero && GetWindowThreadProcessId(foreground, out uint processId) != 0 &&
                processId != (uint)Environment.ProcessId)
                SetWindowPos(window.Handle, foreground, 0, 0, 0, 0, SwpNoMove | SwpNoSize | SwpNoActivate);
        }

        private void ResetScriptStatus()
        {
            tmrUpdateLabel.Stop();
            labCurrentCommand.Text = labNextCommand.Text = "—";
            SetDashboardRunning(false);
            SetSecondaryWindowsRunning(false);
            labLoopSeconds.Text = $"間隔 {loopIntervalSeconds} 秒";

        }
        #endregion

        #region 時間欄位
        int parsedTime = 0;
        TextBox timeField;
        private void TextBoxOnlyNumber_TextChanged(object sender, EventArgs e)
        {
            timeField = sender as TextBox;
            parsedTime = 0;
            int.TryParse(timeField.Text, out parsedTime);
            timeField.Text = Math.Max(0, Math.Min(999, parsedTime)).ToString();
            timeField.SelectionStart = (sender as TextBox).Text.Length;
            
            //計算循環秒數
            if (timeField.Name == "txtHours" || timeField.Name == "txtMinutes" || timeField.Name == "txtSeconds")
            {
                loopIntervalSeconds = int.Parse(txtHours.Text) * 3600 + int.Parse(txtMinutes.Text) * 60 + int.Parse(txtSeconds.Text);
                labLoopSeconds.Text = $"(總共 {loopIntervalSeconds} 秒)";
            }
            //計算結束秒數
            if (timeField.Name == "txtEndHours" || timeField.Name == "txtEndMinutes" || timeField.Name == "txtEndSeconds")
            {
                runDurationSeconds = int.Parse(txtEndHours.Text) * 3600 + int.Parse(txtEndMinutes.Text) * 60 + int.Parse(txtEndSeconds.Text);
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

        #region 熱鍵註冊與擷取
        private static readonly HashSet<string> ExcludedHotKeys = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "Esc", "Escape",
            "PrtSc", "PrintScreen", "Snapshot",
            "ScrLk", "Scroll", "ScrollLock",
            "Pause",
            "NumLock", "Num Lock"
        };

        private static readonly string[] FallbackHotKeys = { "F7", "F8", "F9", "F13", "F14" };

        internal static bool IsAllowedHotKey(string key) =>
            !string.IsNullOrWhiteSpace(key) && !ExcludedHotKeys.Contains(key.Trim());

        private void NormalizeHotKeys()
        {
            var bindings = new[] { txtStart.Text, txtStop.Text, scriptEditor.CoordinateHotKey };
            var used = new List<string>();
            for (int i = 0; i < bindings.Length; i++)
            {
                bindings[i] = bindings[i]?.Trim();
                if (IsAllowedHotKey(bindings[i]) && !used.Any(key => SameKey(key, bindings[i])))
                {
                    used.Add(bindings[i]);
                    continue;
                }
                bindings[i] = null;
            }

            for (int i = 0; i < bindings.Length; i++)
            {
                if (bindings[i] == null)
                {
                    bindings[i] = FallbackHotKeys.First(key => !used.Any(value => SameKey(key, value)));
                    used.Add(bindings[i]);
                }
            }

            txtStart.Text = bindings[0];
            txtStop.Text = bindings[1];
            scriptEditor.CoordinateHotKey = bindings[2];
            UpdateGlobalHotKeys();
        }

        internal bool IsExecutionHotKey(string key) =>
            SameKey(key, txtStart.Text) || SameKey(key, txtStop.Text);

        internal static bool SameKey(string first, string second)
        {
            if (string.Equals(first, second, StringComparison.OrdinalIgnoreCase))
                return true;
            return (string.Equals(first, "Shift", StringComparison.OrdinalIgnoreCase) && IsSideShift(second)) ||
                   (string.Equals(second, "Shift", StringComparison.OrdinalIgnoreCase) && IsSideShift(first));
        }

        private static bool IsSideShift(string key) =>
            string.Equals(key, "LShift", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(key, "RShift", StringComparison.OrdinalIgnoreCase);

        private TextBox capturingKeyField;
        private sealed record HotKeyBindings(string Start, string Stop, string Coordinates);
        private sealed record HotKeyCapture(IntPtr Window, TextBox Field);
        private volatile HotKeyBindings globalHotKeys;
        private HotKeyCapture hotKeyCapture;

        internal void UpdateGlobalHotKeys() =>
            globalHotKeys = new HotKeyBindings(txtStart.Text, txtStop.Text, scriptEditor.CoordinateHotKey);

        internal void BeginHotKeyCapture(Form window, TextBox field) =>
            Volatile.Write(ref hotKeyCapture, new HotKeyCapture(window.Handle, field));

        internal void EndHotKeyCapture(TextBox field)
        {
            var capture = Volatile.Read(ref hotKeyCapture);
            if (capture?.Field == field)
                Interlocked.CompareExchange(ref hotKeyCapture, null, capture);
        }

        private void txtControl_Enter(object sender, EventArgs e)
        {
            capturingKeyField = (TextBox)sender;
            BeginHotKeyCapture(this, capturingKeyField);
        }

        internal bool CaptureFocusedKey(Keys key) => CaptureBindingKey(KeyboardHook.FormatKeyValue(key));

        internal void DispatchKeyboardInput(Action send) => kbHook.DispatchOwnInput(send);

        private void txtControl_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {
            e.IsInputKey = true;
        }

        private void txtControl_KeyDown(object sender, KeyEventArgs e)
        {
            if (ReferenceEquals(sender, capturingKeyField) && CaptureFocusedKey(e.KeyCode))
                e.SuppressKeyPress = true;
        }

        private void txtControl_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = true;
        }

        private void txtControl_Leave(object sender, EventArgs e)
        {
            EndHotKeyCapture((TextBox)sender);
            if (ReferenceEquals(capturingKeyField, sender))
                capturingKeyField = null;
        }

        private bool HandleGlobalKeyDown(string key)
        {
            var bindings = globalHotKeys;
            if (bindings == null || installingUpdate)
                return false;

            // 掛鉤執行緒讀取熱鍵設定，並將介面操作交回 UI 執行緒。
            // 執行期間只接受停止熱鍵。
            if (scriptControlsLocked)
                return SameKey(key, bindings.Stop) && QueueHotKeyAction(ScriptStop);

            if (scriptEditor.IsSelectingWindow)
                return SameKey(key, "Esc") && QueueHotKeyAction(scriptEditor.StopWindowSelection);

            var capture = Volatile.Read(ref hotKeyCapture);
            if (capture != null && capture.Window == GetForegroundWindow() &&
                ReferenceEquals(Interlocked.CompareExchange(ref hotKeyCapture, null, capture), capture))
            {
                return QueueHotKeyAction(() =>
                {
                    if (capture.Field.Focused)
                        CaptureBindingKey(key);
                });
            }

            // 設定座標熱鍵只在按下「開始設定」後有效，Esc 結束設定。
            if (scriptEditor.IsCapturingCoordinates)
            {
                if (SameKey(key, "Esc"))
                    return QueueHotKeyAction(scriptEditor.StopCoordinateCapture);
                if (SameKey(key, bindings.Coordinates))
                {
                    Point position = MouseInput.CurrentPosition();
                    return QueueHotKeyAction(() => scriptEditor.CaptureCoordinates(position));
                }
            }

            if (SameKey(key, bindings.Start))
                return QueueHotKeyAction(ScriptStart);
            if (SameKey(key, bindings.Stop))
                return QueueHotKeyAction(ScriptStop);
            return false;
        }

        [DllImport("user32.dll")]
        private static extern IntPtr GetForegroundWindow();

        private bool QueueHotKeyAction(Action action)
        {
            BeginInvoke(new Action(() =>
            {
                if (!appLifetime.IsCancellationRequested && Enabled)
                    action();
            }));
            return true;
        }

        private bool CaptureBindingKey(string key)
        {
            if (IsExecutionLocked || scriptEditor?.IsSelectingWindow == true)
                return false;

            var field = capturingKeyField;
            if (field?.Focused != true)
                return scriptEditor?.CaptureKey(key) == true;

            string other = field == txtStart ? txtStop.Text : txtStart.Text;
            bool duplicate = SameKey(key, other) || SameKey(key, scriptEditor?.CoordinateHotKey);
            bool allowed = IsAllowedHotKey(key);
            if (allowed && !duplicate)
            {
                field.Text = key;
                UpdateGlobalHotKeys();
            }
            startButton.Focus();
            if (!allowed || duplicate)
                ShowRejectedHotKey(allowed);
            return true;
        }

        internal void ShowRejectedHotKey(bool allowed)
        {
            BeginInvoke(new Action(() =>
            {
                if (!IsExecutionLocked)
                    AppPrompt.Show(this,
                        allowed ? "這個按鍵已用於其他快捷鍵。" : "Esc、PrtSc、ScrLk、Pause 和 Num Lock 無法設為全域快捷鍵。",
                        "快捷鍵", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }));
        }

        #endregion

        #region 執行狀態與操作
        private void tmrUpdateLabel_Tick(object sender, EventArgs e)
        {
            if (scriptEditor == null || !scriptEditor.IsScriptRun)
                return;

            DateTime now = DateTime.Now;
            DateTime endTime = scriptEditor.EndTime;
            string deadline = "未設定";
            if (endTime != DateTime.MaxValue)
            {
                deadline = FormatCountdown(endTime - now);
                labStatus.Text = $"執行中 · {deadline}";
            }

            var interval = scriptEditor.NextRunTime - now;
            labLoopSeconds.Text = interval > TimeSpan.Zero
                ? $"下次執行 {FormatCountdown(interval)}"
                : "正在執行";
            var command = scriptEditor.CurrentCommand;
            var waitTime = scriptEditor.WaitUntil - now;
            labCurrentCommand.Text = DescribeCommand(command);
            labNextCommand.Text = DescribeCommand(scriptEditor.NextCommand);
            string countdown = waitTime > TimeSpan.Zero ? $"等待指令 {FormatCountdown(waitTime)}" : labLoopSeconds.Text;
            runStatus?.UpdateStatus(deadline, countdown, labCurrentCommand.Text, labNextCommand.Text);
        }

        private static string FormatCountdown(TimeSpan remaining)
        {
            var time = TimeSpan.FromSeconds(Math.Max(0, Math.Ceiling(remaining.TotalSeconds)));
            return $"{(int)time.TotalHours:00}:{time.Minutes:00}:{time.Seconds:00}";
        }

        private static string DescribeCommand(ScriptCommand command) =>
            command == null ? "—" :
            string.IsNullOrWhiteSpace(command.Info) ? $"{command.Type} · {command.Function} {command.Command}" :
            $"{command.Type} · {command.Info}";

        private void labStart_Click(object sender, EventArgs e)
        {
            ScriptStart();
        }

        private void labStop_Click(object sender, EventArgs e)
        {
            ScriptStop();
        }

        #endregion

        #region 結束程式與儲存
        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                if (scriptEditor == null)
                {
                    kbHook.Stop();
                    appLifetime.Cancel();
                    return;
                }

                if (IsScriptActive)
                {
                    if (e.CloseReason != CloseReason.WindowsShutDown && e.CloseReason != CloseReason.TaskManagerClosing)
                    {
                        e.Cancel = true;
                        return;
                    }
                    ScriptStop();
                    kbHook.Stop();
                    appLifetime.Cancel();
                    return;
                }

                if (scriptEditor.IsEditingCommand)
                    scriptEditor.CancelCommandEdit();

                if (!installingUpdate && !ConfirmScriptSaved("關閉程式"))
                {
                    e.Cancel = true;
                    return;
                }

                IniSettings.FinishSession();
                ScriptStop();
                kbHook.Stop();
                appLifetime.Cancel();
            }
            catch (Exception ex)
            {
                log.Error(ex);
                e.Cancel = true;
                AppPrompt.Show(this, ex.Message, "無法關閉程式", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ConfirmScriptSaved(string title)
        {
            scriptEditor.CommitPendingEdit();
            if (!scriptEditor.IsDirty)
                return true;

            var answer = AppPrompt.Show(this, "要儲存目前的腳本嗎？", title,
                MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
            return answer == DialogResult.No ||
                (answer == DialogResult.Yes && scriptEditor.SaveScripts() == DialogResult.OK);
        }

        #endregion

        #region 視窗拖曳與按鈕
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnMinimum_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        #endregion

        #region 檢查更新與啟動更新器
        private const string PendingNotesVersion = "PendingNotesVersion";
        private const string PendingNotesText = "PendingNotesText";
        private readonly CancellationTokenSource appLifetime = new CancellationTokenSource();
        private bool checkingUpdate;
        private volatile bool installingUpdate;

        private async Task CheckUpdateAsync(bool manual)
        {
            if (checkingUpdate || scriptEditor == null || IsExecutionLocked)
                return;

            if (!update.IsInstalled)
            {
                if (manual)
                    AppPrompt.Show(this, "目前的啟動方式不支援自動更新。請從 GitHub Releases 下載 MapleMacro 可攜版，完整解壓縮後從根目錄啟動。", "檢查更新");
                return;
            }

            checkingUpdate = true;
            menuCheckUpdate.Enabled = false;
            string previousStatus = labStatus.Text;
            string updateStatus = null;

            void SetUpdateStatus(string text)
            {
                menuCheckUpdate.Text = text;
                labStatus.Text = updateStatus = text;
            }

            // 檢查期間介面仍可操作。有其他工作或對話框時，不要插入更新流程。
            bool CanContinue() => !IsDisposed && !IsExecutionLocked && !scriptEditor.IsSelectingWindow &&
                !scriptEditor.IsEditingCommand && CanFocus;

            try
            {
                SetUpdateStatus("正在檢查更新…");
                var available = await update.CheckAsync(appLifetime.Token);
                appLifetime.Token.ThrowIfCancellationRequested();
                if (!CanContinue())
                    return;
                if (available == null)
                {
                    if (manual)
                        AppPrompt.Show(this, $"目前版本 {update.CurrentVersion}。沒有可安裝的新版。", "檢查更新");
                    return;
                }

                var release = available.TargetFullRelease;
                string summary = $"目前版本  {update.CurrentVersion}\r\n最新版本  {release.Version}\r\n" +
                    $"下載大小  約 {update.DownloadSize(available) / 1048576d:0.0} MB\r\n\r\n是否下載並安裝更新？";
                if (!string.IsNullOrWhiteSpace(release.NotesMarkdown))
                    summary += "\r\n\r\n更新內容\r\n" + release.NotesMarkdown;
                if (AppPrompt.Show(this, summary, "有新版本可更新", MessageBoxButtons.YesNo,
                    MessageBoxIcon.Information) != DialogResult.Yes)
                    return;

                if (!CanContinue() || !ConfirmScriptSaved("安裝更新") || !CanContinue())
                    return;

                installingUpdate = true;
                startButton.Enabled = false;
                scriptMenu.Enabled = false;
                SetSecondaryWindowsRunning(true);
                SetUpdateStatus("正在下載更新…");
                bool usesDelta = update.UsesDelta(available);
                var progress = new Progress<int>(percent =>
                {
                    // Velopack 的差異更新在 70% 完成下載，接著合併檔案。
                    if (installingUpdate && !IsDisposed)
                        SetUpdateStatus(usesDelta && percent == 70 ? "正在套用差異更新…" : $"正在下載更新 {percent}%");
                });
                await update.DownloadAsync(available, ((IProgress<int>)progress).Report, appLifetime.Token);
                appLifetime.Token.ThrowIfCancellationRequested();

                // Velopack exits immediately once the restart has been scheduled.
                IniSettings.Set("Session", PendingNotesVersion, release.Version.ToString());
                IniSettings.Set("Session", PendingNotesText, JsonConvert.SerializeObject(release.NotesMarkdown ?? ""));
                IniSettings.SaveConfigFile();
                SetUpdateStatus("正在重新啟動…");
                update.ApplyAndRestart(available);
            }
            catch (OperationCanceledException) when (appLifetime.IsCancellationRequested)
            {
            }
            catch (Exception ex)
            {
                log.Error(ex);
                if ((manual || installingUpdate) && !IsDisposed)
                    AppPrompt.Show(this, UpdateService.DescribeError(ex), installingUpdate ? "安裝更新失敗" : "檢查更新失敗",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (installingUpdate)
                {
                    installingUpdate = false;
                    if (!IsDisposed && !Disposing)
                    {
                        startButton.Enabled = true;
                        scriptMenu.Enabled = true;
                        SetSecondaryWindowsRunning(false);
                    }
                }
                checkingUpdate = false;
                if (!IsDisposed && !Disposing)
                {
                    menuCheckUpdate.Enabled = !IsExecutionLocked;
                    menuCheckUpdate.Text = "檢查更新";
                    // 檢查期間執行過腳本時，保留較新的狀態文字。
                    if (labStatus.Text == updateStatus)
                        labStatus.Text = previousStatus;
                }
            }
        }

        private void ShowInstalledReleaseNotes()
        {
            if (IniSettings.Read("Session", PendingNotesVersion, "") != update.CurrentVersion)
                return;

            string notes = JsonConvert.DeserializeObject<string>(IniSettings.Read("Session", PendingNotesText, "\"\""));
            IniSettings.Set("Session", PendingNotesVersion, "");
            IniSettings.Set("Session", PendingNotesText, "");
            if (string.IsNullOrWhiteSpace(notes))
                return;

            releaseNotes = new frmReleaseNotes(this, notes);
            releaseNotes.FormClosed += (sender, args) => releaseNotes = null;
            releaseNotes.Show(this);
        }

        private async void menuCheckUpdate_Click(object sender, EventArgs e) => await CheckUpdateAsync(true);

        #endregion

        #region 操作狀態與腳本編輯器開關
        private void SetDashboardRunning(bool running)
        {
            bool mainHasFocus = ContainsFocus;
            startButton.Enabled = !running;
            stopButton.Enabled = running;
            if (running && mainHasFocus)
                stopButton.Focus();

            // Keep the title bar active so the borderless window remains draggable while a
            // script is running. Its window actions and all other settings stay locked.
            panelTitleBar.Enabled = true;
            btnMinimum.Enabled = btnClose.Enabled = !running;
            scriptMenu.Enabled = executionSettings.Enabled = !running;
            menuCheckUpdate.Enabled = !running && !checkingUpdate;
            labStatus.Text = running ? "執行中" : globalHotKeysAvailable ? "待命" : $"全域熱鍵未啟用 ({kbHook.InstallError})";
            labStatus.ForeColor = running ? Color.FromArgb(15, 112, 81) : Color.FromArgb(70, 90, 114);
        }

        // 編輯指令期間鎖定執行設定、開始按鈕、腳本選單與編輯器開關。
        internal void SetCommandEditing(bool editing)
        {
            startButton.Enabled = executionSettings.Enabled = scriptMenu.Enabled = btnScriptEditor.Enabled = !editing;
        }

        private void SetSecondaryWindowsRunning(bool running)
        {
            if (!scriptEditor.IsDisposed)
                scriptEditor.SetEditorRunning(running);

            if (releaseNotes != null && !releaseNotes.IsDisposed)
                releaseNotes.Enabled = !running;
        }

        private void btnScriptEditor_Click(object sender, EventArgs e)
        {
            if (scriptEditor == null || scriptEditor.IsDisposed || IsExecutionLocked)
                return;
            if (scriptEditor.Visible)
                scriptEditor.Hide();
            else
                ShowScriptEditor();
            UpdateScriptEditorButton();
        }

        private void ShowScriptEditor()
        {
            scriptEditor.Show(this);
            scriptEditor.FitCommandPanel();
        }

        private void UpdateScriptEditorButton()
        {
            bool isOpen = scriptEditor?.Visible == true;
            btnScriptEditor.Checked = isOpen;
            btnScriptEditor.Text = isOpen ? "腳本編輯器（開啟）" : "腳本編輯器（關閉）";
            btnScriptEditor.AccessibleName = btnScriptEditor.Text;
            bool enabled = btnScriptEditor.Enabled && scriptMenu.Enabled;
            btnScriptEditor.BackColor = !enabled ? Color.FromArgb(229, 233, 239) :
                isOpen ? Color.FromArgb(218, 235, 255) : Color.FromArgb(239, 244, 250);
            btnScriptEditor.ForeColor = !enabled ? Color.FromArgb(148, 158, 170) :
                isOpen ? Color.FromArgb(19, 68, 130) : Color.FromArgb(27, 43, 63);
        }

        private void btnScriptEditor_Paint(object sender, PaintEventArgs e)
        {
            var button = (ToolStripButton)sender;
            if (button.Width < 2 || button.Height < 2)
                return;

            var border = Rectangle.Inflate(new Rectangle(Point.Empty, button.Size), -1, -1);
            using var pen = new Pen(button.Checked ? Color.FromArgb(103, 153, 214) : Color.FromArgb(174, 191, 212));
            e.Graphics.DrawRectangle(pen, border);
        }

        #endregion

    }
}
