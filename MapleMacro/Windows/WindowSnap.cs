using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;
using System.ComponentModel;
using System.Windows.Forms;

namespace MapleMacro
{
    internal sealed class WindowSnap : NativeWindow
    {
        private const int SnapDistance = 20;
        internal const int SnapGap = 8;
        private const int EnterSizeMove = 0x0231;
        private const int Moving = 0x0216;
        private const int ExitSizeMove = 0x0232;
        private readonly List<Form> followers = new List<Form>();
        private Point previousLocation;
        private bool dragging;

        private static readonly ConditionalWeakTable<Form, WindowSnap> attached = new ConditionalWeakTable<Form, WindowSnap>();
        private readonly Form form;
        private readonly bool movesAttachedWindows;

        #region 視窗掛接與訊息
        internal static void Attach(Form form, bool movesAttachedWindows = false)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;

            attached.GetValue(form, window =>
            {
                IniSettings.TrackWindow(window);
                WindowCorners.Attach(window);
                return new WindowSnap(window, movesAttachedWindows);
            });
        }

        private WindowSnap(Form form, bool movesAttachedWindows)
        {
            this.form = form;
            this.movesAttachedWindows = movesAttachedWindows;
            form.HandleCreated += OnHandleCreated;
            form.HandleDestroyed += OnHandleDestroyed;
            form.LocationChanged += OnLocationChanged;
            if (form.IsHandleCreated)
                AssignHandle(form.Handle);
        }

        private void OnHandleCreated(object sender, EventArgs e) => AssignHandle(form.Handle);

        private void OnHandleDestroyed(object sender, EventArgs e)
        {
            EndWindowDrag();
            ReleaseHandle();
        }

        protected override void WndProc(ref Message message)
        {
            switch (message.Msg)
            {
                case EnterSizeMove:
                    EndWindowDrag();
                    break;
                case Moving:
                    if (!dragging)
                        BeginWindowDrag();
                    var rectangle = (NativeRectangle)Marshal.PtrToStructure(message.LParam, typeof(NativeRectangle));
                    var proposed = Rectangle.FromLTRB(rectangle.Left, rectangle.Top, rectangle.Right, rectangle.Bottom);
                    var snapped = SnapBounds(proposed, Neighbors().Where(window => !followers.Contains(window)).Select(window => window.Bounds));
                    var area = Screen.FromPoint(Cursor.Position).WorkingArea;
                    snapped = KeepDragInWorkingArea(snapped, area);
                    rectangle = new NativeRectangle { Left = snapped.Left, Top = snapped.Top, Right = snapped.Right, Bottom = snapped.Bottom };
                    Marshal.StructureToPtr(rectangle, message.LParam, false);
                    message.Result = new IntPtr(1);
                    return;
                case ExitSizeMove:
                    EndWindowDrag();
                    break;
            }
            base.WndProc(ref message);
        }

        #endregion

        #region 拖曳群組
        private IEnumerable<Form> Neighbors() =>
            Application.OpenForms.Cast<Form>().Where(window =>
                window != form && attached.TryGetValue(window, out _) && window.Visible &&
                window.WindowState == FormWindowState.Normal && !window.IsDisposed);

        private void EndWindowDrag()
        {
            dragging = false;
            followers.Clear();
        }

        private void BeginWindowDrag()
        {
            dragging = true;
            previousLocation = form.Location;
            followers.Clear();
            if (!movesAttachedWindows)
                return;

            // 從主視窗開始找出所有相連的視窗，包括間接吸附的視窗。
            var remaining = Neighbors().ToList();
            var connected = new List<Form> { form };
            for (int index = 0; index < connected.Count; index++)
            {
                var adjacent = remaining.Where(window => Touches(connected[index].Bounds, window.Bounds)).ToArray();
                foreach (var window in adjacent)
                {
                    remaining.Remove(window);
                    connected.Add(window);
                    followers.Add(window);
                }
            }
        }

