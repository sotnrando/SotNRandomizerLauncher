using Newtonsoft.Json.Linq;
using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace SotNRandomizerLauncher
{
    // One directory per emulator launch. Only marker files cross the Lua boundary.
    internal sealed class RaceGame : IDisposable
    {
        private const string Vanilla = "ce01203a9df93e001b88ef4c350889c19f11ffba89d20f214bdd8dec0b2d8d7c";
        private readonly string root = Path.Combine(Path.GetTempPath(), "sotn-" + Guid.NewGuid().ToString("N"));
        private readonly string emulator = LauncherClient.GetConfigValue("BizHawkPath");
        private readonly string generator = LauncherClient.GetConfigValue("RandomizerPath");
        private readonly string track = LauncherClient.GetConfigValue("Track1Path");
        private readonly string audio = LauncherClient.GetConfigValue("Track2Path");
        private readonly string cue = LauncherClient.GetConfigValue("CuePath");
        private readonly string script = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "baseFiles", "OnlineRace.lua");
        private Process process;

        public string Digest { get; private set; }
        public bool Exited => process != null && process.HasExited;
        public bool Has(string name) => File.Exists(Path.Combine(root, name));
        public void Gate(string message) => File.WriteAllText(Path.Combine(root, "gate"), message);

        public bool GeneratorInstalled => !string.IsNullOrEmpty(generator) && File.Exists(GeneratorPath);

        public void Validate()
        {
            ValidateGame();
            if (!GeneratorInstalled)
                throw new InvalidOperationException("Open Randomizer in the main launcher to install it before racing.");
        }

        public void ValidateGame()
        {
            if (!File.Exists(track) || !File.Exists(audio) || !File.Exists(cue))
                throw new InvalidOperationException("Select the CUE and both game tracks in Configure.");
            if (string.IsNullOrEmpty(emulator) || !File.Exists(Path.Combine(emulator, Platform.EmulatorName))
                || !File.Exists(Path.Combine(emulator, "config.ini")))
                throw new InvalidOperationException("Complete BizHawk setup in Configure and run the emulator once.");
            if (!File.Exists(script))
                throw new InvalidOperationException("OnlineRace.lua is missing. Restore the launcher's baseFiles folder.");
            var files = File.ReadLines(cue).Select(l => l.Trim())
                .Where(l => l.StartsWith("FILE ", StringComparison.OrdinalIgnoreCase));
            var expected = new[] { track, audio }.Select(f => $"FILE \"{Path.GetFileName(f)}\" BINARY");
            if (!files.SequenceEqual(expected, StringComparer.OrdinalIgnoreCase)
                || !string.Equals(Path.GetDirectoryName(track), Path.GetDirectoryName(cue), StringComparison.OrdinalIgnoreCase)
                || !string.Equals(Path.GetDirectoryName(audio), Path.GetDirectoryName(cue), StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Choose a two-track CUE matching both BIN filenames.");
        }

        private string GeneratorPath => Path.Combine(generator, "Randomizer", Platform.GeneratorName);

        private static string Hash(string file)
        {
            using (var input = File.OpenRead(file))
            using (var sha = SHA256.Create())
                return BitConverter.ToString(sha.ComputeHash(input)).Replace("-", "").ToLowerInvariant();
        }

        private int notice;
        public void Notify(string message)
        {
            // Publish complete messages in order, even when several racers tie.
            if (process == null || Exited) return;
            var temp = Path.Combine(root, "notice.tmp");
            File.WriteAllText(temp, message);
            File.Move(temp, Path.Combine(root, "notice-" + (++notice)));
        }

        // The console owns the script. Closing it would stop timing the race.
        // Only look inside the EmuHawk process we just started.
        private delegate bool WindowCallback(IntPtr window, IntPtr state);
        [DllImport("user32.dll")]
        private static extern bool EnumWindows(WindowCallback callback, IntPtr state);
        [DllImport("user32.dll")]
        private static extern uint GetWindowThreadProcessId(IntPtr window, out uint processId);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern int GetWindowText(IntPtr window, StringBuilder text, int length);
        [DllImport("user32.dll")]
        private static extern bool IsWindowVisible(IntPtr window);
        [DllImport("user32.dll")]
        private static extern bool ShowWindowAsync(IntPtr window, int command);

        private void HideLuaConsole(CancellationToken cancel)
        {
            var elapsed = Stopwatch.StartNew();
            uint pid = (uint)process.Id;
            var title = new StringBuilder(512);
            bool hidden = false;
            WindowCallback visit = (handle, state) =>
            {
                uint owner;
                GetWindowThreadProcessId(handle, out owner);
                if (owner != pid || !IsWindowVisible(handle)) return true;
                GetWindowText(handle, title, title.Capacity);
                if (title.ToString().IndexOf("Lua Console", StringComparison.OrdinalIgnoreCase) < 0) return true;
                hidden = ShowWindowAsync(handle, 0); // SW_HIDE
                return !hidden;
            };
            var connected = new Stopwatch();
            while (!hidden && !cancel.IsCancellationRequested && !process.HasExited && elapsed.Elapsed.TotalSeconds < 15)
            {
                EnumWindows(visit, IntPtr.Zero);
                if (hidden || connected.ElapsedMilliseconds > 750) break;
                if (!connected.IsRunning && Has("connected")) connected.Start();
                Thread.Sleep(25);
            }
        }

        public void Launch(RaceFormat format, string seed, CancellationToken cancel)
        {
            Directory.CreateDirectory(root);
            Validate();
            if (Hash(track) != Vanilla) throw new InvalidDataException("Select the clean US Track 1 in Configure.");
            var preset = format.Safe ? "safe" : "vanilla";
            if (!Regex.IsMatch(seed, @"\A[0-9a-f]{16}\z")) throw new InvalidDataException("Invalid match seed.");
            var output = Path.Combine(root, Path.GetFileName(track));
            File.Copy(audio, Path.Combine(root, Path.GetFileName(audio)));
            var rom = Path.Combine(root, Path.GetFileName(cue));
            DiscPatch.CopyCue(cue, rom, track, audio);
            cancel.ThrowIfCancellationRequested();
            using (var gen = Process.Start(Platform.Generator(Path.GetDirectoryName(GeneratorPath),
                "-p", preset, "-s", seed, "-i", track, "-o", output)))
            {
                var elapsed = Stopwatch.StartNew();
                while (!gen.WaitForExit(200))
                {
                    if (!cancel.IsCancellationRequested && elapsed.Elapsed < TimeSpan.FromMinutes(5)) continue;
                    gen.Kill(true);
                    gen.WaitForExit();
                    cancel.ThrowIfCancellationRequested();
                    throw new TimeoutException("Seed generation timed out.");
                }
                if (gen.ExitCode != 0 || !File.Exists(output) || new FileInfo(output).Length != new FileInfo(track).Length)
                    throw new InvalidDataException($"{preset} generation failed. Check the randomizer installation.");
            }
            Digest = Hash(output);
            if (Digest == Vanilla) throw new InvalidDataException("The randomizer returned an unchanged image.");
            if (!format.Safe)
            {
                // Verify the randomizer's patchClearGame before racing with a fresh memory card.
                using (var image = File.OpenRead(output))
                {
                    image.Position = 0x4397122;
                    if (image.ReadByte() != 0x22)
                        throw new InvalidDataException("Update the randomizer for Vanilla with cutscene skips.");
                }
            }

            var config = JObject.Parse(File.ReadAllText(Path.Combine(emulator, "config.ini")));
            foreach (var name in new[] { "RecentRoms", "RecentLua", "RecentLuaSession" })
                if (config[name] != null) config[name]["AutoLoad"] = false;
            config["StartPaused"] = config["SingleInstanceMode"] = config["AutoLoadLastSaveSlot"] = false;
            config["RunInBackground"] = true;
            config["DisplayMessages"] = config["StackOSDMessages"] = true;
            var console = config["CommonToolSettings"]?["BizHawk.Client.EmuHawk.LuaConsole"];
            if (console != null) console["TopMost"] = false;
            config["SpeedPercent"] = 100;
            config["Unthrottled"] = false;
            config["ClockThrottle"] = true;
            config["RAAutostart"] = false;
            config["RAToken"] = "";
            foreach (var path in config["PathEntries"]["Paths"].Where(p => (string)p["System"] == "PSX"))
                if ((string)path["Type"] == "Save RAM") path["Path"] = root;
            var settings = Path.Combine(root, "config.ini");
            File.WriteAllText(settings, config.ToString());
            var start = Platform.Emulator(emulator, $"--config={settings}", $"--lua={script}", rom);
            start.EnvironmentVariables["SOTN_RACE_DIR"] = root;
            start.EnvironmentVariables["SOTN_RACE_MODE"] = format.FirstBoss ? "prologue" : "bizhawk";
            cancel.ThrowIfCancellationRequested();
            process = Process.Start(start);
            if (OperatingSystem.IsWindows()) HideLuaConsole(cancel);
        }

        public void Dispose()
        {
            if (!Directory.Exists(root)) return;
            try { File.WriteAllText(Path.Combine(root, "stop"), "stop"); }
            catch (IOException) { }
            if (process != null && !process.HasExited)
            {
                process.Exited += (s, e) => Cleanup();
                process.EnableRaisingEvents = true;
            }
            else Cleanup();
        }

        private void Cleanup()
        {
            process?.Dispose();
            try
            {
                foreach (var file in Directory.GetFiles(root)) File.Delete(file);
                Directory.Delete(root);
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }
    }
}
