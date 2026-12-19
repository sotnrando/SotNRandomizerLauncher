# Online races

Choose **Matchmaking** under **Community and Tools** in the launcher or run `SotNRandomizerLauncher.exe --online` to go straight to sign-in. A private racer ID is the login credential. Save it when creating an account. Never share the ID in a stream or screenshot.

## Connect to the hosted ladder

Hosts can follow the adjacent SotNAPI checkout's `docs/hosting.md` and run `configure-online.cmd` once Render is live. If the organizer gave you `SotN-Online.zip`, close the launcher and extract the update into a backup copy of your configured installation beside the existing launcher executable. Run **Play Online.cmd**. The bundled public address in `baseFiles\matchmaking-server.txt` takes priority over the last successful HTTPS address. Without either, the panel defaults to the local server. You can also enter an HTTPS root yourself. Check the organizer's address before entering your ID.

Opening Matchmaking automatically wakes the server. Allow about a minute after inactivity. Create a new account on the hosted ladder. Local test IDs only work on their original database. Select **Stay signed in on this PC** before signing in or registering to remember one hosted account. Windows protects the saved ID for the current Windows user and server in `%LOCALAPPDATA%\SotNRandomizerLauncher\racer.dat`. **Sign out** removes the saved ID. Keep your own private backup. Avoid saved sign-in on shared PCs.

After sign-in, **Your season** shows your current and peak Elo, tier, position, points, ranked races, level and XP. **Season standings** opens a separate table with a category selector, Elo and season points sorting, your latest rating change and the season end date. Your row is highlighted. Choose **My position** to jump to it from another page. The first five scored races in each category are placements. Each ranked finish earns ten season points. Hosted results count once approved. **Refresh standings** updates the summary and top seven. Choose **Back to launcher** between races to return to the main tools without signing out.

## Join a waiting player

Keep the launcher open, even minimized. When a player searches on your matchmaking server, a Windows notification and a banner at the top of the launcher show the race type. Click the notification to return to the launcher. Choose a race type if several are waiting, then **Join queue** to search under the same rules. The usual rating windows still apply. If signed out, **Sign in to race** selects the rules for you. Sign in or create a racer, then choose **Join queue**.

The launcher checks every eight seconds while idle. It checks the configured server on startup and restores a saved sign-in if available. Counts are anonymous. The banner also works if Windows silences notifications. If you host your own server, update it to support `GET /new/racing/queue`. Earlier servers still support ordinary matchmaking.

## Ranked First Dracula

Select **First Dracula** in the rules dropdown on both launchers and choose **Find rival**. This automatically clears the local debug checkbox. Start a fresh game as Richter, then defeat both forms of the opening boss. The game records the win and the launcher submits your time. This uses the original US image, a separate queue and independent Elo. Safe and Any% still end at final Dracula. If the server needs updating, sign in again after the host deploys it.

Online sessions hide their own Lua console automatically. It can appear briefly while BizHawk starts. Check **Show Lua console** before queuing only when troubleshooting. Closing that console interrupts race detection. No other BizHawk sessions or saved emulator settings are changed.

## Run a two-player debug race on one PC

1. In the adjacent SotNAPI folder, double-click **test-online.cmd**. Leave the server terminal open. Two launcher windows should appear with port 8011 and **Debug · First Dracula** selected. These accounts live in a separate local database.
2. Enter a different new racer name in each window and click **Create racer**. For existing demo accounts paste the private ID into the lower field and click **Sign in**.
3. Keep **Randomizer / Safe** and **Debug · First Dracula** on both. Click **Find rival** in one window. In the other, choose **Queue in BizHawk**, focus the game window and hold **J + K** together. The temporary lobby emulator closes when it sends the request. You can also use **Find rival** on both.
4. Check for the same race number and seed. Two new BizHawk windows load separate copies. Leave Lua running in the background. Focus the game itself, press **Start** at the title screen and start a **new game** in each. With stock BizHawk keyboard bindings, **Enter** is Start, **Z** is Cross and the arrows move. Pick a new file and confirm a name. Handle memory card prompts if shown.
5. The first game pauses near the beginning. Once both are there, a shared countdown starts and both resume automatically. Play as Richter and defeat **both forms** of the first Dracula. The launcher submits the result automatically when the game records the victory. Passing ten seconds or completing just the first form should leave the race running. Both launchers should show **FINISHED** with the same times and placements. Server elapsed time can differ from the game clock.
6. Close both emulators before closing the launchers so temporary images can be removed. Press Ctrl+C in the server terminal to stop it.

## Race another player

* Start the current API with `start-race.cmd` on the same PC or use `start-race.cmd --host 0.0.0.0` on one host for a trusted private LAN. Use test accounts over HTTP. For internet races use a hosted HTTPS deployment with the latest migrations. The URL is the server root, for example `http://127.0.0.1:8000` or `http://192.168.1.50:8000`.
* Open **Matchmaking** or **open-online.cmd** in this checkout. Both racers connect to the same server, sign in, select identical rules, leave **Debug** unchecked and queue. Browser users have a separate manual queue. Matching uses the season's rating windows.
* Safe generates a server-seeded game with the installed compiled randomizer. Any% uses the original image. Both of those modes start from a fresh game and finish on **final Dracula**. Local debug races use a separate queue, grant practice XP and never change Elo. The launcher checks the Track 1 hashes before starting. Mismatches cancel without a rating change. Use identical generator and emulator versions.
* Keep the launcher open and leave Lua running. Do not load old saves, change ROMs, use speed controls, rewind or reload states. Timing continues through pauses and deaths. **Cancel** leaves the queue or waiting match. **Forfeit** concedes a started race after confirmation. Hosted ratings await organizer review. Record competitive runs separately.
* Network failures trigger retries. A launcher crash or closed emulator during gameplay cannot restore the run automatically. Sign in at the server's `/play` page to check state or forfeit. The server forfeits disconnected players after three minutes. A frozen start after a launcher crash can be released by stopping the race Lua script and unpausing BizHawk.

## Setup on a new installation

Build the WinForms launcher with the .NET Framework 4.8 targeting pack, NuGet package restore and MSBuild. For a local Debug build without release signing, run these from a Visual Studio developer shell.

```powershell
nuget restore SotNRandomizerLauncher.sln
msbuild SotNRandomizerLauncher\SotNRandomizerLauncher.csproj /p:Configuration=Debug /p:SignManifests=false /p:GenerateManifests=false
```

Complete normal launcher setup first. Select a clean US two-track game with matching BIN filenames and CUE in the same folder, a working US BIOS and BizHawk. Boot BizHawk once to confirm its config and firmware. Open **Randomizer** in the main launcher to install the generator for Safe. The integration was tested with BizHawk 2.10, Nymashock and CompiledRandomizer v26.11.10. The API must advertise `launcher_protocol` at `/new/racing/season`.

The Lua overlay runs in a dedicated BizHawk session. It adds no disc menu. Online mode uses a temporary configuration and memory card, and skips custom skins, LiveSplit and regular launcher patches. Allow about 600 MB of temporary space per Safe racer. Avoid relying on online saves for later play. If an interrupted session leaves files in `%TEMP%\sotn-<guid>`, check that the emulator has closed before removing that session folder.

To exercise the detector alone, run `lua tests/online_race.lua` with Lua 5.4 from this repository. It simulates a fresh start, cancellation, the lobby shortcut, a prologue victory, misleading boss HP changes and the final hit.
