using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace MapleMacro
{
    public partial class frmScriptEditor
    {
        private enum CommandKind { Unknown, Mouse, Keyboard, Text, Wait }

        private sealed record EditorDraft(string MouseFunction, string PointX, string PointY,
            string KeyFunction, string Key, string Text,
            string SleepHours, string SleepMinutes, string SleepSeconds, string SleepMilliseconds);

        // 編輯模式期間可切換選取列；editingIndex 是目前左側正在編輯的指令。
        private int editingIndex = -1;
        private bool editingSession;
        private List<ScriptCommand> editingSnapshot;
        private EditorDraft editingDraft;
        private bool noteEditQueued;

        internal bool IsEditingCommand => editingSession;

        private ScriptCommand EditingCommand =>
            editingSession && editingIndex >= 0 && editingIndex < Commands.Count ? Commands[editingIndex] : null;

        private static CommandKind KindOf(ScriptCommand command)
        {
            if (command == null)
                return CommandKind.Unknown;
            if (command.IsMouse)
                return CommandKind.Mouse;
            if (command.Type?.Contains("鍵盤") == true)
                return CommandKind.Keyboard;
            if (command.Type?.Contains("其他") == true && command.Function?.Contains("等待") == true)
                return CommandKind.Wait;
            if (command.Type?.Contains("其他") == true && command.Function?.Contains("文字") == true)
                return CommandKind.Text;
            return CommandKind.Unknown;
        }

        private void btnEditCommand_Click(object sender, EventArgs e)
        {
            if (IsEditingCommand)
                FinishCommandEdit();
            else
                BeginEditCommand();
        }

        private void btnCancelEdit_Click(object sender, EventArgs e) => CancelCommandEdit();

        private void BeginEditCommand()
        {
            int index = SelectedCommandIndex;
            if (IsEditingCommand || IsScriptRun || selectingWindow || index < 0 || index >= Commands.Count)
                return;

            CommitPendingEdit();
            editingDraft = CaptureEditorDraft();
            editingSnapshot = Commands.Select(command => command.Copy()).ToList();
            editingSession = true;
            SetCommandEditingUi(true);
            SwitchEditingRow(index);
        }

        // 完成編輯：保留清單目前的內容（含已修改的指令與備註）。
        private void FinishCommandEdit()
        {
            if (!IsEditingCommand)
                return;
            dgvCommand.EndEdit();
            EndCommandEdit(editingIndex, restoreSnapshot: false);
        }

        // 取消編輯：整份清單還原成進入編輯模式前的狀態。
        internal void CancelCommandEdit()
        {
            if (IsEditingCommand)
            {
                dgvCommand.CancelEdit();
                dgvCommand.EndEdit();
                EndCommandEdit(editingIndex, restoreSnapshot: true);
            }
        }

        private void EndCommandEdit(int index, bool restoreSnapshot)
        {
            var draft = editingDraft;
            var snapshot = editingSnapshot;
            editingSession = false;
            editingIndex = -1;
            editingDraft = null;
            editingSnapshot = null;

            if (restoreSnapshot && snapshot != null)
            {
                Commands.RaiseListChangedEvents = false;
                try
                {
                    Commands.Clear();
                    foreach (var command in snapshot)
                        Commands.Add(command);
                }
                finally
                {
                    Commands.RaiseListChangedEvents = true;
                    Commands.ResetBindings();
                }
            }

            if (draft != null)
                RestoreEditorDraft(draft);
            SetCommandEditingUi(false);
            if (index >= 0 && index < Commands.Count)
                SelectCommand(index);
            else
                RefreshCommandActions();
        }

        // 編輯模式下選取列改變時，左側切換到該指令的類型並帶入內容。
        private bool HandleEditingSelection()
        {
            if (!IsEditingCommand)
                return false;

            int index = SelectedCommandIndex;
            if (index >= 0 && index != editingIndex)
                SwitchEditingRow(index);
            else
                QueueNoteEdit();
            return true;
        }

        private void SwitchEditingRow(int index)
        {
            editingIndex = index;
            var command = Commands[index];
            var kind = KindOf(command);
            try
            {
                LoadCommandIntoEditor(command);
            }
            catch (Exception ex)
            {
                // 無法解析的指令仍可編輯備註，但左側不開放任何類型。
                log.Error(ex);
                kind = CommandKind.Unknown;
            }
            ApplyEditingCards(kind);
            QueueNoteEdit();
        }

        // 「修改」直接更新清單中目前編輯的指令；取消編輯時會整批還原。
        private void SubmitCommand(ScriptCommand command)
        {
            if (!IsEditingCommand)
            {
                AddCommand(command);
                return;
            }

            var current = EditingCommand;
            if (current == null)
                return;
            dgvCommand.EndEdit();
            command.Note = current.Note ?? "";
            if (command.IsMouse)
                command.Info = command.DisplayInfo;
            Commands[editingIndex] = command;
            QueueNoteEdit();
        }

        // 編輯中的滑鼠指令沿用原本的座標模式，不受「將座標鎖定在視窗內」影響。
        private bool? EditingMouseCoordinateMode =>
            EditingCommand is { IsMouse: true } command ? command.IsLockPoint : (bool?)null;

        // 讓目前編輯列的備註欄直接進入輸入狀態。
        private void QueueNoteEdit()
        {
            if (noteEditQueued || !IsHandleCreated)
                return;
            noteEditQueued = true;
            BeginInvoke(new Action(() =>
            {
                noteEditQueued = false;
                if (!IsEditingCommand || editingIndex < 0 || editingIndex >= dgvCommand.Rows.Count)
                    return;

                var cell = dgvCommand.Rows[editingIndex].Cells[colNote.Index];
                if (dgvCommand.CurrentCell != cell)
                    dgvCommand.CurrentCell = cell;
                if (!dgvCommand.Rows[editingIndex].Selected)
                    dgvCommand.Rows[editingIndex].Selected = true;
                if (!dgvCommand.IsCurrentCellInEditMode && dgvCommand.BeginEdit(false) &&
                    dgvCommand.EditingControl is TextBox editor)
                    editor.SelectionStart = editor.TextLength;
            }));
        }

        private void LoadCommandIntoEditor(ScriptCommand command)
        {
            switch (KindOf(command))
            {
                case CommandKind.Mouse:
                    var point = ParseMousePoint(command.Command);
                    SelectComboValue(cmbMouseType, IsRightMouseButton(command.Function) ? "右鍵" : "左鍵");
                    txtPointX.Text = point.X.ToString(CultureInfo.InvariantCulture);
                    txtPointY.Text = point.Y.ToString(CultureInfo.InvariantCulture);
                    break;
                case CommandKind.Keyboard:
                    SelectComboValue(cmbKeyType, command.Function == "放開" ? "彈起" : command.Function);
                    keyType = cmbKeyType.Text;
                    txtKeyCommand.Text = command.Command;
                    break;
                case CommandKind.Text:
                    txtKeyinText.Text = command.Command;
                    break;
                case CommandKind.Wait:
                    LoadWaitTime(command.Command);
                    break;
            }
        }

        private void LoadWaitTime(string value)
        {
            if ((!double.TryParse(value, NumberStyles.Float, CultureInfo.CurrentCulture, out double seconds) &&
                 !double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out seconds)) ||
                !double.IsFinite(seconds) || seconds < 0)
                throw new FormatException($"等待時間無效：{value}");

            long total = (long)Math.Round(seconds * 1000);
            MainForm.ApplyScriptNumber(txtSleepHours, (int)Math.Min(999, total / 3_600_000));
            MainForm.ApplyScriptNumber(txtSleepMinutes, (int)(total / 60_000 % 60));
            MainForm.ApplyScriptNumber(txtSleepSeconds, (int)(total / 1000 % 60));
            MainForm.ApplyScriptNumber(txtSleepMilliseconds, (int)(total % 1000));
        }

        private static void SelectComboValue(ComboBox combo, string value)
        {
            int index = combo.Items.IndexOf(value);
            if (index < 0)
                throw new FormatException($"無法識別的指令功能：{value}");
            combo.SelectedIndex = index;
        }

        private EditorDraft CaptureEditorDraft() => new(
            cmbMouseType.Text, txtPointX.Text, txtPointY.Text, cmbKeyType.Text, txtKeyCommand.Text, txtKeyinText.Text,
            txtSleepHours.Text, txtSleepMinutes.Text, txtSleepSeconds.Text, txtSleepMilliseconds.Text);

        private void RestoreEditorDraft(EditorDraft draft)
        {
            int mouseIndex = cmbMouseType.Items.IndexOf(draft.MouseFunction);
            cmbMouseType.SelectedIndex = mouseIndex >= 0 ? mouseIndex : 0;
            txtPointX.Text = draft.PointX;
            txtPointY.Text = draft.PointY;
            int keyIndex = cmbKeyType.Items.IndexOf(draft.KeyFunction);
            cmbKeyType.SelectedIndex = keyIndex >= 0 ? keyIndex : 0;
            keyType = cmbKeyType.Text;
            txtKeyCommand.Text = draft.Key;
            txtKeyinText.Text = draft.Text;
            txtSleepHours.Text = draft.SleepHours;
            txtSleepMinutes.Text = draft.SleepMinutes;
            txtSleepSeconds.Text = draft.SleepSeconds;
            txtSleepMilliseconds.Text = draft.SleepMilliseconds;
        }

        private void ApplyEditingCards(CommandKind kind)
        {
            if (kind != CommandKind.Mouse)
                StopCoordinateCapture();
            mouseCard.Enabled = kind == CommandKind.Mouse;
            keyboardCard.Enabled = kind == CommandKind.Keyboard;
            textCard.Enabled = kind == CommandKind.Text;
            waitCard.Enabled = kind == CommandKind.Wait;
        }

        private void SetCommandEditingUi(bool editing)
        {
            // 進出編輯模式會改變座標模式與欄位內容，先結束進行中的座標設定。
            StopCoordinateCapture();
            targetWindowCard.Enabled = !editing;
            if (!editing)
                mouseCard.Enabled = keyboardCard.Enabled = textCard.Enabled = waitCard.Enabled = true;
            // 座標模式是腳本層級設定，切換會清空座標，編輯時鎖定。
            relativeCoordinatesRow.Enabled = !editing;

            string addText = editing ? "修改" : "加入";
            foreach (var button in new[] { btnAddMouse, btnAddKey, btnAddText, btnAddSleepTime })
                button.Text = addText;

            btnEditCommand.Text = editing ? "完成編輯" : "編輯";
            btnCancelEdit.Visible = editing;
            // 編輯模式只能單選，也不提供複製；隱藏複製讓按鈕列放得下「完成編輯」「取消編輯」。
            btnCopyCommand.Visible = !editing;
            dgvCommand.MultiSelect = !editing;
            btnClose.Enabled = !editing;
            // 只有編輯模式下可直接輸入備註；其他欄位維持唯讀。
            dgvCommand.ReadOnly = !editing;
            if (editing)
            {
                btnMoveUp.Enabled = btnMoveDown.Enabled = btnRemove.Enabled = false;
                btnEditCommand.Enabled = true;
            }
            mainForm.SetCommandEditing(editing);
        }
    }
}
