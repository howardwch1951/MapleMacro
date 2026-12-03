using System;
using System.IO;
using System.Windows.Forms;

namespace MapleMacro
{
    internal static class AppDataPaths
    {
        internal static string RootDirectory { get; private set; } = Application.StartupPath;
        internal static string ScriptsDirectory => Path.Combine(RootDirectory, "Script");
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

        internal static void InitializeScriptsDirectory()
        {
            string legacyDirectory = Path.Combine(RootDirectory, "ScriptsCommand");
            string destination = ScriptsDirectory;
            if (!Directory.Exists(destination) && Directory.Exists(legacyDirectory))
            {
                try
                {
                    if ((File.GetAttributes(legacyDirectory) & FileAttributes.ReparsePoint) == 0)
                        Directory.Move(legacyDirectory, destination);
                }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
                {
                    System.Diagnostics.Trace.TraceWarning(ex.Message);
                }
            }

            Directory.CreateDirectory(destination);
            if (Directory.Exists(legacyDirectory))
                return;

            // Also recover the last-script path if the folder moved before the INI was saved.
            string path = IniSettings.LastScript;
            if (!Path.IsPathFullyQualified(path) || File.Exists(path))
                return;

            try
            {
                string prefix = Path.GetFullPath(legacyDirectory) + Path.DirectorySeparatorChar;
                string fullPath = Path.GetFullPath(path);
                if (fullPath.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                {
                    string migratedPath = Path.Combine(destination, fullPath[prefix.Length..]);
                    if (File.Exists(migratedPath))
                        IniSettings.SaveLastScripts(migratedPath);
                }
            }
            catch (Exception ex) when (ex is ArgumentException or NotSupportedException or PathTooLongException)
            {
                System.Diagnostics.Trace.TraceWarning(ex.Message);
            }
        }
    }
}
