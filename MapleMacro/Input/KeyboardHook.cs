using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MapleMacro
{
    internal class KeyboardHook
    {
        private const int WH_KEYBOARD_LL = 13;
        private const int WM_KEYDOWN = 0x0100;
        private const int WM_KEYUP = 0x0101;
        private const int WM_ALTDOWN = 0x0104;
        private const int WM_ALTUP = 0x0105;
        private const int LLKHF_INJECTED = 0x10;
        private const uint WM_QUIT = 0x0012;

        #region Win32 鍵盤掛鉤
        private delegate IntPtr LowLevelKeyboardProc(int nCode, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern IntPtr SetWindowsHookEx(int idHook, LowLevelKeyboardProc lpfn, IntPtr hMod, uint dwThreadId);

        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern bool UnhookWindowsHookEx(IntPtr hhk);

        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode, IntPtr wParam, IntPtr lParam);

        [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern IntPtr GetModuleHandle(string lpModuleName);

        [DllImport("kernel32.dll")]
        private static extern uint GetCurrentThreadId();

        [DllImport("user32.dll")]
        private static extern bool PeekMessage(out Message message, IntPtr window, uint min, uint max, uint remove);

        [DllImport("user32.dll")]
        private static extern int GetMessage(out Message message, IntPtr window, uint min, uint max);

        [DllImport("user32.dll")]
        private static extern bool PostThreadMessage(uint threadId, uint message, IntPtr wParam, IntPtr lParam);

        [StructLayout(LayoutKind.Sequential)]
        private struct Message
        {
            public IntPtr Window;
            public uint Id;
            public UIntPtr WParam;
            public IntPtr LParam;
            public uint Time;
            public int X;
            public int Y;
            public uint Private;
        }

        private IntPtr _hookId = IntPtr.Zero;
        private Thread hookThread;
        private uint hookThreadId;
        private int ownInputDepth;
        internal int InstallError { get; private set; }

        internal Func<string, bool> CaptureKeyDown { get; set; }
        private readonly HashSet<Keys> capturedKeys = new HashSet<Keys>();

        #endregion

        #region 掛鉤啟停與模擬輸入
        public bool Start()
        {
            if (hookThread?.IsAlive == true)
                return true;

            var installed = new TaskCompletionSource<bool>();
            hookThread = new Thread(() => RunMessageLoop(installed))
            {
                IsBackground = true,
                Name = "MapleMacro keyboard hook"
            };
            hookThread.Start();
            return installed.Task.GetAwaiter().GetResult();
        }

        public void Stop()
        {
            if (hookThread?.IsAlive != true)
                return;

            if (PostThreadMessage(hookThreadId, WM_QUIT, IntPtr.Zero, IntPtr.Zero))
                hookThread.Join();
        }

        private void RunMessageLoop(TaskCompletionSource<bool> installed)
        {
            hookThreadId = GetCurrentThreadId();
            // 先建立訊息佇列，讓 Stop 可以通知掛鉤執行緒結束。
            PeekMessage(out _, IntPtr.Zero, 0, 0, 0);
            LowLevelKeyboardProc callback = HookCallback;
            _hookId = SetWindowsHookEx(WH_KEYBOARD_LL, callback, GetModuleHandle(null), 0);
            InstallError = _hookId == IntPtr.Zero ? Marshal.GetLastWin32Error() : 0;
            installed.SetResult(_hookId != IntPtr.Zero);
            if (_hookId == IntPtr.Zero)
                return;

            try
            {
                // Windows 透過訊息佇列將低階鍵盤事件交給安裝掛鉤的執行緒。
                while (GetMessage(out _, IntPtr.Zero, 0, 0) > 0) { }
            }
            finally
            {
                UnhookWindowsHookEx(_hookId);
                _hookId = IntPtr.Zero;
                capturedKeys.Clear();
                GC.KeepAlive(callback);
            }
        }

        internal void DispatchOwnInput(Action send)
        {
            Interlocked.Increment(ref ownInputDepth);
            try { send(); }
            finally { Interlocked.Decrement(ref ownInputDepth); }
        }

        #endregion

        #region 按鍵分派與擷取
        private IntPtr HookCallback(int nCode, IntPtr wParam, IntPtr lParam)
        {
            if (nCode >= 0)
            {
                try
                {
                    int flags = Marshal.ReadInt32(lParam, 8);
                    if (ShouldDispatch(flags) && HandleKeyMessage((Keys)Marshal.ReadInt32(lParam), wParam.ToInt32()))
                        return new IntPtr(1);
                }
                catch (Exception ex)
                {
                    Trace.TraceError(ex.ToString());
                }
            }

            return CallNextHookEx(_hookId, nCode, wParam, lParam);
        }

        private bool ShouldDispatch(int flags) =>
            Volatile.Read(ref ownInputDepth) == 0 || (flags & LLKHF_INJECTED) == 0;

        private bool HandleKeyMessage(Keys key, int message)
        {
            if (message == WM_KEYDOWN || message == WM_ALTDOWN)
            {
                if (capturedKeys.Contains(key))
                    return true;
                if (CaptureKeyDown?.Invoke(FormatKeyValue(key)) == true)
                {
                    capturedKeys.Add(key);
                    return true;
                }
            }
            else if (message == WM_KEYUP || message == WM_ALTUP)
            {
                if (capturedKeys.Remove(key))
                    return true;
            }
            return false;
        }

        #endregion

        #region 按鍵名稱正規化
        internal static string FormatKeyValue(Keys key)
        {
            switch (key)
            {
                case Keys.Escape:
                    return "Esc";
                case Keys.Tab:
                    return "Tab";
                case Keys.Capital:
                    return "CapsLock";
                case Keys.ShiftKey:
                    return "Shift";
                case Keys.LShiftKey:
                    return "LShift";
                case Keys.RShiftKey:
                    return "RShift";
                case Keys.ControlKey:
                case Keys.LControlKey:
                case Keys.RControlKey:
                    return "Ctrl";
                case Keys.LWin:
                case Keys.RWin:
                    return "Win";
                case Keys.Menu:
                case Keys.LMenu:
                case Keys.RMenu:
                    return "Alt";
                case Keys.Apps:
                    return "Menu";
                case Keys.Return:
                    return "Enter";
                case Keys.PageDown:
                    return "PgDn";
                case Keys.PageUp:
                    return "PgUp";
                case Keys.Back:
                    return "BackSpace";
                case Keys.PrintScreen:
                    return "PrtSc";
                case Keys.Decimal:
                    return ".";
                case Keys.Add:
                    return "+";
                case Keys.Oem1:
                    return ";";
                case Keys.Oem5:
                    return "\\";
                case Keys.Oem6:
                    return "]";
                case Keys.Oem7:
                    return "'";
                case Keys.OemQuestion:
                    return "/";
                case Keys.OemOpenBrackets:
                    return "[";
                case Keys.Oemplus:
                    return "=";
                case Keys.OemMinus:
                    return "-";
                case Keys.OemPeriod:
                    return ".";
                case Keys.Oemcomma:
                    return ",";
                case Keys.Oemtilde:
                    return "`";
                case Keys.Subtract:
                    return "-";
                case Keys.Multiply:
                    return "*";
                case Keys.Divide:
                    return "/";
                case Keys.D0:
                case Keys.D1:
                case Keys.D2:
                case Keys.D3:
                case Keys.D4:
                case Keys.D5:
                case Keys.D6:
                case Keys.D7:
                case Keys.D8:
                case Keys.D9:
                    return key.ToString().Replace("D", "");
                default:
                    return key.ToString();
            }
        }
        #endregion
    }
}
