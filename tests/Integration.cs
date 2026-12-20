using System.Diagnostics;
using System.Security.Cryptography;
using Newtonsoft.Json.Linq;
using SotNRandomizerLauncher;

internal static class Integration
{
    private static readonly string Root = AppContext.BaseDirectory;
    private static void Check(bool condition, string name)
    {
        if (!condition) throw new Exception(name);
        Console.WriteLine("OK " + name);
    }

    public static void Run(string[] args)
    {
        var work = Path.Combine(Root, "test paths & spaces");
        Directory.CreateDirectory(work);
        string bin = Path.Combine(work, "test.bin"), ppf = Path.Combine(work, "test.ppf");
        byte[] data = new byte[2352 * 40];
        for (int j = 0; j < data.Length; j += 2352)
        {
            data.AsSpan(j + 1, 10).Fill(255);
            data[j + 15] = 2;
        }
        File.WriteAllBytes(bin, data);
        using (var patch = new BinaryWriter(File.Create(ppf)))
        {
            patch.Write("PPF30"u8);
            patch.Write((byte)2);
            patch.Write(new byte[54]);
            patch.Write(16L * 2352 + 32);
            patch.Write((byte)5);
            patch.Write("Hello"u8);
        }
        DiscPatch.Apply(bin, ppf);
        // Reference output produced by applyppf3_vc.exe + error_recalc.exe.
        string hash = Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(bin)));
        Check(hash == "B78CA397F5C346004DF4C598C8A1F580DAB5E168D10D2E68FEC0125AFD9969CC", "PPF and ECC/EDC " + hash);
        // The original disc also has unpatched XA Form 2 sectors with missing EDC.
        data[17 * 2352 + 18] = data[17 * 2352 + 22] = 0x20;
        File.WriteAllBytes(bin, data);
        DiscPatch.Apply(bin, ppf);
        Check(BitConverter.ToUInt32(File.ReadAllBytes(bin), 18 * 2352 - 4) != 0, "unpatched Form 2 EDC");
        File.WriteAllBytes(ppf, "PPF30"u8.ToArray());
        try { DiscPatch.Apply(bin, ppf); throw new Exception("Truncated PPF accepted"); }
        catch (EndOfStreamException) { Console.WriteLine("OK truncated PPF"); }

        var fixture = Path.Combine(work, "fixture");
        string tools = Path.Combine(fixture, "ExternalTools", "SotnRandoTools", "dll");
        Directory.CreateDirectory(tools);
        File.WriteAllText(Path.Combine(tools, "fixture.dll"), "dependency");
        LauncherClient.InstallMonoDependencies(fixture);
        Check(File.Exists(Path.Combine(fixture, "ExternalTools", "fixture.dll"))
            && File.Exists(Path.Combine(fixture, "dll", "fixture.dll")), "Mono dependency lookup paths");
        var options = new RandomizerOptions { Preset = "safe", Seed = "seed with spaces", PpfFilePath = ppf,
            RelicExtension = "", ItemStats = CheckState.Checked, EnemyDrops = CheckState.Unchecked };
        var cli = options.GenerateArguments();
        Check(cli.Contains(ppf) && cli.Contains(options.Seed) && cli.Any(a => a.Contains("~d") && a.Contains('s')), "generator arguments");
        var area = new AreaRandoOptions { RandomStartingPoint = true, DisableFlash = true }.GenerateArguments(bin);
        Check(area.Contains("-sprando") && area.Contains("-flashdisable") && area.Contains(bin), "area randomization arguments");

        if (args is ["--game", var files, var generator, .. var plugins])
        {
            Game(Path.GetFullPath(files), Path.GetFullPath(generator), plugins.SingleOrDefault(), work);
            return;
        }
        if (OperatingSystem.IsWindows()) CheckBridge();
        if (args is ["--archives", var linux, var rando])
        {
            Releases.Extract(linux, work, "BizHawk");
            Releases.Extract(rando, work, "RandoTools");
            LauncherClient.InstallMonoDependencies(work);
            Check(File.Exists(Path.Combine(work, "EmuHawkMono.sh")) && File.Exists(Path.Combine(work, "dll", "shock.wbx.zst"))
                && File.Exists(Path.Combine(work, "dll", "SotnApi.dll"))
                && File.Exists(Path.Combine(work, "ExternalTools", "SotnRandoTools.dll")), "Linux distribution layout");
        }
        if (args is ["--emulator", var emulator]) Emulator(Path.GetFullPath(emulator), work);
    }

    // Optional local test. Use an isolated emulator copy under the test output.
    private static void Game(string files, string generator, string toolsZip, string work)
    {
        string emulator = Path.Combine(Root, "Test BizHawk");
        string track = Directory.GetFiles(files, "*Track 1*.bin").Single();
        string cue = Directory.GetFiles(files, "*.cue").Single();
        string bios = Directory.GetFiles(files).Single(f => new FileInfo(f).Length == 524288);
        LauncherClient.SetAppConfig(new Dictionary<string, string>
        {
            ["Track1Path"] = track, ["Track2Path"] = Directory.GetFiles(files, "*Track 2*.bin").Single(),
            ["CuePath"] = cue, ["BiosPath"] = bios, ["BizHawkPath"] = emulator,
            ["BizHawkVersion"] = "2.10", ["RandomizerPath"] = Directory.GetParent(generator).FullName
        });
        LauncherClient.DeleteAppConfig("BizHawkConfigVersion");
        LauncherClient.ApplyBizHawkSettings(emulator);
        using (var race = new RaceGame()) race.Validate();
        LauncherClient.UpdateBizhawkConfig();
        if (toolsZip != null) Releases.Extract(toolsZip, emulator, "RandoTools");
        if (OperatingSystem.IsLinux()) LauncherClient.InstallMonoDependencies(emulator);
        string patch = Path.Combine(work, "safe.ppf");
        File.Delete(patch);
        using var gen = Process.Start(Platform.Generator(generator, "-p", "safe", "-s", "migrationtest", "-o", patch));
        Check(gen.WaitForExit(90000) && gen.ExitCode == 0 && File.Exists(patch), "Safe patch generated");
        Check(LauncherClient.RandomizeGame(patch, new frmMain(false, true)), "randomize with launcher");
        var image = Path.Combine(Root, "files", "randomized", Path.GetFileName(cue));
        string config = Path.Combine(emulator, "config.ini");
        var settings = JObject.Parse(File.ReadAllText(config));
        settings["SoundEnabled"] = settings["StartPaused"] = false;
        settings["RecentLua"]["AutoLoad"] = false;
        settings["RunInBackground"] = settings["Unthrottled"] = true;
        File.WriteAllText(config, settings.ToString());
        string script = Path.Combine(work, "game.lua");
        foreach (var name in new[] { "connected", "progress", "commands", "frame.png" }) File.Delete(Path.Combine(work, name));
        File.WriteAllText(Path.Combine(work, "stop"), "stop");
        File.WriteAllText(script, """
            local root = os.getenv("SOTN_RACE_DIR") .. "/"
            local function log(s)
                local f = assert(io.open(root .. "progress", "a"))
                f:write(s .. "\n")
                f:close()
            end
            log(emu.getsystemid())
            dofile(os.getenv("SOTN_LUA") .. "/OnlineRace.lua")
            log("race")
            local advance = emu.frameadvance
            emu.frameadvance = function()
                advance()
                if emu.framecount() % 120 == 0 then log(tostring(emu.framecount())) end
                if emu.framecount() >= 1200 then
                    client.screenshot(root .. "frame.png")
                    log("done")
                    client.exit()
                end
            end
            dofile(os.getenv("SOTN_LUA") .. "/PSX-Autosplitter.lua")
            """);
        var info = Platform.Emulator(emulator, "--lua=" + script, image);
        if (toolsZip != null) info.ArgumentList.Insert(OperatingSystem.IsWindows() ? 0 : 1, "--open-ext-tool-dll=SotnRandoTools");
        info.Environment["SOTN_RACE_DIR"] = work;
        string testPipe = "test-" + Guid.NewGuid().ToString("N");
        using var timer = OperatingSystem.IsWindows() ? new System.IO.Pipes.NamedPipeServerStream(
            testPipe, System.IO.Pipes.PipeDirection.InOut, 1, System.IO.Pipes.PipeTransmissionMode.Byte,
            System.IO.Pipes.PipeOptions.Asynchronous) : null;
        var connected = timer?.WaitForConnectionAsync();
        info.Environment["SOTN_SPLITS"] = timer == null ? Path.Combine(work, "commands") : "//./pipe/" + testPipe;
        info.Environment["SOTN_LUA"] = Path.Combine(Root, "baseFiles");
        info.WindowStyle = ProcessWindowStyle.Hidden;
        using var process = Process.Start(info);
        if (!process.WaitForExit(90000))
        {
            Console.WriteLine("Last window " + process.MainWindowTitle);
            process.Kill(true);
            throw new TimeoutException("Check the test firmware, core, external tool and Lua console.");
        }
        if (timer != null)
        {
            Check(connected.Wait(2000), "BizHawk Lua connects to the Windows pipe");
            using var input = new StreamReader(timer);
            File.WriteAllText(Path.Combine(work, "commands"), input.ReadToEnd());
        }
        Check(File.Exists(Path.Combine(work, "connected")) && File.ReadAllText(Path.Combine(work, "progress")).Contains("done")
            && File.ReadAllText(Path.Combine(work, "commands")).Contains("reset"), "PSX boot, race Lua and autosplitter");
    }

    private static void CheckBridge()
    {
        var name = "test-" + Guid.NewGuid().ToString("N");
        using var pipe = new System.IO.Pipes.NamedPipeServerStream(name, System.IO.Pipes.PipeDirection.InOut, 1,
            System.IO.Pipes.PipeTransmissionMode.Byte, System.IO.Pipes.PipeOptions.Asynchronous);
        var info = Platform.WindowsTool(Root, "LiveSplitBridge.exe", name);
        info.RedirectStandardInput = true;
        using var helper = Process.Start(info);
        pipe.WaitForConnectionAsync(new CancellationTokenSource(TimeSpan.FromSeconds(10)).Token).GetAwaiter().GetResult();
        helper.StandardInput.WriteLine("reset\nstarttimer\nsplit");
        helper.StandardInput.Close();
        using var reader = new StreamReader(pipe);
        var output = reader.ReadToEndAsync();
        Check(helper.WaitForExit(10000) && helper.ExitCode == 0, "bridge exits");
        Check(output.GetAwaiter().GetResult() == "reset\r\nstarttimer\r\nsplit\r\n", "LiveSplit pipe protocol");
    }

    private static void Emulator(string directory, string work)
    {
        // An original NROM test cartridge. The processor loops at the reset vector.
        var rom = new byte[16 + 16384 + 8192];
        "NES"u8.CopyTo(rom);
        rom[3] = 26;
        rom[4] = rom[5] = 1;
        rom[16] = 0x4c;
        rom[18] = rom[16 + 0x3ffd] = 0x80;
        string image = Path.Combine(work, "lua test.nes"), script = Path.Combine(work, "lua test.lua");
        string config = Path.Combine(work, "config.ini"), marker = Path.Combine(work, "connected");
        File.Delete(marker);
        File.WriteAllBytes(image, rom);
        var settings = JObject.Parse(File.ReadAllText(Path.Combine(Root, "baseFiles", "config.ini")));
        settings["FirstBoot"] = settings["SoundEnabled"] = settings["StartPaused"] = false;
        settings["RecentRoms"]["AutoLoad"] = settings["RecentLua"]["AutoLoad"] = false;
        settings["RunInBackground"] = true;
        settings["LastWrittenFrom"] = "2.10";
        settings["CommonToolSettings"] = settings["CustomToolSettings"] = new JObject();
        settings.Remove("HostInputMethod");
        settings.Remove("SoundOutputMethod");
        settings.Remove("DispMethod");
        File.WriteAllText(config, settings.ToString());
        File.WriteAllText(script, """
            for i=1,10 do emu.frameadvance() end
            local f = assert(io.open(os.getenv("SOTN_RACE_DIR") .. "/connected", "w"))
            f:write(emu.getsystemid())
            f:close()
            client.exit()
            """);
        var info = Platform.Emulator(directory, "--config=" + config, "--lua=" + script, image);
        info.Environment["SOTN_RACE_DIR"] = work;
        info.WindowStyle = ProcessWindowStyle.Hidden;
        using var process = Process.Start(info);
        if (!process.WaitForExit(45000))
        {
            process.Kill(true);
            throw new TimeoutException("EmuHawk did not finish the Lua smoke test.");
        }
        Check(File.Exists(marker) && File.ReadAllText(marker) == "NES", "BizHawk boot, frame advance and Lua marker");
    }
}
