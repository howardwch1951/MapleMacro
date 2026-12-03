using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace MapleMacro
{
    internal static class ScriptFile
    {
        internal static List<ScriptCommand> Read(string path, out bool converted)
        {
            var rows = JArray.Parse(File.ReadAllText(path));
            converted = rows.OfType<JObject>().Any(row => row["Name"] != null && row["Type"] == null);
            var commands = new List<ScriptCommand>(rows.Count);
            foreach (JToken row in rows)
            {
                if (!(row is JObject data))
                    throw new InvalidDataException("每筆腳本指令都必須是 JSON 物件。");

                var command = data["Type"] != null ? data.ToObject<ScriptCommand>() :
                    ConvertLegacy(data.ToObject<LegacyScriptCommand>());
                if (string.IsNullOrWhiteSpace(command.Type) ||
                    string.IsNullOrWhiteSpace(command.Function) || command.Command == null)
                    throw new InvalidDataException($"第 {commands.Count + 1} 筆腳本指令格式錯誤。");
                commands.Add(command);
            }
            return commands;
        }

        internal static void Write(string path, IEnumerable<ScriptCommand> commands) => WriteJson(path, commands);

        internal static void WriteJson(string path, object data)
        {
            string temporary = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
            try
            {
                File.WriteAllText(temporary, JsonConvert.SerializeObject(data, Formatting.Indented));
                if (File.Exists(path))
                    File.Replace(temporary, path, null);
                else
                    File.Move(temporary, path);
            }
            finally
            {
                if (File.Exists(temporary))
                    File.Delete(temporary);
            }
        }

        private static ScriptCommand ConvertLegacy(LegacyScriptCommand legacy)
        {
            string name = legacy.Name ?? "";
            if (name.Contains("Left Click") || name.Contains("Right Click"))
                return new ScriptCommand
                {
                    Type = "滑鼠", Function = name.Contains("Left Click") ? "左鍵" : "右鍵",
                    Command = $"{legacy.Point.X},{legacy.Point.Y}", IsLockPoint = legacy.LockWindow,
                    Info = $"{(legacy.LockWindow ? "視窗內座標" : "座標")}({legacy.Point.X}, {legacy.Point.Y})"
                };

            if (name.Contains("Sleep"))
                return new ScriptCommand
                {
                    Type = "其他", Function = "等待", Command = legacy.Command,
                    Info = $"等待 {legacy.Command} 秒"
                };

            string function = name.Contains("KeyPress") ? "按鍵" :
                name.Contains("KeyDown") ? "按下" : name.Contains("KeyUp") ? "彈起" : null;
            string key = name.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).Skip(1).FirstOrDefault();
            if (function == null || key == null)
                throw new InvalidDataException("舊版腳本包含無法識別的指令：" + name);

            return new ScriptCommand { Type = "鍵盤", Function = function, Command = key, Info = $"{function} {key}" };
        }
    }
}

