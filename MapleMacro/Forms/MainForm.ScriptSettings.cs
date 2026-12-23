using System;
using System.Globalization;
using System.IO;
using System.Windows.Forms;

namespace MapleMacro
{
    public partial class MainForm
    {
        internal void ReadScriptControls(ScriptSettings settings)
        {
            settings.Execution.Mode = rbtnSingle.Checked ? "Single" : rbtnLoopInTime.Checked ? "Timed" : "Loop";
            settings.Execution.Interval = ReadScriptTime(txtHours, txtMinutes, txtSeconds);
            settings.Execution.Duration = ReadScriptTime(txtEndHours, txtEndMinutes, txtEndSeconds);
            settings.HotKeys.Start = txtStart.Text;
            settings.HotKeys.Stop = txtStop.Text;
        }

        internal void ApplyScriptControls(ScriptSettings settings)
        {
            switch (settings.Execution.Mode)
            {
                case "Single": rbtnSingle.Checked = true; break;
                case "Timed": rbtnLoopInTime.Checked = true; break;
                default: rbtnLoop.Checked = true; break;
            }

            ApplyScriptTime(settings.Execution.Interval, txtHours, txtMinutes, txtSeconds);
            ApplyScriptTime(settings.Execution.Duration, txtEndHours, txtEndMinutes, txtEndSeconds);
            txtStart.Text = settings.HotKeys.Start;
            txtStop.Text = settings.HotKeys.Stop;
            NormalizeHotKeys();
        }

        internal void WatchScriptControls()
        {
            foreach (var field in new[] { txtHours, txtMinutes, txtSeconds, txtEndHours, txtEndMinutes, txtEndSeconds, txtStart, txtStop })
                field.TextChanged += (sender, args) => scriptEditor.UpdateScriptSettings();
        }

        internal void ShowScriptFileStatus(string path, bool dirty, string importName = null)
        {
            labScriptName.Text = string.IsNullOrEmpty(path)
                ? $"目前腳本：{importName ?? "未命名"}（尚未儲存）{(dirty ? " · 有修改" : "")}"
                : $"目前腳本：{Path.GetFileName(path)}{(dirty ? " · 尚未儲存修改" : "")}";
            txtScriptPath.Text = path;
        }

        private void menuNewScript_Click(object sender, EventArgs e) => RunScriptFileAction(editor => editor.NewScript());

        private void menuOpenScript_Click(object sender, EventArgs e) => RunScriptFileAction(editor => editor.OpenScript());

        private void menuSaveScript_Click(object sender, EventArgs e) => RunScriptFileAction(editor => editor.SaveScripts(notifySaved: true));

        private void menuSaveScriptAs_Click(object sender, EventArgs e) =>
            RunScriptFileAction(editor => editor.SaveScripts(notifySaved: true, saveAs: true));

        private void menuImportLegacyScript_Click(object sender, EventArgs e) =>
            RunScriptFileAction(editor => editor.ImportLegacyScript());

        private void RunScriptFileAction(Action<frmScriptEditor> action)
        {
            if (scriptEditor != null && !scriptEditor.IsDisposed && !IsExecutionLocked && !scriptEditor.IsSelectingWindow &&
                !scriptEditor.IsEditingCommand)
                action(scriptEditor);
        }

        internal static ScriptTime ReadScriptTime(TextBox hours, TextBox minutes, TextBox seconds) =>
            new(ReadScriptNumber(hours), ReadScriptNumber(minutes), ReadScriptNumber(seconds));

        internal static void ApplyScriptTime(ScriptTime time, TextBox hours, TextBox minutes, TextBox seconds)
        {
            ApplyScriptNumber(hours, time.Hours);
            ApplyScriptNumber(minutes, time.Minutes);
            ApplyScriptNumber(seconds, time.Seconds);
        }

        internal static int ReadScriptNumber(TextBox field) =>
            int.TryParse(field.Text, NumberStyles.Integer, CultureInfo.InvariantCulture, out int value) ? value : 0;

        internal static void ApplyScriptNumber(TextBox field, int value) =>
            field.Text = Math.Clamp(value, 0, 999).ToString(CultureInfo.InvariantCulture);
    }
}
