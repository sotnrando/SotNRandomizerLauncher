using System;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;

namespace SotNRandomizerLauncher;

internal sealed class AutoSplitter : IDisposable
{
    private readonly string file = Path.Combine(Path.GetTempPath(), $"sotn-{Guid.NewGuid():N}.commands");
    private readonly Process bridge;

    public AutoSplitter(ProcessStartInfo emulator)
    {
        var info = Platform.WindowsTool(AppContext.BaseDirectory, "LiveSplitBridge.exe");
        info.RedirectStandardInput = true;
        using (File.Open(file, FileMode.CreateNew, FileAccess.Write, FileShare.ReadWrite)) { }
        emulator.Environment["SOTN_SPLITS"] = file;
        try { bridge = Process.Start(info); }
        catch { File.Delete(file); throw; }
    }

    public async Task Forward(Process emulator)
    {
        using var stream = File.Open(file, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        using var reader = new StreamReader(stream);
        while (!emulator.HasExited)
        {
            if (bridge.HasExited) throw new IOException("Cannot connect to LiveSplit. Check Wine and the LiveSplit named pipe.");
            string command;
            while ((command = await reader.ReadLineAsync()) != null)
                await bridge.StandardInput.WriteLineAsync(command);
            await Task.Delay(15);
        }
    }

    public void Dispose()
    {
        try
        {
            if (!bridge.HasExited)
            {
                bridge.StandardInput.Close();
                if (!bridge.WaitForExit(500)) bridge.Kill();
            }
        }
        finally { bridge.Dispose(); File.Delete(file); }
    }
}