        private void OnLocationChanged(object sender, EventArgs e)
        {
            if (!dragging || !movesAttachedWindows)
                return;

            int dx = form.Left - previousLocation.X;
            int dy = form.Top - previousLocation.Y;
            previousLocation = form.Location;
            foreach (var window in followers.ToArray())
            {
                if (!window.IsDisposed && window.Visible && window.WindowState == FormWindowState.Normal)
                {
                    Rectangle next = window.Bounds;
                    next.Offset(dx, dy);
                    window.Location = WindowLayout.ClampPosition(next, Screen.FromRectangle(next).WorkingArea).Location;
                }
            }
        }

        private Rectangle KeepDragInWorkingArea(Rectangle proposed, Rectangle area)
        {
            Rectangle group = proposed;
            foreach (var window in followers)
            {
                if (window.IsDisposed || !window.Visible || window.WindowState != FormWindowState.Normal)
                    continue;

                Rectangle shifted = window.Bounds;
                shifted.Offset(proposed.Left - previousLocation.X, proposed.Top - previousLocation.Y);
                group = Rectangle.Union(group, shifted);
            }

            if (group.Width > area.Width || group.Height > area.Height)
                return WindowLayout.ClampPosition(proposed, area);

            // Move the whole group by the same delta to keep the gap at the screen edge.
            Rectangle fitted = WindowLayout.ClampPosition(group, area);
            proposed.Offset(fitted.Left - group.Left, fitted.Top - group.Top);
            return proposed;
        }

        #endregion

        #region 吸附位置計算
        internal static Rectangle SnapBounds(Rectangle proposed, IEnumerable<Rectangle> neighbors)
        {
            int bestDistance = SnapDistance + 1;
            Point offset = Point.Empty;
            foreach (var neighbor in neighbors)
            {
                if (Overlaps(proposed.Top, proposed.Bottom, neighbor.Top, neighbor.Bottom))
                {
                    Consider(neighbor.Right + SnapGap - proposed.Left, true, neighbor);
                    Consider(neighbor.Left - SnapGap - proposed.Right, true, neighbor);
                }
                if (Overlaps(proposed.Left, proposed.Right, neighbor.Left, neighbor.Right))
                {
                    Consider(neighbor.Bottom + SnapGap - proposed.Top, false, neighbor);
                    Consider(neighbor.Top - SnapGap - proposed.Bottom, false, neighbor);
                }
            }
            proposed.Offset(offset);
            return proposed;

            void Consider(int edgeOffset, bool horizontal, Rectangle neighbor)
            {
                int distance = Math.Abs(edgeOffset);
                if (distance >= bestDistance)
                    return;

                bestDistance = distance;
                if (horizontal)
                    offset = new Point(edgeOffset, AlignmentOffset(neighbor.Top - proposed.Top, neighbor.Bottom - proposed.Bottom));
                else
                    offset = new Point(AlignmentOffset(neighbor.Left - proposed.Left, neighbor.Right - proposed.Right), edgeOffset);
            }
        }

        private static int AlignmentOffset(int first, int second)
        {
            int closest = Math.Abs(first) <= Math.Abs(second) ? first : second;
            return Math.Abs(closest) <= SnapDistance ? closest : 0;
        }

        private static bool Touches(Rectangle first, Rectangle second) =>
            ((IsAttachedGap(first.Left - second.Right) || IsAttachedGap(second.Left - first.Right)) &&
                Overlaps(first.Top, first.Bottom, second.Top, second.Bottom)) ||
            ((IsAttachedGap(first.Top - second.Bottom) || IsAttachedGap(second.Top - first.Bottom)) &&
                Overlaps(first.Left, first.Right, second.Left, second.Right));

        private static bool IsAttachedGap(int gap) => gap == SnapGap || gap == 0;

        private static bool Overlaps(int start, int end, int otherStart, int otherEnd) =>
            start < otherEnd && otherStart < end;

        #endregion

        [StructLayout(LayoutKind.Sequential)]
        private struct NativeRectangle
        {
            public int Left, Top, Right, Bottom;
        }
    }
}
