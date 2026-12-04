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
        internal const string OpenFilter = "所有支援的腳本 (*.mmscript;*.json)|*.mmscript;*.json|" + Filter + "|舊版 JSON 腳本 (*.json)|*.json";

        internal static (ScriptDocument Document, bool RequiresUpgrade) Read(string path)
        {
            var root = ReadJson(path);
            var serializer = JsonSerializer.Create(new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore });
            if (root is JArray array)
            {
                var legacyDocument = new ScriptDocument();
                ReadCommands(legacyDocument, array, serializer, allowLegacyCommands: true, defaultWindowCoordinates: false);
                var mouseCommands = legacyDocument.Commands.Where(command => command.IsMouse).ToList();
                legacyDocument.Settings.Editor.LockCoordinates = mouseCommands.Count > 0 &&
                    mouseCommands.All(command => command.IsLockPoint);
                return (legacyDocument, true);
            }

            if (root is not JObject data)
                throw new InvalidDataException("腳本須為指令陣列或包含 Commands 的 JSON 物件。");

            int version = ReadFormatVersion(data);
            var commands = GetField(data, "Commands") ?? GetField(data, "ScriptCommands") ?? GetField(data, "ListCommand");
            if (commands is not JArray rows)
                throw new InvalidDataException("此腳本缺少有效的指令清單。");

            JToken rawSettings = GetField(data, "Settings");
            if (rawSettings != null && rawSettings.Type != JTokenType.Null && rawSettings is not JObject)
                throw new InvalidDataException("腳本設定須為 JSON 物件。");

            bool requiresUpgrade = version < ScriptDocument.CurrentFormatVersion ||
                rawSettings is not JObject || !ReferenceEquals(commands, GetField(data, "Commands"));
            var settings = (rawSettings as JObject ?? data).ToObject<ScriptSettings>(serializer);
            bool? storedCoordinateMode = requiresUpgrade ? ReadCoordinateMode(rawSettings as JObject, data) : null;
            var document = new ScriptDocument { Settings = settings };
            if (storedCoordinateMode.HasValue)
                document.Settings.Editor.LockCoordinates = storedCoordinateMode.Value;
            ReadCommands(document, rows, serializer, requiresUpgrade, requiresUpgrade && storedCoordinateMode == true);
            return (document, requiresUpgrade);
        }

        private static int ReadFormatVersion(JObject data)
        {
            JToken version = GetField(data, "FormatVersion");
            if (version == null || version.Type == JTokenType.Null)
                return 0;
            if (version.Type != JTokenType.Integer || !int.TryParse(version.ToString(), out int value) || value < 0)
                throw new InvalidDataException("腳本格式版本必須為非負整數。");
            if (value > ScriptDocument.CurrentFormatVersion)
                throw new InvalidDataException($"此腳本使用第 {value} 版格式，請更新 MapleMacro 後再開啟。");
            return value;
        }

        private static JToken GetField(JObject data, string name) => data?.GetValue(name, StringComparison.OrdinalIgnoreCase);

        private static bool? ReadCoordinateMode(JObject settings, JObject root) =>
            (bool?)GetField(GetField(settings, "Editor") as JObject, "LockCoordinates") ??
            (bool?)GetField(settings, "LockCoordinates") ??
            (bool?)GetField(GetField(root, "Editor") as JObject, "LockCoordinates") ??
            (bool?)GetField(root, "LockCoordinates");

        private static JToken ReadJson(string path)
        {
            // Date-like strings in script text and window titles must remain strings.
            using var reader = new JsonTextReader(File.OpenText(path)) { DateParseHandling = DateParseHandling.None };
            var root = JToken.Load(reader);
            if (reader.Read())
                throw new InvalidDataException("腳本檔案包含多餘的 JSON 內容。");
            return root;
        }

        private static void ReadCommands(ScriptDocument document, JArray rows, JsonSerializer serializer,
            bool allowLegacyCommands, bool defaultWindowCoordinates)
        {
            foreach (JToken row in rows)
            {
                try
                {
                    if (row is not JObject commandData)
                        throw new InvalidDataException("指令必須是 JSON 物件。");
                    var command = allowLegacyCommands && GetField(commandData, "Type") == null
                        ? ReadLegacyCommand(commandData, serializer)
                        : commandData.ToObject<ScriptCommand>(serializer);
                    if (string.IsNullOrWhiteSpace(command.Type) ||
                        string.IsNullOrWhiteSpace(command.Function) || command.Command == null)
                        throw new InvalidDataException("缺少指令類型、功能或內容。");
                    command.Info ??= "";
                    command.Note ??= "";
                    if (allowLegacyCommands && command.IsMouse)
                    {
                        command.IsLockPoint = (bool?)GetField(commandData, nameof(ScriptCommand.IsLockPoint)) ??
                            (bool?)GetField(commandData, "IsWindowRelative") ??
                            (bool?)GetField(commandData, "LockToWindow") ??
                            (bool?)GetField(commandData, "LockWindow") ??
                            defaultWindowCoordinates;
                    }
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

        private static ScriptCommand ReadLegacyCommand(JObject data, JsonSerializer serializer)
        {
            if (GetField(data, "Point") is not JObject point)
                return ConvertLegacy(data.ToObject<LegacyScriptCommand>(serializer));

            // Early serializers used an X/Y object, while the Point converter also accepts a string.
            if (!int.TryParse((string)GetField(point, "X"), NumberStyles.Integer, CultureInfo.InvariantCulture, out int x) ||
                !int.TryParse((string)GetField(point, "Y"), NumberStyles.Integer, CultureInfo.InvariantCulture, out int y))
                throw new InvalidDataException("座標必須包含整數 X 和 Y。");
            return ConvertLegacy(new LegacyScriptCommand
            {
                Name = (string)GetField(data, "Name"),
                Command = (string)GetField(data, "Command"),
                Point = new Point(x, y),
                LockWindow = (bool?)GetField(data, "LockWindow") ?? false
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

        internal static void Write(string path, ScriptDocument document, bool allowOverwrite = true)
        {
            string temporary = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
            try
            {
                File.WriteAllText(temporary, JsonConvert.SerializeObject(document, Formatting.Indented));
                if (allowOverwrite && File.Exists(path))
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

