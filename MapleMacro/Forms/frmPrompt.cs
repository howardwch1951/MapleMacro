using System;
using System.Drawing;
using System.Windows.Forms;

namespace MapleMacro
{
    internal static class AppPrompt
    {
        internal static DialogResult Show(IWin32Window owner, string message, string title,
            MessageBoxButtons buttons = MessageBoxButtons.OK, MessageBoxIcon icon = MessageBoxIcon.None)
        {
            using var dialog = new frmPrompt(title, message, buttons, icon, DialogPlacement.GetWorkingArea());
            return dialog.ShowDialog(owner);
        }
    }

    internal sealed class frmPrompt : Form
    {
        private readonly Rectangle workingArea;

        internal frmPrompt(string title, string message, MessageBoxButtons buttons, MessageBoxIcon icon, Rectangle workingArea)
        {
            this.workingArea = workingArea;
            Name = "frmPrompt";
            Text = title;
            Font = new Font("Microsoft JhengHei UI", 10);
            ForeColor = Color.FromArgb(27, 43, 63);
            BackColor = Color.FromArgb(239, 244, 250);
            ClientSize = new Size(470, 235);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = MinimizeBox = ShowInTaskbar = false;
            StartPosition = FormStartPosition.Manual;
            Location = WindowLayout.CenterInWorkingArea(Size, workingArea);

            var card = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, Padding = new Padding(18) };
            card.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            card.RowStyles.Add(new RowStyle(SizeType.Absolute, 35));
            card.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            card.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
            card.Controls.Add(new Label { Text = title, Dock = DockStyle.Fill, Font = new Font(Font, FontStyle.Bold) }, 0, 0);
            var content = new TextBox
            {
                Text = message, Dock = DockStyle.Fill, Multiline = true, ReadOnly = true, TabStop = false,
                ScrollBars = ScrollBars.Vertical, BackColor = Color.White, ForeColor = ForeColor, BorderStyle = BorderStyle.None
            };
            if (icon == MessageBoxIcon.Error)
                content.AccessibleDescription = "錯誤";
            card.Controls.Add(content, 0, 1);

            var actions = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, WrapContents = false, Padding = new Padding(0, 8, 0, 0) };
            if (buttons == MessageBoxButtons.YesNoCancel)
                CancelButton = AddButton("取消", DialogResult.Cancel, false);
            if (buttons == MessageBoxButtons.YesNo || buttons == MessageBoxButtons.YesNoCancel)
            {
                var no = AddButton("否", DialogResult.No, false);
                if (CancelButton == null)
                    CancelButton = no;
                AcceptButton = no;
                AddButton("是", DialogResult.Yes, true);
            }
            else
                AcceptButton = CancelButton = AddButton("確定", DialogResult.OK, true);
            card.Controls.Add(actions, 0, 2);
            Controls.Add(card);

            Button AddButton(string text, DialogResult result, bool primary)
            {
                var button = new Button
                {
                    Text = text, DialogResult = result, Size = new Size(76, 32), FlatStyle = FlatStyle.Flat,
                    BackColor = primary ? Color.FromArgb(27, 89, 198) : Color.White,
                    ForeColor = primary ? Color.White : ForeColor, UseVisualStyleBackColor = false
                };
                button.FlatAppearance.BorderColor = Color.FromArgb(220, 230, 242);
                ButtonStyles.Attach(button);
                actions.Controls.Add(button);
                return button;
            }
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            Location = WindowLayout.CenterInWorkingArea(Size, workingArea);
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            Activate();
        }
    }
}

