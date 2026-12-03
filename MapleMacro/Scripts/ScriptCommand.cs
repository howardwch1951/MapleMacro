namespace MapleMacro
{
    public class ScriptCommand
    {        
        public string Type { get; set; }
        public string Function { get; set; }
        public string Command { get; set; }
        public string Info { get; set; } = "";
        public bool IsLockPoint { get; set; } = false;
        public string Note { get; set; } = "";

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
