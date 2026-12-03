using Newtonsoft.Json;
using System;
using System.IO;

namespace MapleMacro
{
    public static class JsonFile
    {
        public static T Read<T>(string path)
        {
            if (!Directory.Exists(Path.GetDirectoryName(path)))
                Directory.CreateDirectory(Path.GetDirectoryName(path));

            if (!File.Exists(path))
                using (FileStream fileStream = File.Create(path)) { }

            return JsonConvert.DeserializeObject<T>(File.ReadAllText(path));
        }

        public static void Write(string path, Object value)
        {
            if (!Directory.Exists(Path.GetDirectoryName(path)))
                Directory.CreateDirectory(Path.GetDirectoryName(path));

            if (!File.Exists(path))
                using (FileStream fileStream = File.Create(path)) { }

            string json = JsonConvert.SerializeObject(value, Formatting.Indented);
            File.WriteAllText(path, json);
        }
    }
}
