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
        int originalRunDurationSeconds = 0;
        private readonly KeyboardHook kbHook = new KeyboardHook();
        private bool globalHotKeysAvailable;
        private readonly UpdateService update = UpdateService.Instance;
        private frmScriptEditor scriptEditor;
        public ILog log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        #endregion

        #region 初始化與模式切換
        public MainForm()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;

            WindowSnap.Attach(this, movesAttachedWindows: true);
            labCaption.MouseDown += panelTitleBar_MouseDown;
            this.Icon = Resources.Icon;
            //鍵盤事件處理
            kbHook.CaptureKeyDown = HandleGlobalKeyDown;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            try
            {
                IniSettings.ReadConfigFile();

                Directory.CreateDirectory(AppDataPaths.ScriptsDirectory);
                if (!File.Exists(AppDataPaths.LogConfiguration))
                    File.WriteAllText(AppDataPaths.LogConfiguration, Resources.log4net_config);
                log4net.Config.XmlConfigurator.ConfigureAndWatch(new FileInfo(AppDataPaths.LogConfiguration));

                // 還原熱鍵與執行模式。
                IniSettings.BindField("HotKeys", "開始", txtStart);
                IniSettings.BindField("HotKeys", "停止", txtStop);
                IniSettings.BindField("Execution", "執行間隔(時)", txtHours);
                IniSettings.BindField("Execution", "執行間隔(分)", txtMinutes);
                IniSettings.BindField("Execution", "執行間隔(秒)", txtSeconds);
                IniSettings.BindField("Execution", "限時(時)", txtEndHours);
                IniSettings.BindField("Execution", "限時(分)", txtEndMinutes);
                IniSettings.BindField("Execution", "限時(秒)", txtEndSeconds);
                string mode = IniSettings.Read("Execution", "Mode", "Loop");
                if (mode == "Single")
                    rbtnSingle.Checked = true;
                else if (mode == "Timed")
                    rbtnLoopInTime.Checked = true;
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
            try
            {
                scriptEditor = new frmScriptEditor(this);
                NormalizeHotKeys();
                globalHotKeysAvailable = kbHook.Start();
                if (!globalHotKeysAvailable)
                {
                    labStatus.Text = $"全域熱鍵未啟用 ({kbHook.InstallError})";
                    log.Warn($"全域鍵盤掛鉤安裝失敗，Win32 錯誤 {kbHook.InstallError}。");
                }
                scriptEditor.VisibleChanged += (editor, args) =>
                {
                    if (!IsExecutionLocked && WindowState != FormWindowState.Minimized && Visible &&
                        !scriptEditor.IsSelectingWindow)
                        UpdateScriptEditorButton();
                };
                if (IniSettings.WasOpen("frmScriptEditor", true))
                    ShowScriptEditor();
                UpdateScriptEditorButton();
                scriptEditor.RestorePreviousScript();
                ShowInstalledReleaseNotes();
                await CheckUpdateAsync(false);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                AppPrompt.Show(this, ex.Message, "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ScriptType_CheckedChanged(object sender, EventArgs e)
        {
            if (!(sender is RadioButton option) || !option.Checked)
                return;

            intervalRow.Visible = rbtnLoop.Checked;
            durationRow.Visible = rbtnLoopInTime.Checked;
            labLoopSeconds.Visible = rbtnLoop.Checked;

            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
                IniSettings.Set("Execution", "Mode", rbtnLoopInTime.Checked ? "Timed" : rbtnSingle.Checked ? "Single" : "Loop");
        }

        #endregion

        #region 啟動、停止腳本
        private bool scriptControlsLocked;
        private frmScriptRunStatus runStatus;
        internal bool IsExecutionLocked => installingUpdate || IsScriptActive;
        private bool IsScriptActive => scriptControlsLocked || scriptEditor?.IsScriptRun == true;

        private async void ScriptStart()
        {
            if (scriptEditor == null || IsExecutionLocked || scriptEditor.IsSelectingWindow || !Enabled)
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

            originalRunDurationSeconds = runDurationSeconds;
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
                        foreach (var entry in visibleWindows)
                            if (!entry.Window.IsDisposed)
                                entry.Window.WindowState = entry.State;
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

        private void ResetScriptStatus()
        {
            tmrUpdateLabel.Stop();
            labCurrentCommand.Text = labNextCommand.Text = "—";
            SetDashboardRunning(false);
            SetSecondaryWindowsRunning(false);
            labLoopSeconds.Text = $"間隔 {loopIntervalSeconds} 秒";

            if (rbtnLoopInTime.Checked)
            {
                int hours = originalRunDurationSeconds / 3600; // 取得小時數
                int minutes = (originalRunDurationSeconds % 3600) / 60; // 取得分鐘數
                int seconds = originalRunDurationSeconds % 60; // 取得秒數

                txtEndHours.Text = hours.ToString();
                txtEndMinutes.Text = minutes.ToString();
                txtEndSeconds.Text = seconds.ToString();
            }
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

        private void txtControl_Enter(object sender, EventArgs e)
        {
            capturingKeyField = (TextBox)sender;
        }

        internal bool CaptureFocusedKey(Keys key) => kbHook.CaptureFromControl(key, CaptureBindingKey);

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
            if (ReferenceEquals(capturingKeyField, sender))
                capturingKeyField = null;
        }

        private bool HandleGlobalKeyDown(string key)
        {
            if (scriptEditor == null)
                return false;

            // 執行期間只接受停止熱鍵。
            if (IsExecutionLocked)
            {
                if (!SameKey(key, txtStop.Text))
                    return false;

                BeginInvoke(new Action(ScriptStop));
                return true;
            }

            if (scriptEditor.IsSelectingWindow)
            {
                if (!SameKey(key, "Esc"))
                    return false;

                BeginInvoke(new Action(scriptEditor.StopWindowSelection));
                return true;
            }

            if (IsBindingWindowForeground() && CaptureBindingKey(key))
                return true;
            if (!Enabled)
                return false;
            if (SameKey(key, txtStart.Text))
            {
                BeginInvoke(new Action(ScriptStart));
                return true;
            }

            return scriptEditor.HandleCoordinateHotKey(key);
        }

        [DllImport("user32.dll")]
        private static extern IntPtr GetForegroundWindow();

        private bool IsBindingWindowForeground()
        {
            IntPtr foreground = GetForegroundWindow();
            return foreground != IntPtr.Zero &&
                   ((IsHandleCreated && foreground == Handle) ||
                    (scriptEditor?.IsHandleCreated == true && foreground == scriptEditor.Handle));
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
                field.Text = key;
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
            var commands = scriptEditor.Commands;
            string savedPath = scriptEditor.ScriptFilePath;
            bool changed = string.IsNullOrEmpty(savedPath) || !File.Exists(savedPath)
                ? commands.Count > 0
                : !(JsonFile.Read<BindingList<ScriptCommand>>(savedPath)?.SequenceEqual(commands) ?? false);
            if (!changed)
                return true;

            var answer = AppPrompt.Show(this, "要儲存目前的腳本嗎？", title,
                MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
            return answer == DialogResult.No ||
                (answer == DialogResult.Yes && scriptEditor.SaveScripts() == DialogResult.OK);
        }

        #endregion

        #region 視窗拖曳與按鈕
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
        private DateTime lastUpdateCheck;
        private bool checkingUpdate;
        private bool installingUpdate;
        private bool skipAutomaticUpdates;

        private async void tmrCheckUpdate_Tick(object sender, EventArgs e)
        {
            if (update.IsInstalled && !skipAutomaticUpdates && (DateTime.Now - lastUpdateCheck).TotalMinutes >= 60)
                await CheckUpdateAsync(false);
        }

        private async Task CheckUpdateAsync(bool manual)
        {
            if (checkingUpdate || scriptEditor == null || IsExecutionLocked)
                return;

            if (!update.IsInstalled)
            {
                if (manual)
                    AppPrompt.Show(this, "這份程式尚未透過 Velopack 安裝。請從 GitHub Releases 下載安裝檔後使用自動更新。", "檢查更新");
                return;
            }

            checkingUpdate = true;
            lastUpdateCheck = DateTime.Now;
            btnCheckUpdate.Enabled = false;
            if (manual)
                btnCheckUpdate.Text = "檢查更新中…";
            try
            {
                var available = await update.CheckAsync();
                appLifetime.Token.ThrowIfCancellationRequested();
                if (IsExecutionLocked || scriptEditor.IsSelectingWindow || IsDisposed)
                    return;
                if (available == null)
                {
                    if (manual)
                        AppPrompt.Show(this, $"目前版本 {update.CurrentVersion}。沒有可安裝的新版。", "檢查更新");
                    return;
                }

                var release = available.TargetFullRelease;
                string summary = $"目前版本  {update.CurrentVersion}\r\n最新版本  {release.Version}\r\n\r\n是否下載並安裝更新？";
                if (!string.IsNullOrWhiteSpace(release.NotesMarkdown))
                    summary += "\r\n\r\n更新內容\r\n" + release.NotesMarkdown;
                if (AppPrompt.Show(this, summary, "有新版本可更新", MessageBoxButtons.YesNo,
                    MessageBoxIcon.Information) != DialogResult.Yes)
                {
                    skipAutomaticUpdates = true;
                    return;
                }

                if (!ConfirmScriptSaved("安裝更新"))
                    return;

                installingUpdate = true;
                startButton.Enabled = false;
                btnScriptEditor.Enabled = false;
                SetSecondaryWindowsRunning(true);
                btnCheckUpdate.Text = "正在下載更新…";
                var progress = new Progress<int>(percent =>
                {
                    if (installingUpdate && !IsDisposed)
                        btnCheckUpdate.Text = $"正在下載更新 {percent}%";
                });
                await update.DownloadAsync(available, ((IProgress<int>)progress).Report, appLifetime.Token);
                appLifetime.Token.ThrowIfCancellationRequested();

                // Velopack exits immediately once the restart has been scheduled.
                IniSettings.Set("Session", PendingNotesVersion, release.Version.ToString());
                IniSettings.Set("Session", PendingNotesText, JsonConvert.SerializeObject(release.NotesMarkdown ?? ""));
                IniSettings.SaveConfigFile();
                btnCheckUpdate.Text = "正在重新啟動…";
                update.ApplyAndRestart(available);
            }
            catch (OperationCanceledException) when (appLifetime.IsCancellationRequested)
            {
            }
            catch (Exception ex)
            {
                log.Error(ex);
                if ((manual || installingUpdate) && !IsDisposed)
                    AppPrompt.Show(this, ex.Message, installingUpdate ? "安裝更新失敗" : "檢查更新失敗",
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
                        btnScriptEditor.Enabled = true;
                        SetSecondaryWindowsRunning(false);
                    }
                }
                checkingUpdate = false;
                if (!IsDisposed && !Disposing)
                {
                    btnCheckUpdate.Enabled = !IsExecutionLocked;
                    btnCheckUpdate.Text = "檢查更新";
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
            if (!string.IsNullOrWhiteSpace(notes))
                new frmReleaseNotes(this, notes).Show(this);
        }

        private async void btnCheckUpdate_Click(object sender, EventArgs e) => await CheckUpdateAsync(true);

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
            tbMenuBar.Enabled = executionSettings.Enabled = !running;
            btnCheckUpdate.Enabled = !running && !checkingUpdate;
            labStatus.Text = running ? "執行中" : globalHotKeysAvailable ? "待命" : $"全域熱鍵未啟用 ({kbHook.InstallError})";
            labStatus.ForeColor = running ? Color.FromArgb(15, 112, 81) : Color.FromArgb(70, 90, 114);
        }

        private void SetSecondaryWindowsRunning(bool running)
        {
            if (!scriptEditor.IsDisposed)
                scriptEditor.SetEditorRunning(running);

            var notes = Application.OpenForms["frmReleaseNotes"];
            if (notes != null)
                notes.Enabled = !running;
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
            WindowLayout.ArrangeMainAndEditor(this, scriptEditor);
        }

        private void UpdateScriptEditorButton()
        {
            bool isOpen = scriptEditor?.Visible == true;
            btnScriptEditor.Text = isOpen ? "腳本編輯器（開啟）" : "腳本編輯器（隱藏）";
            btnScriptEditor.AccessibleName = btnScriptEditor.Text;
            btnScriptEditor.BackColor = isOpen ? Color.FromArgb(218, 235, 255) : Color.FromArgb(239, 244, 250);
            btnScriptEditor.ForeColor = isOpen ? Color.FromArgb(19, 68, 130) : Color.FromArgb(27, 43, 63);
        }

        #endregion
    }
}
