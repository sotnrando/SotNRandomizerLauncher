using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;

namespace SotNRandomizerLauncher;

internal static class Settings
{
    private static readonly string FileName = Path.Combine(AppContext.BaseDirectory, "user.settings.config");
    private static readonly object Sync = new();
    private static XElement Load() => File.Exists(FileName) ? XElement.Load(FileName) : new XElement("appSettings");

    public static string Read(string key)
    {
        lock (Sync)
            return (string)Load().Elements("add").LastOrDefault(e => (string)e.Attribute("key") == key)?.Attribute("value");
    }

    public static void Write(Dictionary<string, string> changes)
    {
        lock (Sync)
        {
            var settings = Load();
            foreach (var (key, value) in changes)
            {
                settings.Elements("add").Where(e => (string)e.Attribute("key") == key).Remove();
                if (value != null) settings.Add(new XElement("add", new XAttribute("key", key), new XAttribute("value", value)));
            }
            string temp = FileName + "." + Guid.NewGuid().ToString("N");
            try
            {
                settings.Save(temp);
                File.Move(temp, FileName, true);
            }
            finally { File.Delete(temp); }
        }
    }
}
