using System;
using System.Windows.Forms;
using Velopack;

namespace MapleMacro
{
    internal static class Program
    {
        /// <summary>
        /// 應用程式的主要進入點。
        /// </summary>
        [STAThread]
        static void Main()
        {
            VelopackApp.Build().SetAutoApplyOnStartup(false).Run();
            AppDataPaths.Configure(UpdateService.Instance);
            ApplicationConfiguration.Initialize();
            Application.Run(new MainForm());
        }
    }
}
