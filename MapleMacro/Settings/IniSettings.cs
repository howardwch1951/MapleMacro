using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Newtonsoft.Json;

namespace MapleMacro
{
    internal static class IniSettings
    {
        private static string settingsDirectory = Application.StartupPath;
        private static string IniPath => Path.Combine(settingsDirectory, "MapleMacro.ini");

        internal static void UseDirectory(string directory) => settingsDirectory = directory;
        private static readonly Dictionary<string, Dictionary<string, string>> sections =
            new Dictionary<string, Dictionary<string, string>>(StringComparer.OrdinalIgnoreCase);
        private static Timer writeTimer;
        private static bool loaded;
        private static bool frozen;
        internal static bool WindowTrackingPaused { get; set; }
        private static bool dirty;

        internal static string LastScript => Read("Session", "LastScript", "");

        #region INI 讀取與儲存
        internal static void ReadConfigFile()
        {
            if (loaded)
                return;
            loaded = true;
            if (!File.Exists(IniPath))
            {
                ImportLegacy();
                return;
            }

            string section = "Session";
            foreach (string line in File.ReadLines(IniPath))
            {
                string trimmed = line.Trim();
                if (trimmed.StartsWith("[") && trimmed.EndsWith("]"))
                    section = trimmed.Substring(1, trimmed.Length - 2);
                else if (trimmed.Length != 0 && trimmed[0] != ';' && trimmed[0] != '#')
                {
                    int separator = line.IndexOf('=');
                    if (separator > 0)
                        Section(section)[line.Substring(0, separator).Trim()] = line.Substring(separator + 1);
                }
            }
        }

        internal static string Read(string section, string key, string fallback)
        {
            ReadConfigFile();
            return sections.TryGetValue(section, out var fields) && fields.TryGetValue(key, out var value) ? value : fallback;
        }

        internal static bool ReadBool(string section, string key, bool fallback) =>
            bool.TryParse(Read(section, key, ""), out bool value) ? value : fallback;

        internal static void Set(string section, string key, string value)
        {
            ReadConfigFile();
            var fields = Section(section);
            value = (value ?? "").Replace("\r", "").Replace("\n", "");
            if (fields.TryGetValue(key, out var oldValue) && oldValue == value)
                return;

            fields[key] = value;
            ScheduleSave();
        }

        internal static void RemoveKeys(string section, params string[] keys)
        {
            ReadConfigFile();
            if (!sections.TryGetValue(section, out var fields))
                return;

            bool removed = false;
            foreach (string key in keys)
                removed |= fields.Remove(key);
            if (removed)
                ScheduleSave();
        }

        private static void ScheduleSave()
        {
            dirty = true;
            if (writeTimer == null)
            {
                writeTimer = new Timer { Interval = 250 };
                writeTimer.Tick += (sender, args) =>
                {
                    try { SaveConfigFile(); }
                    catch (IOException ex) { System.Diagnostics.Trace.TraceError(ex.ToString()); }
                    catch (UnauthorizedAccessException ex) { System.Diagnostics.Trace.TraceError(ex.ToString()); }
                };
            }
            if (!writeTimer.Enabled)
                writeTimer.Start();
        }

        private static Dictionary<string, string> Section(string name)
        {
            if (!sections.TryGetValue(name, out var fields))
            {
                fields = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                sections.Add(name, fields);
            }
            return fields;
        }

        internal static void SaveConfigFile()
        {
            writeTimer?.Stop();
            if (!dirty && File.Exists(IniPath))
                return;

            var text = new StringBuilder();
            foreach (var section in sections)
            {
                text.AppendLine("[" + section.Key + "]");
                foreach (var field in section.Value)
                    text.AppendLine(field.Key + "=" + field.Value);
                text.AppendLine();
            }

            // 完整寫出暫存檔，再替換原設定檔。
            string temporary = IniPath + "." + Guid.NewGuid().ToString("N") + ".tmp";
            try
            {
                File.WriteAllText(temporary, text.ToString(), new UTF8Encoding(true));
                if (File.Exists(IniPath))
                    File.Replace(temporary, IniPath, null);
                else
                    File.Move(temporary, IniPath);
                dirty = false;
            }
            finally
            {
                if (File.Exists(temporary))
                    File.Delete(temporary);
            }
        }

        #endregion

        #region 控制項與工作階段設定
        internal static void SaveLastScripts(string path) =>
            Set("Session", "LastScript", File.Exists(path) ? path : "");

        internal static bool WasOpen(string name, bool fallback = false) =>
            ReadBool("Window." + name, "Open", fallback);

        #endregion

        #region 視窗位置與開啟狀態
        internal static DockedEdge ReadFollowerEdge(Form window, DockedEdge fallback)
        {
            const DockedEdge horizontal = DockedEdge.Left | DockedEdge.Right;
            const DockedEdge vertical = DockedEdge.Top | DockedEdge.Bottom;
            string section = "Window." + window.Name;
            return Enum.TryParse(Read(section, "DockedEdge", ""), out DockedEdge edge) &&
                (edge & ~(horizontal | vertical)) == 0 &&
                (edge & horizontal) != horizontal && (edge & vertical) != vertical
                ? edge
                : fallback;
        }

        internal static bool TryReadDetachedLocation(Form window, out Point location) =>
            TryReadFollowerPosition(window, "Detached", out location);

        internal static bool TryReadDockedOffset(Form window, out Point offset) =>
            TryReadFollowerPosition(window, "DockedOffset", out offset);

        private static bool TryReadFollowerPosition(Form window, string keyPrefix, out Point position)
        {
            string section = "Window." + window.Name;
            position = Point.Empty;
            if (!int.TryParse(Read(section, keyPrefix + "X", ""), out int x) ||
                !int.TryParse(Read(section, keyPrefix + "Y", ""), out int y))
                return false;

            position = new Point(x, y);
            return true;
        }

