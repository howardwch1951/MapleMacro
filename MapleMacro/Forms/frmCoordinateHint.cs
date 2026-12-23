using System;
using System.Drawing;
using System.Windows.Forms;

namespace MapleMacro
{
    /// <summary>
    /// 設定座標時跟著滑鼠顯示的提示，不會取得焦點，滑鼠點擊會穿透。
    /// </summary>
    internal sealed class frmCoordinateHint : Form
    {
        private const int PaddingX = 12;
        private const int PaddingY = 8;
        private static readonly Color PrimaryText = Color.White;
        private static readonly Color SecondaryText = Color.FromArgb(200, 214, 232);
        private static readonly Color WarningText = Color.FromArgb(255, 150, 140);
        private string[] lines = Array.Empty<string>();
        private bool warning;

        internal frmCoordinateHint()
        {
            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.Manual;
            TopMost = true;
            DoubleBuffered = true;
            BackColor = Color.FromArgb(18, 34, 57);
            Font = new Font("Microsoft JhengHei UI", 10);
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

        internal void UpdateHint(string position, bool outsideWindow, string captureKey, string exitKey)
        {
            var next = new[] { position, captureKey, exitKey };
            if (warning == outsideWindow && lines.AsSpan().SequenceEqual(next))
                return;

            lines = next;
            warning = outsideWindow;
            int width = 0;
            int lineHeight = TextRenderer.MeasureText("座標", Font).Height + 2;
            foreach (string line in lines)
                width = Math.Max(width, TextRenderer.MeasureText(line, Font).Width);
            var size = new Size(width + PaddingX * 2, lineHeight * lines.Length + PaddingY * 2);
            // 座標位數改變時只加寬，避免提示框一直抖動。
            ClientSize = new Size(Math.Max(size.Width, ClientSize.Width), size.Height);
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            int lineHeight = TextRenderer.MeasureText("座標", Font).Height + 2;
            for (int i = 0; i < lines.Length; i++)
            {
                Color color = i == 0 ? (warning ? WarningText : PrimaryText) : SecondaryText;
                TextRenderer.DrawText(e.Graphics, lines[i], Font,
                    new Point(PaddingX, PaddingY + i * lineHeight), color, TextFormatFlags.NoPrefix);
            }
        }

        internal void Follow(Point cursor)
        {
            Rectangle area = Screen.FromPoint(cursor).WorkingArea;
            int x = cursor.X + 18 + Width <= area.Right ? cursor.X + 18 : cursor.X - Width - 10;
            int y = cursor.Y + 22 + Height <= area.Bottom ? cursor.Y + 22 : cursor.Y - Height - 10;
            var location = new Point(Math.Max(x, area.Left), Math.Max(y, area.Top));
            if (Location != location)
                Location = location;
        }
    }
}
