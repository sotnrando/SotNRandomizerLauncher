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
        private readonly Action<string> report;
        private readonly CancellationToken cancel;
        private readonly string mode;
        private readonly RaceFormat format;
        private readonly bool showLua;
        private int id;
        private bool searching;
        public bool Started { get; private set; }
        public bool Submitted { get; private set; }

        public RaceSession(RaceApi api, Action<string> report, CancellationToken cancel, bool debug, RaceFormat format, bool showLua)
        {
            this.api = api;
            this.report = report;
            this.cancel = cancel;
            mode = debug && !format.FirstBoss ? "prologue" : "bizhawk";
            this.format = format;
            this.showLua = showLua;
        }

        // Serialize requests, including retries. A lost finish response can safely
        // be retried with the same race ID, even after the opponent finishes.
        private async Task<JObject> Request(string path, object body = null, bool get = false)
        {
            var attempt = Stopwatch.StartNew();
            while (true)
            {
                cancel.ThrowIfCancellationRequested();
                try
                {
                    return await api.Race(get ? HttpMethod.Get : HttpMethod.Post, path, body, CancellationToken.None);
                }
                catch (Exception e) when ((e is HttpRequestException || e is TaskCanceledException)
                                          && attempt.Elapsed < TimeSpan.FromSeconds(150))
                {
                    report("Connection lost. Retrying " + path + "...");
                    await Task.Delay(2000, cancel);
                }
            }
        }

        private async Task WaitFor(RaceGame game, string marker, int seconds)
        {
            var timer = Stopwatch.StartNew();
            while (!game.Has(marker))
            {
                if (game.Exited) throw new IOException("BizHawk closed before " + marker + ".");
                if (timer.Elapsed.TotalSeconds > seconds)
                    throw new TimeoutException("No signal from BizHawk. Check the BIOS, Lua console and emulator prompts.");
                await Task.Delay(80, cancel);
            }
        }

        public async Task<string> Run(bool inGame)
        {
            bool safe = format.Safe;
            bool firstBoss = format.FirstBoss || mode == "prologue";
            using (var game = new RaceGame { ShowLua = showLua })
            {
                game.Validate(safe);
                if (inGame)
                {
                    using (var lobby = new RaceGame { ShowLua = showLua })
                    {
                        report("In BizHawk hold J + K to queue. The lobby game will close.");
                        await Task.Run(() => lobby.Launch("lobby", null, cancel));
                        await WaitFor(lobby, "connected", 90);
                        await WaitFor(lobby, "queue", 900);
                    }
                }
                var ticket = new { category = format.Category, preset_code = format.Preset, mode };
                searching = true;
                JObject race;
                do
                {
                    report("Finding a rival with the same rules...");
                    race = await Request("queue", ticket);
                    if (race == null) await Task.Delay(3000, cancel);
                } while (race == null);
                searching = false;
                if ((string)race["options"]?["automation"] != mode || (string)race["preset_code"] != ticket.preset_code
                    || (string)race["category"] != format.Category)
                    throw new InvalidOperationException("Already racing with different rules. Return to that room first.");
                id = (int)race["race_id"];
                if ((bool)race["pending_review"]) return Results(race);
                if ((string)race["status"] == "STARTED")
                {
                    Started = true;
                    if (!Final(race))
                        throw new InvalidOperationException($"Race #{id} is already running. Use /play to recover or forfeit.");
                    Submitted = true;
                }
                else
                {
                    string seed = (string)race["seed_name"];
                    if (safe && string.IsNullOrEmpty(seed)) throw new InvalidDataException("Missing server seed.");
                    var opponent = race["results"].First(p => (string)p["user"]["user_id"] != api.UserId);
                    var title = $"#{id} vs {opponent["user"]["visual_name"]}   ·   {seed ?? format.Title}\r\n";
                    report(title + (safe ? "Generating Safe..." : "Checking game..."));
                    await Task.Run(() => game.Launch(firstBoss ? "prologue" : "bizhawk", safe ? seed : null, cancel));
                    await WaitFor(game, "connected", 90);
                    report(title + "Start a new game. BizHawk will pause for your rival.");
                    while (!game.Has("ready"))
                    {
                        if (game.Exited) throw new IOException("BizHawk closed.");
                        race = await Request("heartbeat/" + id);
                        if (Closed(race)) return Results(race);
                        await Task.Delay(2000, cancel);
                    }

                    report(title + "Waiting for both players at the start...");
                    race = await Request("game-loaded/" + id, new { track_sha256 = game.Digest });
                    while ((string)race["status"] == "WAITING")
                    {
                        if (game.Exited) throw new IOException("BizHawk closed.");
                        await Task.Delay(700, cancel);
                        race = await Request("heartbeat/" + id);
                    }
                    if (Closed(race) || Final(race)) return Results(race);
                    Started = true;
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
                            report(title + "Race starts in " + left);
                        }
                        await Task.Delay(20, cancel);
                    }
                    game.Gate("GO");
                    await WaitFor(game, "running", 10);
                    var ping = Stopwatch.StartNew();
                    while (!game.Has("finish"))
                    {
                        if (game.Exited && !game.Has("finish"))
                            throw new IOException("BizHawk closed. Recover or forfeit in /play before the 3 minute timeout.");
                        if (ping.Elapsed.TotalSeconds >= 15)
                        {
                            race = await Request("heartbeat/" + id);
                            if (Closed(race) || Final(race)) return Results(race);
                            ping.Restart();
                        }
                        report(title + (elapsed.Elapsed - delay).ToString(@"hh\:mm\:ss") +
                            (firstBoss ? "   ·   Defeat Dracula as Richter" : "   ·   Defeat final Dracula"));
                        await Task.Delay(75, cancel);
                    }
                    report(title + "Goal detected. Submitting result...");
                    await Request("finish", new { race_id = id, goal = firstBoss ? "prologue" : "dracula" });
                    Submitted = true;
                }

                while (true)
                {
                    race = await Request("race/" + id, get: true);
                    if (Closed(race)) return Results(race);
                    report("Waiting for your rival...\r\n" + Results(race));
                    await Task.Delay(2000, cancel);
                }
            }
        }

        private bool Final(JObject race)
        {
            var me = race["results"].Single(p => (string)p["user"]["user_id"] == api.UserId);
            return (bool)me["is_finished"] || (bool)me["is_forfeited"];
        }

        private static bool Closed(JObject race) => (bool)race["pending_review"]
            || (string)race["status"] == "CLOSED" || (string)race["status"] == "FINISHED";

        private static string Results(JObject race)
        {
            if (race["options"]?["error"] != null) return (string)race["options"]["error"];
            string status = (bool)race["pending_review"] ? "Awaiting organizer review" : (string)race["status"];
            return $"#{race["race_id"]}   {status}\r\n" + string.Join("\r\n", race["results"]
                .OrderBy(p => (int?)p["placement"]).Select(p =>
                {
                    string time = (bool)p["is_forfeited"] ? "Forfeit" : !(bool)p["is_finished"] ? "In progress"
                        : TimeSpan.FromSeconds((int)p["total_frames"] / 60.0).ToString(@"hh\:mm\:ss\.ff");
                    return $"{p["placement"]}   {p["user"]["visual_name"]}   {time}";
                }));
        }

        public async Task Leave(bool forfeit)
        {
            if (Submitted || (!searching && id == 0)) return;
            var none = CancellationToken.None;
            if (searching) await api.Race(HttpMethod.Delete, "queue", null, none);
            var active = await api.Race(HttpMethod.Get, "active", null, none);
            if (active == null || (string)active["options"]?["automation"] != mode || Final(active)) return;
            int current = (int)active["race_id"];
            if (id != 0 && current != id) return;
            if ((string)active["status"] == "WAITING")
                await api.Race(HttpMethod.Delete, "?race_id=" + current, null, none);
            else if (forfeit)
            {
                var wait = (DateTime)active["started_at"] - (DateTime)active["server_time"];
                if (wait > TimeSpan.Zero) await Task.Delay(wait);
                await api.Race(HttpMethod.Post, "finish", new { race_id = current, is_forfeited = true }, none);
            }
            else throw new InvalidOperationException("Race in progress. Recover or forfeit in /play within 3 minutes.");
        }
    }
}