        internal static void SaveFollowerPlacement(Form window, DockedEdge edge, Point dockedOffset)
        {
            if (frozen || WindowTrackingPaused)
                return;

            string section = "Window." + window.Name;
            Set(section, "DockedEdge", edge.ToString());
            string keyPrefix = edge == DockedEdge.None ? "Detached" : "DockedOffset";
            Point position = edge == DockedEdge.None ? window.Location : dockedOffset;
            Set(section, keyPrefix + "X", position.X.ToString());
            Set(section, keyPrefix + "Y", position.Y.ToString());
        }

        internal static void TrackWindow(Form window, bool trackBounds = true)
        {
            bool ready = false;
            void SaveState()
            {
                if (!ready || frozen || WindowTrackingPaused || window.IsDisposed || !window.IsHandleCreated)
                    return;
                string section = "Window." + window.Name;
                if (trackBounds)
                {
                    var bounds = window.WindowState == FormWindowState.Normal ? window.Bounds : window.RestoreBounds;
                    Set(section, "X", bounds.X.ToString());
                    Set(section, "Y", bounds.Y.ToString());
                    Set(section, "Width", bounds.Width.ToString());
                    Set(section, "Height", bounds.Height.ToString());
                    Set(section, "State", window.WindowState.ToString());
                }
                if (window.Owner == null || (window.Owner.Visible && window.Owner.WindowState != FormWindowState.Minimized))
                    Set(section, "Open", window.Visible.ToString());
            }

            void BeginTracking()
            {
                if (trackBounds)
                    RestoreWindow(window);
                ready = true;
                SaveState();
            }

            if (window.Visible)
                BeginTracking();
            else
                window.Load += (sender, args) => BeginTracking();
            window.Shown += (sender, args) => SaveState();
            if (trackBounds)
            {
                window.LocationChanged += (sender, args) => SaveState();
                window.SizeChanged += (sender, args) => SaveState();
            }
            window.VisibleChanged += (sender, args) => SaveState();
            window.FormClosed += (sender, args) =>
            {
                if (!frozen && args.CloseReason == CloseReason.UserClosing)
                {
                    Set("Window." + window.Name, "Open", "False");
                    SaveConfigFile();
                }
            };
        }

        private static void RestoreWindow(Form window)
        {
            string section = "Window." + window.Name;
            if (!int.TryParse(Read(section, "X", ""), out int x) ||
                !int.TryParse(Read(section, "Y", ""), out int y))
            {
                WindowLayout.FitToWorkingArea(window, Screen.FromControl(window).WorkingArea, window.Location);
                return;
            }

            if (window.FormBorderStyle == FormBorderStyle.Sizable &&
                int.TryParse(Read(section, "Width", ""), out int width) && width >= 160 &&
                int.TryParse(Read(section, "Height", ""), out int height) && height >= 120)
                window.Size = new Size(width, height);

            var screens = Screen.AllScreens.Select(screen => screen.WorkingArea).ToArray();
            var bounds = new Rectangle(x, y, window.Width, window.Height);
            if (!screens.Any(area => area.IntersectsWith(bounds)))
            {
                WindowLayout.FitToWorkingArea(window, Screen.FromControl(window).WorkingArea, window.Location);
                return;
            }
            var screenArea = Screen.FromRectangle(bounds).WorkingArea;
            window.StartPosition = FormStartPosition.Manual;
            WindowLayout.FitToWorkingArea(window, screenArea, bounds.Location);
            if (Enum.TryParse(Read(section, "State", ""), out FormWindowState state) &&
                (state == FormWindowState.Maximized || (state == FormWindowState.Minimized && window.MinimizeBox)))
                window.WindowState = state;
        }

        #endregion

        #region 結束工作階段與舊版設定匯入
        internal static void FinishSession()
        {
            SaveConfigFile();
            frozen = true;
        }

        private static void ImportLegacy()
        {
            string previous = Path.Combine(settingsDirectory, "Config.json");
            try
            {
                if (File.Exists(previous))
                {
                    var data = JsonConvert.DeserializeObject<LegacyConfig>(File.ReadAllText(previous));
                    if (data != null)
                    {
                        foreach (var item in data.HotKey ?? new List<LegacyHotKey>())
                            if (!string.IsNullOrEmpty(item?.Key))
                                Set(item.Key.StartsWith("執行間隔", StringComparison.Ordinal) ? "Execution" : "HotKeys", item.Key, item.Command);
                        foreach (var window in data.WindowLocation ?? new List<LegacyWindow>())
                        {
                            if (string.IsNullOrEmpty(window?.Form))
                                continue;
                            string name = window.Form == "frmMain" ? "MainForm" : window.Form == "frmScriptSetting" ? "frmScriptEditor" : window.Form;
                            Set("Window." + name, "X", window.X.ToString());
                            Set("Window." + name, "Y", window.Y.ToString());
                        }
                        SaveLastScripts(data.LastScripts);
                    }
                }
            }
            catch (JsonException ex) { System.Diagnostics.Trace.TraceWarning(ex.Message); }
        }

        private sealed class LegacyConfig
        {
            public List<LegacyWindow> WindowLocation { get; set; }
            public List<LegacyHotKey> HotKey { get; set; }
            public string LastScripts { get; set; }
        }

        private sealed class LegacyWindow
        {
            public string Form { get; set; }
            public int X { get; set; }
            public int Y { get; set; }
        }

        private sealed class LegacyHotKey
        {
            public string Key { get; set; }
            public string Command { get; set; }
        }
        #endregion
    }
}
