using System.Drawing;

namespace MapleMacro
{
    // 舊版腳本的欄位名稱需與既有 JSON 相符。
    public class LegacyScriptCommand
    {
        public string Name { get; set; }
        public string Command { get; set; }
        public Point? Point { get; set; }
        public bool LockWindow { get; set; }
    }
}
