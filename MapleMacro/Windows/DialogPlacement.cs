using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

namespace MapleMacro
{
    internal static class DialogPlacement
    {
        internal static Rectangle GetWorkingArea()
        {
            foreach (Form window in Application.OpenForms)
            {
                if (window is MainForm { HasBeenShown: true, IsHandleCreated: true } main)
                {
                    return main.WindowState == FormWindowState.Minimized
                        ? Screen.FromRectangle(main.RestoreBounds).WorkingArea
                        : Screen.FromControl(main).WorkingArea;
                }
            }

            return Screen.PrimaryScreen.WorkingArea;
        }

        internal static DialogResult ShowFileDialog(FileDialog dialog, IWin32Window owner)
        {
            Rectangle area = GetWorkingArea();
            IntPtr ownerHandle = owner.Handle;
            var positioned = new HashSet<IntPtr>();
            var pending = new HashSet<IntPtr>();
            var className = new StringBuilder(32);
            const int WndDestroyed = 4;
            const int WndActivating = 5;
            const uint OwnerWindow = 4;
            const uint KeepSizeOrderAndActivation = 0x0015;

            void CenterDialog(IntPtr window)
            {
                if (!GetWindowRect(window, out var bounds))
                    return;
                var size = new Size(bounds.Right - bounds.Left, bounds.Bottom - bounds.Top);
                Point position = WindowLayout.CenterInWorkingArea(size, area);
                if (position.X != bounds.Left || position.Y != bounds.Top)
                    SetWindowPos(window, IntPtr.Zero, position.X, position.Y, 0, 0, KeepSizeOrderAndActivation);
            }

            // Windows 可能在啟用後才還原檔案選擇器的上次大小。
            using var finishPlacement = new Timer { Interval = 75 };
            finishPlacement.Tick += (sender, args) =>
            {
                finishPlacement.Stop();
                var windows = new List<IntPtr>(pending);
                pending.Clear();
                foreach (IntPtr window in windows)
                    CenterDialog(window);
            };

            // 檔案選擇器及其覆寫確認窗由 Windows 建立，僅在此對話框顯示期間監聽。
            HookProc callback = (code, window, data) =>
            {
                if (code == WndDestroyed)
                {
                    positioned.Remove(window);
                    pending.Remove(window);
                }
                if (code == WndActivating && !positioned.Contains(window))
                {
                    IntPtr parent = GetWindow(window, OwnerWindow);
                    if ((parent == ownerHandle || positioned.Contains(parent)) &&
                        GetClassName(window, className, className.Capacity) != 0 &&
                        className.ToString() == "#32770")
                    {
                        positioned.Add(window);
                        CenterDialog(window);
                        pending.Add(window);
                        finishPlacement.Start();
                    }
                }

                return CallNextHookEx(IntPtr.Zero, code, window, data);
            };

            const int WhCbt = 5;
            IntPtr hook = SetWindowsHookEx(WhCbt, callback, IntPtr.Zero, GetCurrentThreadId());
            if (hook == IntPtr.Zero)
                Trace.TraceWarning($"無法設定檔案對話框的置中掛鉤，Win32 錯誤 {Marshal.GetLastWin32Error()}。");

            try { return dialog.ShowDialog(owner); }
            finally
            {
                if (hook != IntPtr.Zero)
                    UnhookWindowsHookEx(hook);
                GC.KeepAlive(callback);
            }
        }

        private delegate IntPtr HookProc(int code, IntPtr wParam, IntPtr lParam);

        [DllImport("kernel32.dll")]
        private static extern uint GetCurrentThreadId();

        [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern IntPtr SetWindowsHookEx(int hookType, HookProc callback, IntPtr module, uint thread);

        [DllImport("user32.dll")]
        private static extern bool UnhookWindowsHookEx(IntPtr hook);

        [DllImport("user32.dll")]
        private static extern IntPtr CallNextHookEx(IntPtr hook, int code, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll")]
        private static extern IntPtr GetWindow(IntPtr window, uint command);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern int GetClassName(IntPtr window, StringBuilder name, int maxCount);

        [DllImport("user32.dll")]
        private static extern bool GetWindowRect(IntPtr window, out NativeRectangle bounds);

        [DllImport("user32.dll")]
        private static extern bool SetWindowPos(IntPtr window, IntPtr after, int x, int y, int width, int height, uint flags);

        [StructLayout(LayoutKind.Sequential)]
        private struct NativeRectangle
        {
            public int Left, Top, Right, Bottom;
        }
    }
}
