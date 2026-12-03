using System;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace MapleMacro
{
    internal static class ScriptFile
    {
        internal const string Extension = ".mmscript";
        internal const string Filter = "MapleMacro 腳本 (*.mmscript)|*.mmscript";
        internal const string LegacyFilter = "舊版腳本 (*.json)|*.json";

        internal static ScriptDocument Read(string path)
        {
            var root = ReadJson(path);
            if (root is not JObject data || data["FormatVersion"]?.Type != JTokenType.Integer ||
                (int)data["FormatVersion"] != ScriptDocument.CurrentVersion ||
                data["Settings"] is not JObject settings || data["Commands"] is not JArray rows)
                throw new InvalidDataException("此腳本格式不完整，或其版本目前不受支援。舊版 JSON 請使用「匯入舊版腳本」。");

            var serializer = JsonSerializer.Create(new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore });
            var document = new ScriptDocument { Settings = settings.ToObject<ScriptSettings>(serializer) };
            ReadCommands(document, rows, allowLegacyCommands: false);
            return document;
        }

        internal static ScriptDocument ImportLegacy(string path)
        {
            if (ReadJson(path) is not JArray rows)
                throw new InvalidDataException("舊版 JSON 腳本應是指令陣列，例如 [ { ... } ]。新版 .mmscript 請使用「開啟腳本」。");

            var document = new ScriptDocument();
            ReadCommands(document, rows, allowLegacyCommands: true);
            var mouseCommands = document.Commands.Where(command => command.Type == "滑鼠").ToList();
            document.Settings.Editor.LockCoordinates = mouseCommands.Count > 0 &&
                mouseCommands.All(command => command.IsLockPoint);
            return document;
        }

        private static JToken ReadJson(string path)
        {
            // Date-like strings in script text and window titles must remain strings.
            using var reader = new JsonTextReader(File.OpenText(path)) { DateParseHandling = DateParseHandling.None };
            var root = JToken.Load(reader);
            if (reader.Read())
                throw new InvalidDataException("腳本檔案包含多餘的 JSON 內容。");
            return root;
        }

        private static void ReadCommands(ScriptDocument document, JArray rows, bool allowLegacyCommands)
        {
            foreach (JToken row in rows)
            {
                try
                {
                    if (row is not JObject commandData)
                        throw new InvalidDataException("指令必須是 JSON 物件。");
                    var command = allowLegacyCommands && commandData["Type"] == null
                        ? ReadLegacyCommand(commandData)
                        : commandData.ToObject<ScriptCommand>();
                    if (string.IsNullOrWhiteSpace(command.Type) ||
                        string.IsNullOrWhiteSpace(command.Function) || command.Command == null)
                        throw new InvalidDataException("缺少指令類型、功能或內容。");
                    command.Info ??= "";
                    command.Note ??= "";
                    if (allowLegacyCommands && command.Type == "其他" && command.Function == "等待")
                        command.Command = NormalizeLegacyWait(command.Command);
                    document.Commands.Add(command);
                }
                catch (Exception ex) when (ex is JsonException or InvalidDataException or FormatException or ArgumentException or OverflowException)
                {
                    throw new InvalidDataException($"第 {document.Commands.Count + 1} 筆腳本指令格式錯誤：{ex.Message}", ex);
                }
            }
        }

        private static ScriptCommand ReadLegacyCommand(JObject data)
        {
            if (data["Point"] is not JObject point)
                return ConvertLegacy(data.ToObject<LegacyScriptCommand>());

            // Early serializers used an X/Y object, while the Point converter also accepts a string.
            if (!int.TryParse((string)point["X"], NumberStyles.Integer, CultureInfo.InvariantCulture, out int x) ||
                !int.TryParse((string)point["Y"], NumberStyles.Integer, CultureInfo.InvariantCulture, out int y))
                throw new InvalidDataException("座標必須包含整數 X 和 Y。");
            return ConvertLegacy(new LegacyScriptCommand
            {
                Name = (string)data["Name"],
                Command = (string)data["Command"],
                Point = new Point(x, y),
                LockWindow = (bool?)data["LockWindow"] ?? false
            });
        }

        private static string NormalizeLegacyWait(string value)
        {
            if ((!double.TryParse(value, NumberStyles.Float, CultureInfo.CurrentCulture, out double seconds) &&
                 !double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out seconds)) ||
                !double.IsFinite(seconds) || seconds < 0 || seconds >= TimeSpan.MaxValue.TotalSeconds)
                throw new InvalidDataException("等待時間必須是有效的非負秒數。");
            return seconds.ToString("R", CultureInfo.CurrentCulture);
        }

        internal static void Write(string path, ScriptDocument document)
        {
            string temporary = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
            try
            {
                File.WriteAllText(temporary, JsonConvert.SerializeObject(document, Formatting.Indented));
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
            {
                var point = legacy.Point ?? throw new InvalidDataException("滑鼠指令缺少座標。");
                return new ScriptCommand
                {
                    Type = "滑鼠", Function = name.Contains("Left Click") ? "左鍵" : "右鍵",
                    Command = $"{point.X},{point.Y}", IsLockPoint = legacy.LockWindow,
                    Info = $"{(legacy.LockWindow ? "視窗內座標" : "座標")}({point.X}, {point.Y})"
                };
            }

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

