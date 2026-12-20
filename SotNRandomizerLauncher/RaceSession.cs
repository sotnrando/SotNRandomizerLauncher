using Newtonsoft.Json.Linq;
using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace SotNRandomizerLauncher
{
    internal sealed class RaceFormat
    {
        public readonly string Title, Category, Preset;
        public bool Safe => Category == "RANDOMIZER";
        public bool FirstBoss => Category == "PROLOGUE";
        private RaceFormat(string title, string category, string preset)
        {
            Title = title;
            Category = category;
            Preset = preset;
        }
        public override string ToString() => Title;
        public static readonly RaceFormat[] All = {
            new RaceFormat("Randomizer / Safe", "RANDOMIZER", "safe"),
            new RaceFormat("Speedrun / Any%", "SPEEDRUN", "any-percent"),
            new RaceFormat("First Dracula", "PROLOGUE", "first-dracula")
        };
    }

    internal sealed class RaceSession
    {
        private readonly RaceApi api;
        private readonly RaceLobby lobby;
        private readonly CancellationToken cancel;
        private readonly RaceFormat format;
        private readonly System.Collections.Generic.HashSet<string> announced = new System.Collections.Generic.HashSet<string>();
        private readonly Stopwatch heartbeat = new Stopwatch();
        private bool searching;
        private bool? ready;
        private int Id { get; set; }
        public bool Started { get; private set; }
        public bool Submitted { get; private set; }

        public RaceSession(RaceApi api, RaceLobby lobby, CancellationToken cancel, RaceFormat format)
        {
            this.api = api;
            this.lobby = lobby;
            this.cancel = cancel;
            this.format = format;
        }

        public void SetReady(bool value)
        {
            if (value)
            {
                // The queue and chat need only an account. Check this installation
                // before telling the server it can lock the roster and launch.
                using var setup = new RaceGame();
                try { setup.ValidateGame(); }
                catch (Exception error) when (error is InvalidOperationException or IOException or UnauthorizedAccessException)
                {
                    lobby.RequireSetup(error.Message, false);
                    return;
                }
                if (!setup.GeneratorInstalled)
                {
                    lobby.RequireSetup("Install the randomizer to generate the shared race seed.", true);
                    return;
                }
            }
            ready = value;
        }

        public async Task Send(string text)
        {
            try { await api.Race(HttpMethod.Post, "chat/" + Id, new { text }, cancel); }
            catch (Exception ex)
            {
                if (!cancel.IsCancellationRequested)
                    MessageBox.Show(lobby, ex.Message, "Message not sent");
            }
        }

        // Retry only idempotent requests. Never replay chat on an uncertain response.
        private async Task<JObject> Request(string path, object body = null, bool get = false)
        {
            var attempt = Stopwatch.StartNew();
            while (true)
            {
                cancel.ThrowIfCancellationRequested();
                try
                {
                    var result = await api.Race(get ? HttpMethod.Get : HttpMethod.Post, path, body, CancellationToken.None);
                    cancel.ThrowIfCancellationRequested();
                    return result;
                }
                catch (Exception e) when ((e is HttpRequestException || e is TaskCanceledException)
                                          && attempt.Elapsed < TimeSpan.FromSeconds(150))
                {
                    lobby.Report("Connection lost. Retrying automatically. Running races time out after 3 minutes offline.");
                    await Task.Delay(2000, cancel);
                }
            }
        }

        private async Task<JObject> Find()
        {
            var ticket = new { category = format.Category, preset_code = format.Preset, mode = "bizhawk" };
            searching = true;
            while (true)
            {
                lobby.Report($"Searching for {format.Title} racers. Once matched, you can chat and wait for more players.");
                var race = await Request("queue", ticket);
                if (race != null)
                {
                    searching = false;
                    return race;
                }
                await Task.Delay(2500, cancel);
            }
        }

        private async Task<JObject> Refresh(RaceGame game = null)
        {
            if (!Submitted && (!heartbeat.IsRunning || heartbeat.Elapsed.TotalSeconds >= 15))
            {
                await Request("heartbeat/" + Id);
                heartbeat.Restart();
            }
            var race = await Request("race/" + Id, get: true);
            Started = (string)race["status"] == "STARTED";
            Submitted = Closed(race) || Final(race, api.UserId);
            lobby.UpdateRace(race, format, api.UserId);
            if (game != null)
            {
                foreach (var p in race["results"].Where(p => (bool)p["is_finished"]).OrderBy(p => (int?)p["placement"]))
                {
                    if (!announced.Add((string)p["user"]["user_id"])) continue;
                    string name = ((string)p["user"]["visual_name"]).Replace('\r', ' ').Replace('\n', ' ');
                    game.Notify($"{name} finished #{p["placement"]}");
                }
            }
            return race;
        }

        public async Task Run(JObject existing)
        {
            var race = existing ?? await Find();
            if ((string)(race["options"] as JObject)?["automation"] != "bizhawk" ||
                (string)race["preset_code"] != format.Preset || (string)race["category"] != format.Category)
                throw new InvalidOperationException("An active race was found. Check your race before searching again.");
            Id = (int)race["race_id"];
            race = await Refresh();
            while (!Submitted && !(bool)race["roster_locked"])
            {
                int count = race["results"].Count(p => (bool)p["is_ready"]);
                lobby.Report($"{count} of {race["results"].Count()} ready. More racers can join until everyone is ready.\r\n"
                    + "With at least two racers, the last Ready opens BizHawk for everyone.");
                await Task.Delay(1200, cancel);
                if (ready.HasValue)
                {
                    bool value = ready.Value;
                    ready = null;
                    try { await Request($"ready?race_id={Id}&ready={value}"); }
                    catch (InvalidOperationException)
                    {
                        // A concurrent last Ready may already have locked the lobby.
                        race = await Refresh();
                        if (!(bool)race["roster_locked"] && !Submitted) throw;
                    }
                }
                race = await Refresh();
            }

            using (var game = new RaceGame())
            {
                if (!Submitted) race = await Play(game, race);
                while (true)
                {
                    if ((string)race["status"] == "CLOSED")
                        lobby.Report((string)(race["options"] as JObject)?["error"] ?? "Race void. Elo unchanged.");
                    else if ((bool)race["pending_review"])
                        lobby.Report("All racers accounted for. Elo changes are projected until the organizer approves the results.");
                    else if ((string)race["status"] == "FINISHED")
                        lobby.Report("Final results   ·   Gap to the winner   ·   Each finisher earned 10 season points and 100 XP.");
                    else
                        lobby.Report("Result recorded. You can stay to watch the other racers finish.");
                    if (Closed(race) && !(bool)race["pending_review"])
                        await Task.Delay(Timeout.Infinite, cancel);
                    await Task.Delay((bool)race["pending_review"] ? 10000 : 2000, cancel);
                    race = await Refresh(game);
                }
            }
        }

        private async Task<JObject> Play(RaceGame game, JObject race)
        {
            string seed = (string)race["seed_name"];
            if (string.IsNullOrEmpty(seed)) throw new InvalidDataException("No seed available for this race.");
            lobby.Report((Started ? "Reconnecting. The race clock is running. " : "") +
                (format.Safe ? "Generating Safe" : "Preparing Vanilla with cutscene skips") + "   ·   " + seed);
            var launch = Task.Run(() => game.Launch(format, seed, cancel));
            try
            {
                while (await Task.WhenAny(launch, Task.Delay(5000, cancel)) != launch)
                {
                    race = await Refresh();
                    if (Submitted) return race;
                }
            }
            finally { await launch; }

            var loading = Stopwatch.StartNew();
            while (!game.Has("ready"))
            {
                if (game.Exited) throw new IOException("BizHawk closed.");
                if (!game.Has("connected") && loading.Elapsed.TotalSeconds > 90)
                    throw new TimeoutException("No signal from BizHawk. Check the BIOS and emulator prompts.");
                lobby.Report(Started ? "Start a new game on the same seed. The original clock is still running."
                    : "Start a new game in BizHawk. Everyone will pause automatically for the countdown.");
                await Task.Delay(1500, cancel);
                race = await Refresh();
                if (Submitted) return race;
            }
            await Request("game-loaded/" + Id, new { track_sha256 = game.Digest });
            do
            {
                race = await Refresh();
                if (Submitted) return race;
                if (game.Exited) throw new IOException("BizHawk closed.");
                if (Started) break;
                lobby.Report("Waiting for all racers to reach the start...");
                await Task.Delay(700, cancel);
            } while (true);

            var delay = (DateTime)race["started_at"] - (DateTime)race["server_time"];
            var elapsed = Stopwatch.StartNew();
            int previous = 0;
            while (elapsed.Elapsed < delay)
            {
                int left = (int)Math.Ceiling((delay - elapsed.Elapsed).TotalSeconds);
                if (left != previous)
                {
                    previous = left;
                    game.Gate("Race starts in " + left);
                    lobby.Report("Race starts in " + left);
                }
                await Task.Delay(20, cancel);
            }
            game.Gate("GO");
            var ping = Stopwatch.StartNew();
            var release = Stopwatch.StartNew();
            while (!game.Has("finish"))
            {
                if (game.Exited && !game.Has("finish")) throw new IOException("BizHawk closed.");
                if (!game.Has("running") && release.Elapsed.TotalSeconds > 10)
                    throw new TimeoutException("BizHawk did not resume.");
                if (ping.Elapsed.TotalSeconds >= 2)
                {
                    race = await Refresh(game);
                    if (Submitted) return race;
                    ping.Restart();
                }
                lobby.Report((elapsed.Elapsed - delay).ToString(@"hh\:mm\:ss") +
                    (format.FirstBoss ? "   ·   Defeat both forms of Dracula as Richter" : "   ·   Defeat final Dracula"));
                await Task.Delay(60, cancel);
            }
            lobby.Report("Goal detected. Submitting result...");
            await Request("finish", new { race_id = Id, goal = format.FirstBoss ? "prologue" : "dracula" });
            Submitted = true;
            return await Refresh(game);
        }

        public static bool Final(JObject race, string uid)
        {
            var me = race["results"].Single(p => (string)p["user"]["user_id"] == uid);
            return (bool)me["is_finished"] || (bool)me["is_forfeited"];
        }

        public static bool Closed(JObject race) => (bool)race["pending_review"]
            || (string)race["status"] == "CLOSED" || (string)race["status"] == "FINISHED";

        public static async Task Forfeit(RaceApi api, JObject race)
        {
            if ((DateTime)race["started_at"] > (DateTime)race["server_time"])
            {
                race = await api.Race(HttpMethod.Get, "race/" + race["race_id"], null, CancellationToken.None);
                var wait = (DateTime)race["started_at"] - (DateTime)race["server_time"];
                if (wait > TimeSpan.Zero) await Task.Delay(wait);
            }
            await api.Race(HttpMethod.Post, "finish", new { race_id = (int)race["race_id"], is_forfeited = true }, CancellationToken.None);
        }

        public async Task Leave(bool forfeit)
        {
            if (Submitted || (!searching && Id == 0)) return;
            var none = CancellationToken.None;
            if (searching) await api.Race(HttpMethod.Delete, "queue", null, none);
            var active = await api.Race(HttpMethod.Get, "active", null, none);
            if (active == null || (string)(active["options"] as JObject)?["automation"] != "bizhawk"
                || Final(active, api.UserId)) return;
            int current = (int)active["race_id"];
            if (Id != 0 && current != Id) return;
            if ((string)active["status"] == "WAITING")
                await api.Race(HttpMethod.Delete, "?race_id=" + current, null, none);
            else if (forfeit) await Forfeit(api, active);
        }
    }
}
