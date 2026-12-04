using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Security.Principal;
using System.Windows.Forms;
using Velopack;

namespace MapleMacro
{
    internal static class Program
    {
        private const int ElevationCancelled = 1223;

        /// <summary>
        /// 應用程式的主要進入點。
        /// </summary>
        [STAThread]
        static void Main(string[] args)
        {
            VelopackApp.Build().SetAutoApplyOnStartup(false).Run();
            ApplicationConfiguration.Initialize();
            if (!EnsureAdministrator(args))
                return;

            AppDataPaths.Configure(UpdateService.Instance);
            Application.Run(new MainForm());
        }

        #region 系統管理員權限
        private static bool EnsureAdministrator(string[] args)
        {
            using var identity = WindowsIdentity.GetCurrent();
            if (new WindowsPrincipal(identity).IsInRole(WindowsBuiltInRole.Administrator))
                return true;

            // Velopack 以 CreateProcess 啟動主程式。先讓啟動器啟動，再由 Windows 處理 UAC。
            string executable = Environment.ProcessPath;
            try
            {
                var startInfo = new ProcessStartInfo(executable)
                {
                    UseShellExecute = true,
                    Verb = "runas",
                    WorkingDirectory = Environment.CurrentDirectory
                };
                if (string.Equals(Path.GetFileName(executable), "dotnet.exe", StringComparison.OrdinalIgnoreCase))
                    startInfo.ArgumentList.Add(typeof(Program).Assembly.Location);
                foreach (string arg in args)
                    startInfo.ArgumentList.Add(arg);

                using var elevatedProcess = Process.Start(startInfo);
            }
            catch (Win32Exception ex) when (ex.NativeErrorCode == ElevationCancelled)
            {
                // 使用者取消 UAC，結束本次啟動。
            }
            catch (Win32Exception ex)
            {
                AppPrompt.Show(null, $"無法以系統管理員身分啟動 MapleMacro。\r\n{ex.Message}",
                    "MapleMacro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return false;
        }
        #endregion
    }
}
