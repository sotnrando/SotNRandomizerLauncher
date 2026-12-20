using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;

namespace SotNRandomizerLauncher;

internal static class Platform
{
    public static string EmulatorName => OperatingSystem.IsWindows() ? "EmuHawk.exe" : "EmuHawkMono.sh";
    public static string GeneratorName => OperatingSystem.IsWindows() ? "randomizer.exe" : "randomize";
    public static string Runtime => OperatingSystem.IsWindows() ? "win-x64" : "linux-x64";
    public static string AppName => "SotNRandomizerLauncher" + (OperatingSystem.IsWindows() ? ".exe" : "");

    public static ProcessStartInfo Command(string directory, string program, params string[] args)
    {
        var info = new ProcessStartInfo(program) { UseShellExecute = false, WorkingDirectory = directory, CreateNoWindow = true };
        foreach (string arg in args) info.ArgumentList.Add(arg);
        return info;
    }

    public static ProcessStartInfo Emulator(string directory, params string[] arguments)
    {
        string executable = Path.Combine(directory, EmulatorName);
        if (!File.Exists(executable)) throw new FileNotFoundException($"Missing {executable}. Check your BizHawk installation.");
        // The distribution script sets up Mono's native library path and execs EmuHawk.
        return OperatingSystem.IsWindows() ? Command(directory, executable, arguments)
            : Command(directory, "/bin/sh", [executable, .. arguments]);
    }

    public static ProcessStartInfo Generator(string directory, params string[] arguments)
    {
        string file = Path.Combine(directory, GeneratorName);
        if (!File.Exists(file)) throw new FileNotFoundException($"Missing {file}. Reinstall the randomizer.");
        return OperatingSystem.IsWindows() ? Command(directory, file, arguments)
            : Command(directory, "node", [file, .. arguments]);
    }

    public static ProcessStartInfo WindowsTool(string directory, string name, params string[] args)
    {
        var binary = Path.Combine(directory, name);
        if (!File.Exists(binary)) throw new FileNotFoundException($"Missing {binary}.");
        return OperatingSystem.IsWindows() ? Command(directory, binary, args) : Command(directory, "wine", [binary, .. args]);
    }

    public static string WindowsPath(string path)
    {
        if (OperatingSystem.IsWindows()) return path;
        var info = Command(AppContext.BaseDirectory, "winepath", "-w", Path.GetFullPath(path));
        info.RedirectStandardOutput = true;
        using var process = Process.Start(info);
        string result = process.StandardOutput.ReadToEnd().TrimEnd('\r', '\n');
        process.WaitForExit();
        if (process.ExitCode != 0 || result.Length == 0) throw new IOException($"winepath could not convert {path}.");
        return result;
    }

    public static void OpenUrl(string address)
    {
        if (Uri.TryCreate(address, UriKind.Absolute, out var uri) && uri.Scheme is "https" or "http")
            Open(uri.AbsoluteUri);
    }

    public static void OpenFolder(string path)
    {
        if (Directory.Exists(path)) Open(Path.GetFullPath(path));
    }

    private static void Open(string target)
    {
        try { Process.Start(new ProcessStartInfo(target) { UseShellExecute = true })?.Dispose(); }
        catch (Win32Exception e) { MessageBox.Show(e.Message, "Could not open link or folder"); }
    }

    public static void Notify(string title, string body)
    {
        if (OperatingSystem.IsLinux())
        {
            try { Process.Start(Command(AppContext.BaseDirectory, "notify-send", "-t", "8000", title, body))?.Dispose(); }
            catch (Win32Exception) { /* The launcher also displays the queue banner. */ }
        }
    }

    // libsecret reads the value from stdin. The private ID is never a command argument or a file.
    private static string Secret(string verb, string origin, string id = null)
    {
        var info = Command(AppContext.BaseDirectory, "secret-tool", verb);
        if (verb == "store") info.ArgumentList.Add("--label=SotN matchmaking");
        foreach (var arg in new[] { "application", "SotNRandomizerLauncher", "server", origin }) info.ArgumentList.Add(arg);
        info.RedirectStandardInput = true;
        info.RedirectStandardOutput = true;
        try
        {
            using var process = Process.Start(info);
            if (id != null) process.StandardInput.Write(id);
            process.StandardInput.Close();
            var output = process.StandardOutput.ReadToEndAsync();
            if (!process.WaitForExit(15000))
            {
                process.Kill();
                throw new IOException("Timed out waiting for the desktop keyring.");
            }
            if (process.ExitCode != 0 && verb == "store") throw new IOException("Could not save the racer ID.");
            return output.GetAwaiter().GetResult().TrimEnd('\r', '\n');
        }
        catch (Win32Exception e) { throw new IOException("Install secret-tool to use the desktop keyring.", e); }
    }

    public static string ReadSecret(string origin)
    {
        try { string id = Secret("lookup", origin); return id.Length > 0 ? id : null; }
        catch (IOException) { return null; }
    }

    public static void SaveSecret(string origin, string id)
    {
        if (!string.IsNullOrEmpty(id)) Secret("store", origin, id);
        else if (ReadSecret(origin) != null)
        {
            Secret("clear", origin);
            if (ReadSecret(origin) != null) throw new IOException("Could not clear the stored credential.");
        }
    }
}
