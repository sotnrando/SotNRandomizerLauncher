using Newtonsoft.Json.Linq;
using System;
using System.Collections.Concurrent;
using System.Formats.Tar;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net.Http;

namespace SotNRandomizerLauncher;

internal static class Releases
{
    public const string Launcher = "sotnrando/SotNRandomizerLauncher";
    public const string Generator = "sotnrando/CompiledRandomizer";
    public const string Tools = "sotnrando/SotnRandoTools";
    public const string Emulator = "TASEmulators/BizHawk";
    public const string Timer = "LiveSplit/LiveSplit";
    public static string LauncherAsset => $"SotNRandomizerLauncher-{Platform.Runtime}.zip";

    private static readonly HttpClient Client = new() { Timeout = TimeSpan.FromSeconds(12) };
    private static readonly ConcurrentDictionary<string, JObject> Cache = new();

    static Releases() => Client.DefaultRequestHeaders.UserAgent.ParseAdd("SotNRandomizerLauncher");

    public static JObject Get(string project)
    {
        // Both bundled PSX cores and the supplied configuration target 2.10.
        string release = project == Emulator ? "tags/2.10" : "latest";
        return Cache.GetOrAdd(project, key => JObject.Parse(
            Client.GetStringAsync($"https://api.github.com/repos/{key}/releases/{release}").GetAwaiter().GetResult()));
    }

    public static string Version(string project) => (string)Get(project)["tag_name"];

    public static string Asset(string project, string prefix)
    {
        string extension = project == Emulator && OperatingSystem.IsLinux() ? ".tar.gz" : ".zip";
        var match = Get(project)["assets"].FirstOrDefault(a =>
        {
            var name = (string)a["name"];
            return name.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)
                && name.EndsWith(extension, StringComparison.OrdinalIgnoreCase)
                && (project != Emulator || name.Contains(Platform.Runtime, StringComparison.OrdinalIgnoreCase));
        });
        return (string)match?["browser_download_url"];
    }

    public static void Extract(string archive, string destination, string app)
    {
        Directory.CreateDirectory(destination);
        if (app == "BizHawk" && archive.EndsWith(".tar.gz", StringComparison.OrdinalIgnoreCase))
        {
            using var stream = new GZipStream(File.OpenRead(archive), CompressionMode.Decompress);
            TarFile.ExtractToDirectory(stream, destination, true);
            var script = Path.Combine(destination, "EmuHawkMono.sh");
            if (OperatingSystem.IsLinux()) File.SetUnixFileMode(script, File.GetUnixFileMode(script) | UnixFileMode.UserExecute);
        }
        else ExtractZip(archive, destination);
    }

    public static void ExtractZip(string archive, string destination)
    {
        // Some Windows-authored ZIPs contain literal backslashes even on Unix.
        string root = Path.TrimEndingDirectorySeparator(Path.GetFullPath(destination)) + Path.DirectorySeparatorChar;
        Directory.CreateDirectory(root);
        using var zip = ZipFile.OpenRead(archive);
        foreach (var entry in zip.Entries)
        {
            string name = entry.FullName.Replace('\\', '/');
            string path = Path.GetFullPath(Path.Combine(root, name));
            if (!path.StartsWith(root, StringComparison.Ordinal)) throw new InvalidDataException("Invalid archive path.");
            if (name.EndsWith('/')) Directory.CreateDirectory(path);
            else
            {
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                entry.ExtractToFile(path, true);
            }
        }
    }
}
