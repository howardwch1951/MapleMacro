using System.Collections.Generic;

namespace MapleMacro
{
    internal sealed class ScriptDocument
    {
        internal const int CurrentVersion = 1;
        public int FormatVersion { get; set; } = CurrentVersion;
        public List<ScriptCommand> Commands { get; set; } = new();
        public ScriptSettings Settings { get; set; } = new();
    }

    internal sealed class ScriptSettings
    {
        public ScriptExecutionSettings Execution { get; set; } = new();
        public ScriptHotKeys HotKeys { get; set; } = new();
        public ScriptEditorSettings Editor { get; set; } = new();
    }

    internal sealed class ScriptExecutionSettings
    {
        public string Mode { get; set; } = "Loop";
        public ScriptTime Interval { get; set; }
        public ScriptTime Duration { get; set; }
    }

    internal sealed class ScriptHotKeys
    {
        public string Start { get; set; } = "F7";
        public string Stop { get; set; } = "F8";
        public string CaptureCoordinates { get; set; } = "F9";
    }

    internal sealed class ScriptEditorSettings
    {
        public bool StopWhenWindowCloses { get; set; }
        public bool BringTargetForward { get; set; } = true;
        public bool LockCoordinates { get; set; }
    }

    internal readonly record struct ScriptTime(int Hours, int Minutes, int Seconds);
}
