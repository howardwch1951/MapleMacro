using System.Drawing;
using System.Windows.Forms;

namespace MapleMacro
{
    internal sealed class frmWindowSelectionHint : Form
    {
        internal const string Instruction = "請選擇要鎖定的視窗(按下ESC停止鎖定)";

        internal frmWindowSelectionHint()
        {
            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.Manual;
            TopMost = true;
            BackColor = Color.FromArgb(18, 34, 57);
            Font = new Font("Microsoft JhengHei UI", 10);
            ClientSize = new Size(TextRenderer.MeasureText(Instruction, Font).Width + 24, 36);
            Controls.Add(new Label
            {
                Text = Instruction, Dock = DockStyle.Fill, ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleCenter
            });
            WindowCorners.Attach(this);
        }

        protected override bool ShowWithoutActivation => true;

        protected override CreateParams CreateParams
        {
            get
            {
                var parameters = base.CreateParams;
                parameters.ExStyle |= 0x08000000 | 0x00000080 | 0x00000020;
                return parameters;
            }
        }

        internal void Follow(Point cursor)
        {
            Rectangle area = Screen.FromPoint(cursor).WorkingArea;
            int x = cursor.X + 18 + Width <= area.Right ? cursor.X + 18 : cursor.X - Width - 10;
            int y = cursor.Y + 22 + Height <= area.Bottom ? cursor.Y + 22 : cursor.Y - Height - 10;
            Location = new Point(System.Math.Max(x, area.Left), System.Math.Max(y, area.Top));
        }
    }
}

