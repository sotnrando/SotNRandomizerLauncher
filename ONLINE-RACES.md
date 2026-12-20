# Online races

Choose **Matchmaking** under **Community and Tools** in the launcher or run `SotNRandomizerLauncher.exe --online` to go straight to sign-in. A private racer ID is the login credential. Save it when creating an account. Never share the ID in a stream or screenshot.

## Connect to the hosted ladder

After building and packaging each platform as described in the [build guide](readme.MD#building-and-testing), hosts can follow the adjacent SotNAPI checkout's `docs/hosting.md` and run `configure-online.cmd` once Render is live. If the organizer gave you `SotN-Online.zip`, close the launcher and extract the update into a backup copy of your configured installation beside the existing launcher executable. Run **Play Online.cmd**. On Linux use the matching **SotN-Online-linux-x64.zip** and run `./SotNRandomizerLauncher --online`. The bundled public address in `baseFiles\matchmaking-server.txt` takes priority over the last successful HTTPS address. Without either, the panel defaults to the local server. You can also enter an HTTPS root yourself. Check the organizer's address before entering your ID.

Opening Matchmaking automatically wakes the server. Allow about a minute after inactivity. Create a new account on the hosted ladder. Local test IDs only work on their original database. Select **Stay signed in on this PC** before signing in or registering to remember one hosted account. Windows protects the saved ID for the current Windows user and server in `%LOCALAPPDATA%\SotNRandomizerLauncher\racer.dat`. **Sign out** removes the saved ID. Keep your own private backup. Avoid saved sign-in on shared PCs.

After sign-in, **Your season** shows your current and peak Elo, tier, position, points, ranked races, level and XP. **Season standings** opens a separate table with a category selector, Elo and season points sorting, your latest rating change and the season end date. Your row is highlighted. Choose **My position** to jump to it from another page. The first five scored races in each category are placements. Each ranked finish earns ten season points. Hosted results count once approved. **Refresh standings** updates the summary and top seven. Choose **Back to launcher** between races to return to the main tools without signing out.

## Find and start a race

Choose a category and **Find race**, or select **Join queue** on the waiting-player banner. A match opens a lobby. Each row shows current category Elo, ladder position after placement and season races. Chat with Enter or **Send**. Anyone using the same queue can join while the lobby is open and rating windows match. There is no fixed field size.

Choose **Ready** when you want to play. Choose **Wait for more** to undo it before everyone is ready. With two or more racers, the last Ready locks the roster and opens BizHawk. Leaving an open lobby resets readiness for those remaining. Cancelling after lock cancels the waiting game for everyone.

Start a **new game** in BizHawk. It pauses near the start until everyone loads the same image, then releases on the shared countdown. On Windows the Lua console hides automatically. On Linux keep it open while racing. Keep the launcher and race emulator running. Avoid speed changes, rewind, old saves and save states.

* **First Dracula** uses Vanilla with dialogue and cutscene skips. Defeat both forms as Richter.
* **Speedrun / Any%** uses the same Vanilla enhancements. Defeat final Dracula.
* **Randomizer / Safe** uses a common randomized seed and ends on final Dracula.

Every mode has its own ladder. The game announces finishes and places. The lobby shows times, gaps to first, forfeits and Elo changes. Each player is scored against every other player with the average pairwise Elo result. Hosted changes are projections until approved. Use **View results** while waiting and **Last results** after settlement.

## Reconnect or forfeit

Sign in on the same server with the same private ID. Use **Racer ID** while signed in to back it up privately. The launcher checks for an active race on login and after an interruption. **Check active race** refreshes it manually.

* Before launch, choose **Rejoin lobby** or **Leave lobby**. Once locked, use **Cancel race** to cancel before countdown.
* During a run, choose **Reconnect** before the displayed deadline or **Forfeit** and confirm. Reconnect regenerates the same seed, verifies the image and opens a new game. Unsaved progress is lost. The original race clock continues. Network interruptions retry automatically.
* Each disconnected racer has three minutes from the last heartbeat. If everyone closes the game, each can reconnect independently. If everyone forfeits or times out, the race is void and Elo stays unchanged. If someone finishes, forfeits tie below all finishers.
* If the launcher is unavailable, sign in at the server's `/play` page to check or forfeit. Viewing the page alone will not keep a launcher race alive.

## Local test

With a Debug build, run **test-online.cmd** in the adjacent SotNAPI folder. Two clients open on an isolated local ladder at port 8011 with First Dracula selected. Create distinct racers and save their IDs. Choose **Find race**, chat and ready up. Additional clients can sign in at `http://127.0.0.1:8011`. Close the emulators after testing and press Ctrl+C in the server terminal.

## Setup on a new installation

Follow the [desktop setup instructions](readme.MD#setup) for your operating system. For a Debug build use `dotnet build SotNRandomizerLauncher.sln` with the .NET 11 SDK. On Linux, start the launcher with `./SotNRandomizerLauncher --online`. Remembered accounts use the desktop keyring through `secret-tool`.

Complete normal launcher setup first. Select a clean US two-track game with matching BIN filenames and CUE in the same folder, a working US BIOS and BizHawk. Boot BizHawk once to confirm its config and firmware. Open **Randomizer** in the main launcher to install the generator for all three categories. Use matching generator versions. The integration was tested with BizHawk 2.10, Nymashock and CompiledRandomizer v26.11.10. The API must advertise `launcher_protocol` version 2 at `/new/racing/season`.

The Lua overlay runs in a dedicated BizHawk session. It adds no disc menu. Online mode uses a temporary configuration and memory card, and skips custom skins, LiveSplit and regular launcher patches. Allow about 600 MB of temporary space per racer. Avoid relying on online saves for later play. If an interrupted session leaves files in the system temporary directory under `sotn-<guid>`, check that the emulator has closed before removing that session folder.

To exercise the detector alone, run `lua tests/online_race.lua` with Lua 5.4 from this repository. It simulates a fresh start, cancellation, finish notifications, a prologue victory, misleading boss HP changes and the final hit.
