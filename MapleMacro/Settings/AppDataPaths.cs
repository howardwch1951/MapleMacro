using System;
using System.IO;
using System.Windows.Forms;

namespace MapleMacro
{
    internal static class AppDataPaths
    {
        internal static string RootDirectory { get; private set; } = Application.StartupPath;
        internal static string ScriptsDirectory => Path.Combine(RootDirectory, "ScriptsCommand");
        internal static string LogConfiguration => Path.Combine(RootDirectory, "log4net.config.xml");

        internal static void Configure(UpdateService update)
        {
            if (update.IsInstalled)
            {
                // Velopack replaces the current application directory during each update.
                RootDirectory = update.IsPortable
                    ? Path.GetFullPath(Path.Combine(Application.StartupPath, "..", "Data"))
                    : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "MapleMacro");
            }
            IniSettings.UseDirectory(RootDirectory);
        }
    }
}
