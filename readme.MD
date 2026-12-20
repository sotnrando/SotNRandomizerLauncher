# Symphony of the Night Randomizer Launcher

The Avalonia launcher runs on Windows x64 and Linux x64. It manages BizHawk, SotnRandoTools, LiveSplit and the randomizer. Download the portable ZIP for your system from [releases](https://github.com/sotnrando/SotNRandomizerLauncher/releases) when available, or build it below.

![](https://i.imgur.com/FiHEuHz.png)

## Features

- **[Matchmaking](ONLINE-RACES.md)**: Sign in to SotNAPI, queue here or from BizHawk, and race Safe or Any% with a synchronized start and automatic finish.

- **Automatic Updates**: Let the launcher handle Rando Tools, LiveSplit and BizHawk for you. As soon as a new update for these tools is available, the Launcher will allow you to update them.
- **PPF Patcher**: Just choose your seed file (PPF), press Play and you're playing the randomizer. No configuration required!
- **Default Settings**: No need to setup the Autosplitter or the emulator. Everything comes configured. You don't even have to select the ROM!
- **Randomizer**: Generate your own seeds from any of the presets that have been developed by our community. Generate your PPF, patch it into the game, and play!
- **News Feed**: Keep up with the latest community news, like the Next Event and the current Seed of the Week. Wanna know more about the community? [Join us at the Long Library Discord!](https://discord.gg/7c22uzVgFE "Join us at the Long Library Discord!")

## Setup

Extract the whole `SotNRandomizerLauncher-win-x64.zip` or `SotNRandomizerLauncher-linux-x64.zip` to a writable folder. The launcher includes its .NET runtime. Keep one installation per operating system. For a Windows upgrade, back up the configured folder and extract the new files over it at the same path. Keep `apps`, `files` and `user.settings.config`. Settings contain absolute paths.

Have an internet connection for setup, your PlayStation BIOS and your clean US two-track disc ready. In Configure, select the BIOS, CUE and both BIN files. Keep the tracks together with the CUE. Open Randomizer to install the generator. Managed installations use BizHawk 2.10 for compatibility with the supplied fast and classic PSX cores. On first use BizHawk may ask you to confirm that you trust SotnRandoTools.

### Windows

Install the [BizHawk prerequisites](https://github.com/TASEmulators/BizHawk-Prereqs) and run `SotNRandomizerLauncher.exe`. LiveSplit and the area tools run directly on Windows.

### Linux

Use an x86-64 desktop with X11 or XWayland. Install [BizHawk's Mono dependencies](https://github.com/TASEmulators/BizHawk#linux) and a current Node.js LTS with `node` on PATH. For example, on Ubuntu with Node.js already installed, run

```sh
sudo apt install mono-complete libopenal1 liblua5.4-0 libsdl2-2.0-0 lsb-release libfontconfig1 libx11-6 libice6 libsm6 libgl1 libnotify-bin libsecret-tools
chmod +x ./SotNRandomizerLauncher
./SotNRandomizerLauncher
```

- BizHawk starts through `EmuHawkMono.sh`. Managed setup installs [SotnRandoTools dependencies](https://github.com/sotnrando/SotnRandoTools#installation-linux) for Mono. For imported installations select the folder containing the script and manage your own plugins and Lua configuration.
- Seed generation uses Node.js. The launcher handles PPF patching and disc error correction directly.
- LiveSplit, its pipe bridge, Area Randomizer and the map tracker are Windows programs. For these features install Wine with 32-bit support, `wine` and `winepath` on PATH, and a working .NET Framework 4.8 environment in the same Wine prefix. Launch from that environment. If you only need BizHawk, disable LiveSplit in Configure. The managed autosplitter forwards its Lua commands to LiveSplit via the bridge.
- Desktop alerts use `notify-send`. Remembering a racer ID needs `secret-tool` and an unlocked Secret Service keyring. Use `./SotNRandomizerLauncher --online` to open matchmaking.

## Building and testing

Use the .NET 11 SDK. Run `dotnet build SotNRandomizerLauncher.sln` for development. For a self-contained release run `build-launcher.cmd` on Windows or `sh build-launcher.sh` on Linux. Run `python package.py win-x64` or `python3 package.py linux-x64` to create the portable ZIP under `artifacts`.

```sh
dotnet run --project tests/Launcher.Tests.csproj
lua5.4 tests/online_race.lua
lua5.4 tests/autosplitter.lua
```

The headless tests render the launcher windows and check the patcher, generator arguments, lobby and settings. On Windows they also exercise the LiveSplit bridge. Use `dotnet run --project tests/Launcher.Tests.csproj -- --emulator /path/to/isolated/BizHawk` to boot a synthetic test cartridge and check Lua. Linux CI runs this under Xvfb.

For an optional local PSX test, place a disposable BizHawk 2.10 installation under `tests/bin/Debug/net11.0/Test BizHawk`. Run `dotnet run --project tests/Launcher.Tests.csproj -- --game <disc-folder> <generator-folder> [tools-zip]`. The disc folder should contain one CUE, the US Track 1 and Track 2 BIN files and one 512 KiB BIOS. Use the folder containing `randomizer.exe` or `randomize` as the generator folder. The test replaces the test emulator's settings, boots a randomized copy and runs both Lua scripts. Game files and test output stay local.

## FAQ / Common Issues

- My computer/browser says it's not a trusted file. Is this a virus?

No. There're two reasons why your computer thinks that: one, the Launcher has been recently released and is not yet trusted by all systems, and two, the Launcher interacts with files on your computer to generate the random preset, which falsely flags it as an untrusted application. The code within the Launcher is here, publicly available, so you can see there's no viruses in sight. If you get the SmartScreen message ("Windows protected your PC"), just press "More info", then the "Run" button will appear.

- Where can I get a PPF file to use with the Launcher?

Within the Long Library Discord we have a friendly bot called the TinManBot. You can ask it to generate a seed using the `/generate` command. But this does not include all presets. You can find a generator for the rest of the presets online at [sotn.io](https://sotn.io/ "sotn.io"). Some presets are only available with the TinManBot, and others are only available within sotn.io. You can find more info on the randomizer at [SymphonyRando](https://www.symphonyrando.fun/ "SymphonyRando").

- Can I change the settings within LiveSplit/BizHawk?

Yes! Once the Launcher finished installing, the tools are up to you. You can change any settings you want within the different tools, so you can customize the experience to your own preferences.

- I already play the randomizer and have customized many options within my BizHawk/LiveSplit. Can I keep them?

Yes! For experienced players you can choose to import your current installation of BizHawk and LiveSplit and use them instead of the ones provided by the Launcher. The only important thing here is that using your own install will disable Automatic Updates, to ensure the Launcher doesn't mess with your important settings. You can find the randomized seed within the Launcher folder at `files/randomized`.

- I have an issue / I don't understand one of the Launcher's features. How can I get any help?

You can upload your issue or question through [GitHub Issues](https://github.com/LuciaRolon/SotNRandomizerLauncher/issues "GitHub Issues"). I'll try to answer it as soon as possible. You can also ask within the #randomizer channel at the Long Library Discord. We have an active community open to help any new players with all Randomizer-related stuff.

- Does the Launcher include the game?

No. Distributing the game is not allowed. Please, don't ask for it through issues or the Long Library Discord. You can probably find it online. The Launcher will tell you what is needed to play during setup.

## External Tools Used in this Project
- [BizHawk](https://github.com/TASEmulators/BizHawk) - Emulator used to run the game.
- [LiveSplit](https://github.com/LiveSplit/LiveSplit) - Time tracker to measure your best times.
- [SotN-Randomizer](https://github.com/eldri7ch2/SotN-Randomizer-Adv). Compiled with [nexe](https://github.com/nexe/nexe) at the [CompiledRandomizer](https://github.com/LuciaRolon/CompiledRandomizer) project. - Used to generate seeds in the Randomizer section.
- [Area Randomizer Tool](https://github.com/MottZilla/Sotn_AR) - Allows you to randomize red doors.
- [Area Randomizer Map Tracker](https://github.com/MottZilla/SOTN_AR_MAPPER) - Allows you to have a map helper to track Area Rando doors.
- [Bounty Hunter Tool](https://github.com/MottZilla/BountyHunterTool) - Used to generate the cards for Bounty Hunter seeds.
- [SotN Rando Tools](https://github.com/TalicZealot/SotnRandoTools) - Adds a tracker for your current randomizer progress in-game, along with other features.
- [NymaFast Core](https://github.com/MottZilla/SOTN_NymaFastCore) - Adds more memory and faster load times to the emulator.
- [Inno Setup](https://jrsoftware.org/isinfo.php) - Used to build the Installer
