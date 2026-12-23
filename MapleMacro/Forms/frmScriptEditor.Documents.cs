using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace MapleMacro
{
    public partial class frmScriptEditor
    {
        private List<ScriptCommand> savedCommands;
        private bool applyingScriptSettings;
        private string pendingImportName;

        internal string ScriptFilePath { get; private set; } = "";
        internal bool IsDirty => savedCommands != null && !Commands.SequenceEqual(savedCommands);

        internal void InitializeScriptSession()
        {
            ApplyScriptSettings(ScriptPreferences.Read(), resetDraft: true);
            RememberSavedState();

            txtSetPoint.TextChanged += (sender, args) => UpdateScriptSettings();
            foreach (var option in new[] { chbStop, chbBringTargetForward, chbLockPoint })
                option.CheckedChanged += (sender, args) => UpdateScriptSettings();
            Commands.ListChanged += (sender, args) => RefreshScriptFileStatus();
            dgvCommand.CellValueChanged += (sender, args) => RefreshScriptFileStatus();
            mainForm.WatchScriptControls();
            UpdateScriptSettings();
        }

        internal void UpdateScriptSettings()
        {
            if (applyingScriptSettings || savedCommands == null)
                return;
            ScriptPreferences.Save(CaptureScriptSettings());
            RefreshScriptFileStatus();
        }

        internal void CommitPendingEdit() => dgvCommand.EndEdit();

        private ScriptDocument CaptureDocument() =>
            new() { Commands = Commands.Select(command => command.Copy()).ToList(), Settings = CaptureScriptSettings() };

        private ScriptSettings CaptureScriptSettings()
        {
            var settings = new ScriptSettings
            {
                Editor = new ScriptEditorSettings
                {
                    StopWhenWindowCloses = chbStop.Checked,
                    BringTargetForward = chbBringTargetForward.Checked,
                    LockCoordinates = chbLockPoint.Checked
                }
            };
            settings.HotKeys.CaptureCoordinates = CoordinateHotKey;
            mainForm.ReadScriptControls(settings);
            return settings;
        }

        private void ApplyScriptSettings(ScriptSettings settings, bool resetDraft = false)
        {
            bool wasApplying = applyingScriptSettings;
            applyingScriptSettings = true;
            try
            {
                var editor = settings.Editor;
                if (resetDraft)
                    ResetEditorDraft();
                else if (chbLockPoint.Checked != editor.LockCoordinates)
                    ClearCapturedCoordinates();
                chbStop.Checked = editor.StopWhenWindowCloses;
                chbBringTargetForward.Checked = editor.BringTargetForward;
                chbLockPoint.Checked = editor.LockCoordinates;
                CoordinateHotKey = settings.HotKeys.CaptureCoordinates;
                mainForm.ApplyScriptControls(settings);
                RefreshWindowOptions();
            }
            finally
            {
                applyingScriptSettings = wasApplying;
            }
        }

        private void ResetEditorDraft()
        {
            chbLockWindow.Checked = false;
            targetIdentity = null;
            DetachTargetWindow();
            cmbMouseType.SelectedIndex = 0;
            cmbKeyType.SelectedIndex = 0;
            ClearCapturedCoordinates();
            txtKeyCommand.Clear();
            txtKeyinText.Clear();
            MainForm.ApplyScriptTime(default, txtSleepHours, txtSleepMinutes, txtSleepSeconds);
            MainForm.ApplyScriptNumber(txtSleepMilliseconds, 0);
        }

        private void OpenScript(string path)
        {
            var (document, requiresUpgrade) = ScriptFile.Read(path);
            if (requiresUpgrade)
            {
                bool sameFile = string.Equals(Path.GetExtension(path), ScriptFile.Extension, StringComparison.OrdinalIgnoreCase);
                string destination = sameFile ? path : Path.ChangeExtension(path, ScriptFile.Extension);
                bool overwrite = sameFile || File.Exists(destination);
                string message = "偵測到此腳本為舊版格式，將會自動轉換為最新格式並儲存，是否繼續？";
                if (!sameFile && overwrite)
                    message += $"\r\n\r\n同一資料夾已存在「{Path.GetFileName(destination)}」。繼續將覆蓋該檔案。";
                if (AppPrompt.Show(mainForm, message, "升級腳本格式", MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) != DialogResult.Yes)
                    return;

                ScriptFile.Write(destination, document, allowOverwrite: overwrite);
                path = destination;
            }

            ReplaceDocument(document, path);
        }

        private void ReplaceDocument(ScriptDocument document, string path, string importName = null, bool resetDraft = false)
        {
            applyingScriptSettings = true;
            try
            {
                ApplyScriptSettings(document.Settings, resetDraft);
                Commands.RaiseListChangedEvents = false;
                try
                {
                    Commands.Clear();
                    foreach (var command in document.Commands)
                        Commands.Add(command);
                }
                finally
                {
                    Commands.RaiseListChangedEvents = true;
                    Commands.ResetBindings();
                }
                dgvCommand.CurrentCell = null;
                SetDocumentState(path, importName);
            }
            finally
            {
                applyingScriptSettings = false;
            }
            UpdateScriptSettings();
        }

        private void SetDocumentState(string path, string importName = null)
        {
            ScriptFilePath = path ?? "";
            pendingImportName = importName;
            RememberSavedState();
            IniSettings.SaveLastScripts(ScriptFilePath);
            RefreshScriptFileStatus();
        }

        private void RememberSavedState()
        {
            savedCommands = pendingImportName == null
                ? Commands.Select(command => command.Copy()).ToList()
                : new List<ScriptCommand>();
        }

        private void RefreshScriptFileStatus()
        {
            if (applyingScriptSettings || savedCommands == null)
                return;
            bool dirty = IsDirty;
            string name = string.IsNullOrEmpty(ScriptFilePath)
                ? $"{pendingImportName ?? "未命名"}（尚未儲存）"
                : Path.GetFileName(ScriptFilePath);
            txtScriptFileName.Text = dirty ? $"{name} · 有修改" : name;
            mainForm.ShowScriptFileStatus(ScriptFilePath, dirty, pendingImportName);
        }

        internal void NewScript()
        {
            if (ConfirmReplacingCommands("開新腳本", "開新腳本會清空目前的指令清單。要繼續嗎？"))
                ReplaceDocument(new ScriptDocument(), "", resetDraft: true);
        }

        internal void OpenScript()
        {
            if (!ConfirmReplacingCommands("開啟腳本", "開啟其他腳本會取代目前的指令清單。要繼續嗎？"))
                return;

            using var dialog = new OpenFileDialog
            {
                InitialDirectory = AppDataPaths.ScriptsDirectory,
                Filter = ScriptFile.OpenFilter,
                CheckFileExists = true,
                Title = "開啟腳本"
            };
            if (DialogPlacement.ShowFileDialog(dialog, mainForm) != DialogResult.OK)
                return;

            try { OpenScript(dialog.FileName); }
            catch (Exception ex)
            {
                log.Error(ex);
                AppPrompt.Show(mainForm, ex.Message, "無法載入腳本", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        internal void ImportLegacyScript()
        {
            if (!ConfirmReplacingCommands("匯入舊版腳本", "匯入舊版腳本會取代目前的指令清單。要繼續嗎？",
                confirmSavedCommands: true))
                return;

            using var dialog = new OpenFileDialog
            {
                InitialDirectory = AppDataPaths.ScriptsDirectory,
                Filter = ScriptFile.OpenFilter,
                CheckFileExists = true,
                Title = "匯入舊版腳本"
            };
            if (DialogPlacement.ShowFileDialog(dialog, mainForm) != DialogResult.OK)
                return;

            try { ImportLegacyScript(dialog.FileName); }
            catch (Exception ex)
            {
                log.Error(ex);
                AppPrompt.Show(mainForm, ex.Message, "無法匯入舊版腳本", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ImportLegacyScript(string path)
        {
            var (document, _) = ScriptFile.Read(path);
            ReplaceDocument(document, "", Path.GetFileNameWithoutExtension(path));
            SaveScripts();
        }

        private bool ConfirmReplacingCommands(string title, string message, bool confirmSavedCommands = false)
        {
            CommitPendingEdit();
            bool needsConfirmation = confirmSavedCommands ? Commands.Count > 0 : IsDirty;
            return !needsConfirmation ||
                AppPrompt.Show(mainForm, message, title, MessageBoxButtons.YesNo) == DialogResult.Yes;
        }

        internal DialogResult SaveScripts(bool notifySaved = false, bool saveAs = false)
        {
            CommitPendingEdit();
            IWin32Window owner = mainForm;
            if (Commands.Count == 0)
            {
                AppPrompt.Show(owner, "腳本指令清單為空白，無法儲存腳本。", "儲存腳本",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return DialogResult.Cancel;
            }

            try
            {
                // 已開啟或已儲存過的腳本直接覆寫原檔，不再詢問儲存位置。
                if (!saveAs && pendingImportName == null && !string.IsNullOrEmpty(ScriptFilePath))
                {
                    string path = ScriptFilePath;
                    ScriptFile.Write(path, CaptureDocument());
                    SetDocumentState(path);
                    if (notifySaved)
                        AppPrompt.Show(owner, $"已儲存腳本「{Path.GetFileName(path)}」。", "儲存腳本",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return DialogResult.OK;
                }

                Directory.CreateDirectory(AppDataPaths.ScriptsDirectory);
                string currentDirectory = string.IsNullOrEmpty(ScriptFilePath) ? null : Path.GetDirectoryName(ScriptFilePath);
                string title = pendingImportName != null ? "將舊版腳本儲存為 .mmscript" : saveAs ? "另存腳本" : "儲存腳本";
                using var dialog = new SaveFileDialog
                {
                    Filter = ScriptFile.Filter,
                    DefaultExt = ScriptFile.Extension.TrimStart('.'),
                    AddExtension = true,
                    Title = title,
                    // 另存時預設開在目前腳本所在的資料夾。
                    InitialDirectory = Directory.Exists(currentDirectory) ? currentDirectory : AppDataPaths.ScriptsDirectory,
                    FileName = pendingImportName ?? (string.IsNullOrEmpty(ScriptFilePath) ? "未命名" : Path.GetFileNameWithoutExtension(ScriptFilePath))
                };
                dialog.FileOk += (sender, args) =>
                {
                    if (string.Equals(Path.GetExtension(dialog.FileName), ScriptFile.Extension, StringComparison.OrdinalIgnoreCase))
                        return;
                    args.Cancel = true;
                    AppPrompt.Show(owner, "請使用 .mmscript 作為副檔名。", title);
                };
                if (DialogPlacement.ShowFileDialog(dialog, owner) != DialogResult.OK)
                    return DialogResult.Cancel;

                ScriptFile.Write(dialog.FileName, CaptureDocument());
                // 之後的「儲存腳本」與下次啟動都改用新的路徑。
                SetDocumentState(dialog.FileName);
                if (saveAs && notifySaved)
                    AppPrompt.Show(owner, $"已另存腳本「{Path.GetFileName(dialog.FileName)}」。", title,
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                return DialogResult.OK;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                AppPrompt.Show(owner, ex.Message, "無法儲存腳本", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return DialogResult.Cancel;
            }
        }
    }
}
