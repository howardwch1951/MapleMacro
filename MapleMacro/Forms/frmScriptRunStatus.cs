using System.Drawing;
using System.Windows.Forms;

namespace MapleMacro
{
    internal sealed class frmScriptRunStatus : Form
    {
        private readonly Label countdown;
        private readonly Label deadline;
        private readonly Label current;
        private readonly Label next;

        internal frmScriptRunStatus(string startKey, string stopKey)
        {
            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.Manual;
            TopMost = true;
            Opacity = 0.96;
            BackColor = Color.FromArgb(18, 34, 57);
            ForeColor = Color.White;
            Font = new Font("Microsoft JhengHei UI", 10);

            Rectangle area = Screen.PrimaryScreen.WorkingArea;
            Location = new Point(area.Left + 8, area.Top + 8);
            ClientSize = new Size(System.Math.Min(390, area.Width - 16), 136);

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(10, 6, 10, 6),
                ColumnCount = 1,
                RowCount = 5
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            for (int row = 0; row < layout.RowCount; row++)
                layout.RowStyles.Add(new RowStyle(SizeType.Percent, 20));

            AddLine(layout, 0).Text = $"開始熱鍵  {startKey}     停止熱鍵  {stopKey}";
            countdown = AddLine(layout, 1);
            deadline = AddLine(layout, 2);
            current = AddLine(layout, 3);
            next = AddLine(layout, 4);
            UpdateStatus("未設定", "準備執行", "—", "—");
            Controls.Add(layout);
            WindowCorners.Attach(this);
        }

        protected override bool ShowWithoutActivation => true;

        protected override CreateParams CreateParams
        {
            get
            {
                const int NoActivate = 0x08000000;
                const int ToolWindow = 0x00000080;
                const int Transparent = 0x00000020;
                var parameters = base.CreateParams;
                // Opacity makes the window layered, so mouse input passes through.
                parameters.ExStyle |= NoActivate | ToolWindow | Transparent;
                return parameters;
            }
        }

        internal void UpdateStatus(string endTime, string time, string currentCommand, string nextCommand)
        {
            countdown.Text = $"倒數  {time}";
            deadline.Text = $"結束倒數  {endTime}";
            current.Text = $"目前指令  {SingleLine(currentCommand)}";
            next.Text = $"下一指令  {SingleLine(nextCommand)}";
        }

        private static string SingleLine(string value) => value.Replace('\r', ' ').Replace('\n', ' ');

        private static Label AddLine(TableLayoutPanel layout, int row)
        {
            var label = new Label
            {
                Dock = DockStyle.Fill,
                AutoEllipsis = true,
                UseMnemonic = false,
                TextAlign = ContentAlignment.MiddleLeft
            };
            layout.Controls.Add(label, 0, row);
            return label;
        }
    }
}
