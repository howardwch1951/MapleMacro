using System.Globalization;

namespace MapleMacro
{
    internal static class ScriptPreferences
    {
        private const string Execution = "Execution";
        private const string HotKeys = "HotKeys";
        private const string Editor = "Editor";

        internal static void RemoveStoredDraftFields() =>
            IniSettings.RemoveKeys(Editor, "LockWindow", "TargetProcess", "TargetTitleJson",
                "MouseAction", "MouseX", "MouseY", "KeyAction", "Key", "TextJson",
                "等待(時)", "等待(分)", "等待(秒)", "等待(毫秒)");

        internal static ScriptSettings Read()
        {
            return new ScriptSettings
            {
                Execution = new ScriptExecutionSettings
                {
                    Mode = IniSettings.Read(Execution, "Mode", "Loop"),
                    Interval = ReadTime(Execution, "執行間隔"),
                    Duration = ReadTime(Execution, "限時")
                },
                HotKeys = new ScriptHotKeys
                {
                    Start = IniSettings.Read(HotKeys, "開始", "F7"),
                    Stop = IniSettings.Read(HotKeys, "停止", "F8"),
                    CaptureCoordinates = IniSettings.Read(HotKeys, "設定座標", "F9")
                },
                Editor = new ScriptEditorSettings
                {
                    StopWhenWindowCloses = IniSettings.ReadBool(Editor, "StopWhenWindowCloses", false),
                    BringTargetForward = IniSettings.ReadBool(Editor, "BringTargetForward", true),
                    LockCoordinates = IniSettings.ReadBool(Editor, "LockCoordinates", false)
                }
            };
        }

        internal static void Save(ScriptSettings settings)
        {
            IniSettings.Set(Execution, "Mode", settings.Execution.Mode);
            WriteTime(Execution, "執行間隔", settings.Execution.Interval);
            WriteTime(Execution, "限時", settings.Execution.Duration);
            IniSettings.Set(HotKeys, "開始", settings.HotKeys.Start);
            IniSettings.Set(HotKeys, "停止", settings.HotKeys.Stop);
            IniSettings.Set(HotKeys, "設定座標", settings.HotKeys.CaptureCoordinates);

            var editor = settings.Editor;
            IniSettings.Set(Editor, "StopWhenWindowCloses", editor.StopWhenWindowCloses.ToString());
            IniSettings.Set(Editor, "BringTargetForward", editor.BringTargetForward.ToString());
            IniSettings.Set(Editor, "LockCoordinates", editor.LockCoordinates.ToString());
        }

        private static ScriptTime ReadTime(string section, string prefix) =>
            new(ReadNumber(section, prefix + "(時)"), ReadNumber(section, prefix + "(分)"), ReadNumber(section, prefix + "(秒)"));

        private static void WriteTime(string section, string prefix, ScriptTime time)
        {
            WriteNumber(section, prefix + "(時)", time.Hours);
            WriteNumber(section, prefix + "(分)", time.Minutes);
            WriteNumber(section, prefix + "(秒)", time.Seconds);
        }

        private static int ReadNumber(string section, string key) =>
            int.TryParse(IniSettings.Read(section, key, "0"), NumberStyles.Integer, CultureInfo.InvariantCulture, out int value)
                ? value : 0;

        private static void WriteNumber(string section, string key, int value) =>
            IniSettings.Set(section, key, value.ToString(CultureInfo.InvariantCulture));

    }
}
