using System;
using System.Drawing;
using System.Windows.Forms;

namespace MapleMacro
{
    [Flags]
    internal enum DockedEdge { None = 0, Left = 1, Right = 2, Top = 4, Bottom = 8 }

    internal static class WindowLayout
    {
        internal const int SnapGap = 5;
        internal const int SnapThreshold = 15;
        internal const int DetachThreshold = 25;
        internal const int GridStep = 20;

        internal static void FitToWorkingArea(Form window, Rectangle area, Point location)
        {
            var size = new Size(Math.Min(window.Width, area.Width), Math.Min(window.Height, area.Height));
            window.Bounds = ClampPosition(new Rectangle(location, size), area);
        }

        internal static Rectangle ClampPosition(Rectangle bounds, Rectangle area)
        {
            bounds.X = Math.Max(area.Left, Math.Min(bounds.X, area.Right - bounds.Width));
            bounds.Y = Math.Max(area.Top, Math.Min(bounds.Y, area.Bottom - bounds.Height));
            return bounds;
        }

        internal static Point CenterInWorkingArea(Size size, Rectangle area) =>
            new Point(area.Left + (area.Width - size.Width) / 2, area.Top + (area.Height - size.Height) / 2);

        internal static Point AlignContactEdges(Rectangle main, Rectangle child, DockedEdge edges)
        {
            int x = (edges & (DockedEdge.Left | DockedEdge.Right)) switch
            {
                DockedEdge.Left => main.Left - child.Width - SnapGap,
                DockedEdge.Right => main.Right + SnapGap,
                _ => child.Left
            };
            int y = (edges & (DockedEdge.Top | DockedEdge.Bottom)) switch
            {
                DockedEdge.Top => main.Top - child.Height - SnapGap,
                DockedEdge.Bottom => main.Bottom + SnapGap,
                _ => child.Top
            };
            return new Point(x, y);
        }

        internal static DockedEdge SnapToMain(Rectangle main, ref Rectangle child, DockedEdge previous)
        {
            int xGap = IntervalGap(main.Left, main.Right, child.Left, child.Right);
            int yGap = IntervalGap(main.Top, main.Bottom, child.Top, child.Bottom);
            int left = main.Left - child.Right - SnapGap;
            int right = main.Right - child.Left + SnapGap;
            int top = main.Top - child.Bottom - SnapGap;
            int bottom = main.Bottom - child.Top + SnapGap;
            DockedEdge xEdge = SelectEdge(DockedEdge.Left, left, DockedEdge.Right, right, yGap, previous);
            DockedEdge yEdge = SelectEdge(DockedEdge.Top, top, DockedEdge.Bottom, bottom, xGap, previous);
            if ((xEdge | yEdge) == DockedEdge.None && previous != DockedEdge.None)
            {
                // 仍在任一接觸邊的脫離距離內，保留連動。
                xEdge = SelectEdge(DockedEdge.Left, left, DockedEdge.Right, right, yGap, previous, DetachThreshold);
                yEdge = SelectEdge(DockedEdge.Top, top, DockedEdge.Bottom, bottom, xGap, previous, DetachThreshold);
            }

            DockedEdge edge = xEdge | yEdge;
            if (edge == DockedEdge.None)
                return edge;

            if (xEdge != DockedEdge.None && yEdge != DockedEdge.None)
            {
                // 角落同時靠近兩側時選較近的邊，等距時保留現有貼合側。
                int xDistance = Math.Abs(xEdge == DockedEdge.Left ? left : right);
                int yDistance = Math.Abs(yEdge == DockedEdge.Top ? top : bottom);
                edge = yDistance < xDistance || (yDistance == xDistance && previous == yEdge) ? yEdge : xEdge;
            }

            Point location = AlignContactEdges(main, child, edge);
            if (edge is DockedEdge.Top or DockedEdge.Bottom)
                location.X = GridPosition(child.Left, main.Left, main.Right - child.Width);
            else
                location.Y = GridPosition(child.Top, main.Top, main.Bottom - child.Height);
            child.Location = location;
            return edge;
        }

        private static DockedEdge SelectEdge(DockedEdge first, int firstOffset, DockedEdge second, int secondOffset,
            int crossGap, DockedEdge previous, int newThreshold = SnapThreshold)
        {
            int firstLimit = (previous & first) != 0 ? DetachThreshold : newThreshold;
            int secondLimit = (previous & second) != 0 ? DetachThreshold : newThreshold;
            int firstDistance = Math.Abs(firstOffset);
            int secondDistance = Math.Abs(secondOffset);
            bool firstFits = firstDistance <= firstLimit && crossGap <= firstLimit;
            bool secondFits = secondDistance <= secondLimit && crossGap <= secondLimit;
            if (firstFits && (!secondFits || firstDistance <= secondDistance))
                return first;
            return secondFits ? second : DockedEdge.None;
        }

        private static int GridPosition(int position, int origin, int farEdgePosition)
        {
            if (Math.Abs(position - farEdgePosition) <= GridStep / 2)
                return farEdgePosition;

            double steps = (position - origin) / (double)GridStep;
            return origin + (int)Math.Round(steps, MidpointRounding.AwayFromZero) * GridStep;
        }

        private static int IntervalGap(int firstStart, int firstEnd, int secondStart, int secondEnd) =>
            Math.Max(0, Math.Max(firstStart - secondEnd, secondStart - firstEnd));
    }
}
