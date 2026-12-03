using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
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

        private LowLevelKeyboardProc _proc;
        private IntPtr _hookId = IntPtr.Zero;
        private int ownInputDepth;
        internal int InstallError { get; private set; }

        internal Func<string, bool> CaptureKeyDown { get; set; }
        private readonly HashSet<Keys> capturedKeys = new HashSet<Keys>();

        #endregion

        #region 掛鉤啟停與模擬輸入
        public bool Start()
        {
            if (_hookId != IntPtr.Zero)
                return true;

            _proc = HookCallback;
            _hookId = SetWindowsHookEx(WH_KEYBOARD_LL, _proc, GetModuleHandle(null), 0);
            InstallError = _hookId == IntPtr.Zero ? Marshal.GetLastWin32Error() : 0;
            return _hookId != IntPtr.Zero;
        }

        public void Stop()
        {
            if (_hookId != IntPtr.Zero)
            {
                UnhookWindowsHookEx(_hookId);
                _hookId = IntPtr.Zero;
            }
            capturedKeys.Clear();
        }

        internal void DispatchOwnInput(Action send)
        {
            ownInputDepth++;
            try { send(); }
            finally { ownInputDepth--; }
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
            ownInputDepth == 0 || (flags & LLKHF_INJECTED) == 0;

        private bool HandleKeyMessage(Keys key, int message)
        {
            if (message == WM_KEYDOWN || message == WM_ALTDOWN)
            {
                if (capturedKeys.Contains(key) || capturedKeys.Contains(GenericModifier(key)))
                    return true;
                if (CaptureKeyDown?.Invoke(FormatKeyValue(key)) == true)
                {
                    capturedKeys.Add(key);
                    return true;
                }
            }
            else if (message == WM_KEYUP || message == WM_ALTUP)
            {
                if (capturedKeys.Remove(key) || capturedKeys.Remove(GenericModifier(key)))
                    return true;
            }
            return false;
        }

        internal bool CaptureFromControl(Keys key, Func<string, bool> captureBinding)
        {
            if (!captureBinding(FormatKeyValue(key)))
                return false;

            capturedKeys.Add(key);
            return true;
        }

        #endregion

        #region 按鍵名稱正規化
        private static Keys GenericModifier(Keys key)
        {
            switch (key)
            {
                case Keys.LShiftKey:
                case Keys.RShiftKey:
                    return Keys.ShiftKey;
                case Keys.LControlKey:
                case Keys.RControlKey:
                    return Keys.ControlKey;
                case Keys.LMenu:
                case Keys.RMenu:
                    return Keys.Menu;
                default:
                    return key;
            }
        }

        private static string FormatKeyValue(Keys key)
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
