using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;

namespace MapleMacro
{
    public partial class frmScriptEditor
    {
        private sealed record ScriptWindowTarget(string ProcessName, string Title);

        private delegate bool EnumWindowsCallback(IntPtr window, IntPtr parameter);

        [DllImport("user32.dll")]
        private static extern bool EnumWindows(EnumWindowsCallback callback, IntPtr parameter);

        private bool TryRestoreTargetWindow()
        {
            var identity = targetIdentity;
            if (!chbLockWindow.Checked || identity == null ||
                string.IsNullOrWhiteSpace(identity.ProcessName) || string.IsNullOrWhiteSpace(identity.Title))
                return false;

            IntPtr match = IntPtr.Zero;
            uint matchProcessId = 0;
            var title = new StringBuilder(256);
            // A closed HWND is not reusable. Only relock an unambiguous process/title match.
            bool enumerated = EnumWindows((window, parameter) =>
            {
                if (!IsWindowVisible(window) || GetWindowThreadProcessId(window, out uint processId) == 0 ||
                    processId == currentProcessId || GetWindowText(window, title, title.Capacity) == 0 ||
                    !string.Equals(title.ToString(), identity.Title, StringComparison.Ordinal))
                    return true;

                try
                {
                    using var process = Process.GetProcessById((int)processId);
                    if (!string.Equals(process.ProcessName, identity.ProcessName, StringComparison.OrdinalIgnoreCase))
                        return true;
                    if (match != IntPtr.Zero)
                        return false;
                    match = window;
                    matchProcessId = processId;
                }
                catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or Win32Exception)
                {
                    // The window may close or become unavailable during enumeration.
                }
                return true;
            }, IntPtr.Zero);

            if (!enumerated || match == IntPtr.Zero ||
                GetWindowThreadProcessId(match, out uint actualProcessId) == 0 || actualProcessId != matchProcessId)
                return false;
            SetTargetWindow(match, matchProcessId, identity);
            return true;
        }
    }
}
