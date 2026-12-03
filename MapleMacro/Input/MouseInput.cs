using System;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MapleMacro
{
    internal static class MouseInput
    {
        private const uint LeftDown = 0x0002;
        private const uint LeftUp = 0x0004;
        private const uint RightDown = 0x0008;
        private const uint RightUp = 0x0010;
        private const int HoldMilliseconds = 80;
        private const int MoveAttempts = 3;
        private const int MoveRetryMilliseconds = 20;

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool GetCursorPos(out Point point);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool SetCursorPos(int x, int y);

        [DllImport("user32.dll")]
        private static extern bool GetClipCursor(out CursorRectangle rectangle);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern uint SendInput(uint count, ref MouseInputPacket input, int size);

        internal static Point CurrentPosition() => Cursor.Position;

        internal static async Task ClickAsync(Point point, bool rightButton, CancellationToken cancellation)
        {
            await MoveToAsync(point, cancellation);
            cancellation.ThrowIfCancellationRequested();

            SendButton(rightButton ? RightDown : LeftDown);
            try
            {
                await Task.Delay(HoldMilliseconds, cancellation);
            }
            finally
            {
                SendButton(rightButton ? RightUp : LeftUp);
            }

            await Task.Delay(HoldMilliseconds, cancellation);
        }

        private static async Task MoveToAsync(Point requested, CancellationToken cancellation)
        {
            Point actual = default;
            bool positionRead = false;
            int readError = 0;
            for (int attempt = 0; attempt < MoveAttempts; attempt++)
            {
                cancellation.ThrowIfCancellationRequested();
                if (!SetCursorPos(requested.X, requested.Y))
                {
                    int error = Marshal.GetLastWin32Error();
                    throw new Win32Exception(error, $"Windows 無法移動滑鼠游標（Win32 錯誤 {error}）。");
                }

                positionRead = GetCursorPos(out actual);
                if (positionRead && IsAtTarget(requested, actual))
                    return;
                if (!positionRead)
                    readError = Marshal.GetLastWin32Error();

                if (attempt + 1 < MoveAttempts)
                    await Task.Delay(MoveRetryMilliseconds, cancellation);
            }

            if (!positionRead)
                throw new Win32Exception(readError, $"Windows 無法讀取滑鼠游標位置（Win32 錯誤 {readError}）。");

            bool onScreen = Screen.AllScreens.Any(screen => screen.Bounds.Contains(requested));
            Rectangle? clip = GetClipCursor(out var cursorBounds) ? cursorBounds.Bounds : (Rectangle?)null;
            throw new InvalidOperationException(DescribePositionMismatch(requested, actual, onScreen, clip));
        }

        private static bool IsAtTarget(Point requested, Point actual) =>
            Math.Abs((long)requested.X - actual.X) <= 1 && Math.Abs((long)requested.Y - actual.Y) <= 1;

        private static string DescribePositionMismatch(Point requested, Point actual, bool onScreen, Rectangle? clip)
        {
            string detail = $"目標 ({requested.X}, {requested.Y})，實際 ({actual.X}, {actual.Y})。";
            if (!onScreen)
                return "目標座標不在目前的螢幕範圍內。" + detail;

            if (clip.HasValue && !clip.Value.Contains(requested) && clip.Value.Contains(actual))
                return "Windows 目前限制了滑鼠游標的移動範圍，目標落在限制區域外。" + detail;

            return "Windows 未將滑鼠游標移到指定位置。" + detail;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct CursorRectangle
        {
            public int Left;
            public int Top;
            public int Right;
            public int Bottom;

            public Rectangle Bounds => Rectangle.FromLTRB(Left, Top, Right, Bottom);
        }

        private static void SendButton(uint flags)
        {
            var input = new MouseInputPacket { Mouse = new NativeMouseInput { Flags = flags } };
            if (SendInput(1, ref input, Marshal.SizeOf(typeof(MouseInputPacket))) == 1)
                return;

            int error = Marshal.GetLastWin32Error();
            string message = "Windows 沒有接受滑鼠點擊。";
            if (error == 0)
                throw new InvalidOperationException(message);
            throw new Win32Exception(error, $"{message}（Win32 錯誤 {error}）");
        }

        // MOUSEINPUT is the largest member of the native INPUT union.
        [StructLayout(LayoutKind.Sequential)]
        private struct MouseInputPacket
        {
            public uint Type;
            public NativeMouseInput Mouse;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct NativeMouseInput
        {
            public int X;
            public int Y;
            public uint Data;
            public uint Flags;
            public uint Time;
            public UIntPtr ExtraInfo;
        }
    }
}
