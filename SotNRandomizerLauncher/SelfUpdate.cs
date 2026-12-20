using System;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;

namespace SotNRandomizerLauncher;

// Run the downloaded Avalonia app from a sibling folder so Windows can
// release the old apphost, runtime and native libraries before replacement.
internal static class SelfUpdate
{
    public static async Task Start()
    {
        string staging = Path.Combine(AppContext.BaseDirectory, ".update-" + Guid.NewGuid().ToString("N"));
        string archive = staging + ".zip";
        var progress = new frmDownload();
        progress.Show(Dialogs.Owner);
        try
        {
            await Task.Run(() =>
            {
                progress.UpdateDownload(5, "Downloading Launcher...");
                LauncherClient.DownloadFile(Releases.Asset(Releases.Launcher, Releases.LauncherAsset), archive);
                progress.UpdateDownload(60, "Installing Launcher...");
                Releases.ExtractZip(archive, staging);
                string exe = Path.Combine(staging, Platform.AppName);
                if (OperatingSystem.IsLinux()) File.SetUnixFileMode(exe, File.GetUnixFileMode(exe) | UnixFileMode.UserExecute);
                Process.Start(Platform.Command(staging, exe, "--apply-update", Environment.ProcessId.ToString()))?.Dispose();
            });
            Dialogs.Exit();
        }
        finally
        {
            File.Delete(archive);
            if (!progress.IsDisposed) progress.Close();
        }
    }

    public static Window Apply(int pid)
    {
        var progress = new frmDownload();
        progress.Opened += async (_, _) =>
        {
            try
            {
                await Task.Run(() =>
                {
                    var source = new DirectoryInfo(AppContext.BaseDirectory);
                    if (!source.Name.StartsWith(".update-") || !Guid.TryParseExact(source.Name[8..], "N", out _))
                        throw new InvalidOperationException("Invalid update folder.");
                    string target = source.Parent.FullName;
                    string app = Path.Combine(target, Platform.AppName);
                    if (!File.Exists(app)) throw new FileNotFoundException(app);
                    try
                    {
                        using var parent = Process.GetProcessById(pid);
                        if (!parent.WaitForExit(30000)) throw new IOException("Close the launcher before updating.");
                    }
                    catch (ArgumentException) { /* Previous process already exited. */ }
                    progress.UpdateDownload(80, "Installing Launcher...");
                    foreach (string file in Directory.EnumerateFiles(source.FullName, "*", SearchOption.AllDirectories))
                    {
                        string relative = Path.GetRelativePath(source.FullName, file);
                        string first = relative.Split(Path.DirectorySeparatorChar)[0];
                        if (first is "apps" or "files" or "user.settings.config") continue;
                        string output = Path.Combine(target, relative);
                        Directory.CreateDirectory(Path.GetDirectoryName(output));
                        File.Copy(file, output, true);
                    }
                    Process.Start(Platform.Command(target, app, "--updated", source.Name, Environment.ProcessId.ToString()))?.Dispose();
                });
            }
            catch (Exception error) { MessageBox.Show(error.Message, "Launcher update failed"); }
            finally { progress.Close(); }
        };
        return progress;
    }

    public static void Cleanup(string folder, int pid)
    {
        if (!folder.StartsWith(".update-") || !Guid.TryParseExact(folder[8..], "N", out _)) return;
        try
        {
            try
            {
                using var process = Process.GetProcessById(pid);
                if (!process.WaitForExit(10000)) return;
            }
            catch (ArgumentException) { }
            Directory.Delete(Path.Combine(AppContext.BaseDirectory, folder), true);
        }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
    }
}
