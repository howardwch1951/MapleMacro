using System;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace MapleMacro
{
    /// <summary>
    /// 指令清單：支援拖曳已選取的連續資料列，移動到其他位置。
    /// </summary>
    public sealed class CommandGridView : DataGridView
    {
        private const string DragFormat = "MapleMacro.CommandRows";
        private const int MaxPreviewRows = 5;
        private const int AutoScrollMilliseconds = 70;
        private static readonly Color AccentColor = Color.FromArgb(27, 89, 198);

        private Point dragOrigin;
        private bool dragArmed;
        private int pendingClickRow = -1;
        private bool dragging;
        private int dropIndex = -1;
        private long lastAutoScroll;
        private (int Start, int Count) dragRange;
        private RowDragPreview preview;

        public CommandGridView()
        {
            AllowDrop = true;
            DoubleBuffered = true;
        }

        /// <summary>目前是否允許拖曳資料列。</summary>
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Func<bool> CanDragRows { get; set; }

        /// <summary>拖曳完成：起始列、列數、插入位置（以原本清單計算）。</summary>
        public event Action<int, int, int> RowsDropped;

        internal (int Start, int Count) SelectedRange()
        {
            int first = int.MaxValue, last = -1;
            foreach (DataGridViewRow row in SelectedRows)
            {
                first = Math.Min(first, row.Index);
                last = Math.Max(last, row.Index);
            }
            return last < 0 ? (-1, 0) : (first, last - first + 1);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            dragArmed = false;
            pendingClickRow = -1;
            var hit = HitTest(e.X, e.Y);
            // 只有按住「已選取」的列才開始拖曳；按在未選取的列仍維持原本的選取行為。
            if (e.Button == MouseButtons.Left && ModifierKeys == Keys.None &&
                hit.Type == DataGridViewHitTestType.Cell && hit.RowIndex >= 0 &&
                Rows[hit.RowIndex].Selected && CanDragRows?.Invoke() == true)
            {
                dragArmed = true;
                dragOrigin = e.Location;
                pendingClickRow = hit.RowIndex;
                Focus();
                return;
            }
            base.OnMouseDown(e);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            if (dragArmed)
            {
                Size threshold = SystemInformation.DragSize;
                if ((e.Button & MouseButtons.Left) != 0 &&
                    (Math.Abs(e.X - dragOrigin.X) > threshold.Width / 2 || Math.Abs(e.Y - dragOrigin.Y) > threshold.Height / 2))
                {
                    dragArmed = false;
                    pendingClickRow = -1;
                    BeginRowDrag();
                }
                return;
            }
            base.OnMouseMove(e);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            dragArmed = false;
            if (pendingClickRow < 0)
            {
                base.OnMouseUp(e);
                return;
            }

            // 沒有拖曳，視為一般點擊：只選取按下的那一列。
            int row = pendingClickRow;
            pendingClickRow = -1;
            if (row < RowCount && Columns.GetFirstColumn(DataGridViewElementStates.Visible) is { } column)
            {
                CurrentCell = Rows[row].Cells[column.Index];
                ClearSelection();
                Rows[row].Selected = true;
            }
        }

        private void BeginRowDrag()
        {
            var range = SelectedRange();
            if (range.Count == 0)
                return;

            dragRange = range;
            dragging = true;
            preview = new RowDragPreview(RenderPreview(range));
            preview.Follow(Cursor.Position);
            preview.Show();
            try
            {
                DoDragDrop(new DataObject(DragFormat, range.Start), DragDropEffects.Move);
            }
            finally
            {
                dragging = false;
                SetDropIndex(-1);
                preview.Dispose();
                preview = null;
            }
        }

        protected override void OnGiveFeedback(GiveFeedbackEventArgs e)
        {
            base.OnGiveFeedback(e);
            // 拖到清單外時，系統會顯示禁止符號。
            e.UseDefaultCursors = true;
            preview?.Follow(Cursor.Position);
        }

        protected override void OnDragEnter(DragEventArgs e)
        {
            base.OnDragEnter(e);
            UpdateDrag(e);
        }

        protected override void OnDragOver(DragEventArgs e)
        {
            base.OnDragOver(e);
            UpdateDrag(e);
        }

        protected override void OnDragLeave(EventArgs e)
        {
            base.OnDragLeave(e);
            SetDropIndex(-1);
        }

        protected override void OnDragDrop(DragEventArgs e)
        {
            base.OnDragDrop(e);
            int index = dropIndex;
            SetDropIndex(-1);
            if (dragging && index >= 0 && e.Data?.GetDataPresent(DragFormat) == true)
                RowsDropped?.Invoke(dragRange.Start, dragRange.Count, index);
        }

        private void UpdateDrag(DragEventArgs e)
        {
            if (!dragging || e.Data?.GetDataPresent(DragFormat) != true)
            {
                e.Effect = DragDropEffects.None;
                return;
            }

            Point point = PointToClient(new Point(e.X, e.Y));
            AutoScrollWhileDragging(point);
            SetDropIndex(DropIndexAt(point));
            e.Effect = DragDropEffects.Move;
        }

        private int DropIndexAt(Point point)
        {
            if (RowCount == 0)
                return 0;

            var hit = HitTest(point.X, point.Y);
            if (hit.RowIndex >= 0)
            {
                Rectangle row = GetRowDisplayRectangle(hit.RowIndex, false);
                return point.Y < row.Top + row.Height / 2 ? hit.RowIndex : hit.RowIndex + 1;
            }

            int first = Math.Max(FirstDisplayedScrollingRowIndex, 0);
            if (point.Y < ColumnHeadersHeight)
                return first;
            return Math.Min(RowCount, first + DisplayedRowCount(true));
        }

        private void AutoScrollWhileDragging(Point point)
        {
            long now = Environment.TickCount64;
            if (now - lastAutoScroll < AutoScrollMilliseconds || RowCount == 0)
                return;

            int first = FirstDisplayedScrollingRowIndex;
            int edge = RowTemplate.Height;
            if (point.Y < ColumnHeadersHeight + edge && first > 0)
                FirstDisplayedScrollingRowIndex = first - 1;
            else if (point.Y > ClientSize.Height - edge && first >= 0 && first + DisplayedRowCount(false) < RowCount)
                FirstDisplayedScrollingRowIndex = first + 1;
            else
                return;
            lastAutoScroll = now;
            Invalidate();
        }

        private void SetDropIndex(int index)
        {
            if (dropIndex == index)
                return;
            dropIndex = index;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (dropIndex < 0 || RowCount == 0)
                return;

            Rectangle row = GetRowDisplayRectangle(Math.Min(dropIndex, RowCount - 1), false);
            if (row.Height == 0)
                return;
            int y = dropIndex < RowCount ? row.Top : row.Bottom - 1;
            using var brush = new SolidBrush(AccentColor);
            e.Graphics.FillRectangle(brush, 0, y - 1, ClientSize.Width, 3);
            e.Graphics.FillRectangle(brush, 0, y - 4, 3, 9);
            e.Graphics.FillRectangle(brush, ClientSize.Width - 3, y - 4, 3, 9);
        }

        private Bitmap RenderPreview((int Start, int Count) range)
        {
            var columns = Columns.Cast<DataGridViewColumn>().Where(column => column.Visible)
                .OrderBy(column => column.DisplayIndex).ToList();
            int width = Math.Max(120, Math.Min(ClientSize.Width, columns.Sum(column => column.Width)));
            int rowHeight = RowTemplate.Height;
            int shown = Math.Min(range.Count, MaxPreviewRows);
            bool more = range.Count > shown;
            int height = rowHeight * (shown + (more ? 1 : 0));
            Font font = RowsDefaultCellStyle.Font ?? Font;

            var image = new Bitmap(width, height);
            using var graphics = Graphics.FromImage(image);
            using var rowBrush = new SolidBrush(AccentColor);
            using var divider = new Pen(Color.FromArgb(70, 124, 214));
            for (int i = 0; i < shown; i++)
            {
                int y = i * rowHeight;
                graphics.FillRectangle(rowBrush, 0, y, width, rowHeight);
                if (i > 0)
                    graphics.DrawLine(divider, 0, y, width, y);
                int x = 0;
                foreach (var column in columns)
                {
                    string text = Rows[range.Start + i].Cells[column.Index].FormattedValue?.ToString() ?? "";
                    TextRenderer.DrawText(graphics, text, font, new Rectangle(x + 4, y, column.Width - 8, rowHeight),
                        Color.White, TextFormatFlags.VerticalCenter | TextFormatFlags.Left |
                        TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);
                    x += column.Width;
                }
            }
            if (more)
            {
                int y = shown * rowHeight;
                using var footer = new SolidBrush(Color.FromArgb(18, 34, 57));
                graphics.FillRectangle(footer, 0, y, width, rowHeight);
                TextRenderer.DrawText(graphics, $"共 {range.Count} 列", font, new Rectangle(8, y, width - 16, rowHeight),
                    Color.White, TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.NoPrefix);
            }
            using var border = new Pen(Color.FromArgb(18, 34, 57));
            graphics.DrawRectangle(border, 0, 0, width - 1, height - 1);
            return image;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                preview?.Dispose();
            base.Dispose(disposing);
        }

        /// <summary>拖曳時跟著滑鼠的半透明預覽，不會攔截滑鼠，也不會成為放置目標。</summary>
        private sealed class RowDragPreview : Form
        {
            private readonly Bitmap image;

            internal RowDragPreview(Bitmap image)
            {
                this.image = image;
                FormBorderStyle = FormBorderStyle.None;
                ShowInTaskbar = false;
                StartPosition = FormStartPosition.Manual;
                TopMost = true;
                Opacity = 0.85;
                BackgroundImage = image;
                ClientSize = image.Size;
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
                var location = new Point(cursor.X + 16, cursor.Y + 14);
                if (Location != location)
                    Location = location;
            }

            protected override void Dispose(bool disposing)
            {
                if (disposing)
                    image.Dispose();
                base.Dispose(disposing);
            }
        }
    }
}
