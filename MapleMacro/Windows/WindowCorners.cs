using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace MapleMacro
{
    internal static class WindowCorners
    {
        private const int CornerRadius = 10;
        private const int DefaultDpi = 96;

        internal static void Attach(Form window)
        {
            if (window.FormBorderStyle != FormBorderStyle.None)
                return;

            window.HandleCreated += (sender, args) => Update(window);
            window.Resize += (sender, args) => Update(window);
            window.DpiChanged += (sender, args) => Update(window);
            Update(window);
        }

        private static void Update(Form window)
        {
            if (!window.IsHandleCreated || window.IsDisposed || window.Disposing)
                return;

            if (window.WindowState != FormWindowState.Normal)
            {
                SetWindowRgn(window.Handle, IntPtr.Zero, true);
                return;
            }

            int diameter = Math.Min(Math.Min(window.Width, window.Height),
                (int)Math.Round(2.0 * CornerRadius * window.DeviceDpi / DefaultDpi));
            if (diameter < 2)
                return;

            IntPtr region = CreateRoundRectRgn(0, 0, window.Width, window.Height, diameter, diameter);
            // Windows takes ownership of the region only when SetWindowRgn succeeds.
            if (region != IntPtr.Zero && SetWindowRgn(window.Handle, region, true) == 0)
                DeleteObject(region);
        }

        [DllImport("gdi32.dll")]
        private static extern IntPtr CreateRoundRectRgn(int left, int top, int right, int bottom,
            int ellipseWidth, int ellipseHeight);

        [DllImport("user32.dll")]
        private static extern int SetWindowRgn(IntPtr window, IntPtr region, bool redraw);

        [DllImport("gdi32.dll")]
        private static extern bool DeleteObject(IntPtr handle);
    }
}
