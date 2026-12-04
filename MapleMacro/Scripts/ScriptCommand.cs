using Newtonsoft.Json;

namespace MapleMacro
{
    public class ScriptCommand
    {        
        public string Type { get; set; }
        public string Function { get; set; }
        public string Command { get; set; }
        public string Info { get; set; } = "";
        // 舊腳本缺少此欄位時，座標視為螢幕絕對座標。
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Include, NullValueHandling = NullValueHandling.Ignore)]
        public bool IsLockPoint { get; set; }
        public string Note { get; set; } = "";

        internal bool IsMouse => Type?.Contains("滑鼠") == true;

        [JsonIgnore]
        public string DisplayInfo => IsMouse
            ? $"{(IsLockPoint ? "視窗內座標" : "螢幕座標")}({Command})"
            : Info;

        internal ScriptCommand Copy() => (ScriptCommand)MemberwiseClone();

        public override bool Equals(object obj)
        {
            if (obj == null || GetType() != obj.GetType())
                return false;

            ScriptCommand other = (ScriptCommand)obj;
            return Type == other.Type && Function == other.Function && Command == other.Command &&
                Info == other.Info && IsLockPoint == other.IsLockPoint && Note == other.Note;
        }

        public override int GetHashCode()
        {
            return new { Type, Function, Command, Info, IsLockPoint, Note }.GetHashCode();
        }
    }
}
