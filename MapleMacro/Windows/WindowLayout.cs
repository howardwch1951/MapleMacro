using System;
using System.Drawing;
using System.Windows.Forms;

namespace MapleMacro
{
    internal static class WindowLayout
    {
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

        internal static void ArrangeMainAndEditor(Form main, Form editor)
        {
            if (main.WindowState != FormWindowState.Normal || editor.WindowState != FormWindowState.Normal)
                return;

            Rectangle area = Screen.FromControl(main).WorkingArea;
            FitToWorkingArea(main, area, main.Location);
            Rectangle editorArea = Screen.FromControl(editor).WorkingArea;
            FitToWorkingArea(editor, editorArea, editor.Location);
            // Keep a saved arrangement when both windows already fit without overlapping.
            if (!main.Bounds.IntersectsWith(editor.Bounds))
                return;

            int gap = WindowSnap.SnapGap;
            if (main.Width + gap + editor.Width <= area.Width)
            {
                int y = Math.Max(area.Top, Math.Min(main.Top, area.Bottom - Math.Max(main.Height, editor.Height)));
                if (main.Right + gap + editor.Width <= area.Right)
                    editor.Location = new Point(main.Right + gap, y);
                else if (main.Left - gap - editor.Width >= area.Left)
                    editor.Location = new Point(main.Left - gap - editor.Width, y);
                else
                {
                    main.Left = area.Right - main.Width - gap - editor.Width;
                    editor.Location = new Point(main.Right + gap, y);
                }
                main.Top = y;
                return;
            }

            if (main.Height + gap + editor.Height <= area.Height)
            {
                main.Top = Math.Min(main.Top, area.Bottom - main.Height - gap - editor.Height);
                FitToWorkingArea(editor, area, new Point(main.Left, main.Bottom + gap));
                return;
            }

            // On a small display, keep the editor inside the work area and leave the main title visible when possible.
            FitToWorkingArea(editor, area, new Point(main.Left, main.Top + 36));
        }
    }
}
