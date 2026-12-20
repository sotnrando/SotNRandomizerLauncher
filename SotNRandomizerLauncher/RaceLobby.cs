using Newtonsoft.Json.Linq;
using System;
using System.Linq;

namespace SotNRandomizerLauncher
{
    internal sealed class RaceLobby : Page
    {
        private readonly Label heading = new Label { FontSize = 19, FontWeight = FontWeight.Bold };
        private readonly ResultsTable players = new();
        private readonly TextBox log = new() { IsReadOnly = true, AcceptsReturn = true, TextWrapping = TextWrapping.Wrap, Background = Brushes.White };
        private readonly TextBox message = new TextBox { MaxLength = 240 };
        private readonly Button send = new Button { Text = "Send" };
        private readonly Button ready = new Button { Background = Layout.Rgb(38, 73, 137), Foreground = Brushes.White, Flat = true };
        private readonly Label hint = new Label {  };
        public readonly Button Stop = new Button();
        public event Action<bool> Ready;
        public event Action<string> Chat;
        private bool isReady;
        private string setupMessage;
        private bool installGenerator;
        private bool configuring;
        private bool open;

        public RaceLobby()
        {
            Width = 739; Height = 497;
            Background = Layout.Rgb(240, 243, 249);
            heading.SetBounds(17, 12, 433, 32);
            ready.SetBounds(454, 9, 130, 36);
            Stop.SetBounds(592, 9, 128, 36);
            hint.SetBounds(19, 52, 701, 43);
            players.SetBounds(19, 97, 701, 213);
            string[] names = { "Place", "Racer", "Ladder", "Races", "Status / time", "Gap", "Elo", "+/−", "New" };
            int[] widths = { 50, 136, 72, 48, 110, 90, 53, 51, 55 };
            players.SetColumns(names, widths);
            var label = new Label { Text = "Lobby chat", FontSize = 14, FontWeight = FontWeight.Bold };
            label.SetBounds(17, 316, 200, 21);
            log.SetBounds(19, 339, 701, 102);
            message.SetBounds(19, 452, 601, 26);
            send.SetBounds(628, 449, 92, 32);
            Children.AddRange(new Control[] { heading, hint, ready, Stop, players, label, log, message, send });
            ready.Click += async (s, e) =>
            {
                ready.IsEnabled = false;
                if (setupMessage == null)
                {
                    Ready?.Invoke(!isReady);
                    return;
                }
                configuring = true;
                try
                {
                    if (installGenerator) await LauncherClient.DownloadRandomizer();
                    else new frmConfigure().ShowModal();
                    setupMessage = null;
                }
                catch (Exception error) { setupMessage = error.Message; }
                finally
                {
                    configuring = false;
                    UpdateReadyButton();
                }
            };
            send.Click += (s, e) =>
            {
                string text = (message.Text ?? "").Trim();
                if (text.Length == 0) return;
                Chat?.Invoke(text);
                message.Clear();
                message.Focus();
            };
            message.KeyDown += (s, e) =>
            {
                if (e.Key != Key.Enter) return;
                e.Handled = true;
                send.PerformClick();
            };
        }

        public void Reset()
        {
            open = false;
            setupMessage = null;
            players.SetCount(0);
            message.Clear();
            log.Clear();
            ready.IsVisible = false;
            send.IsEnabled = message.IsEnabled = false;
            Stop.IsEnabled = true;
            Stop.Text = "Cancel";
            heading.Text = "Ranked matchmaking";
            hint.Text = "";
        }

        public void Report(string text) => hint.Text = open && setupMessage != null ? setupMessage : text;

        public void RequireSetup(string message, bool generator)
        {
            installGenerator = generator;
            setupMessage = message;
            Report(message);
            UpdateReadyButton();
        }

        private void UpdateReadyButton()
        {
            ready.IsVisible = open;
            ready.IsEnabled = open && !configuring;
            ready.Text = setupMessage != null ? (installGenerator ? "Install" : "Configure")
                : isReady ? "Wait for more" : "Ready";
        }

        private static string Time(int frames) => TimeSpan.FromSeconds(frames / 60.0).ToString(@"hh\:mm\:ss\.ff");

        public void UpdateRace(JObject race, RaceFormat format, string uid)
        {
            var results = race["results"].OrderBy(p => (bool)p["is_forfeited"])
                .ThenBy(p => (int?)p["total_frames"] ?? int.MaxValue).ToArray();
            bool pending = (bool)race["pending_review"];
            string status = (string)race["status"];
            bool done = pending || status == "CLOSED" || status == "FINISHED";
            open = status == "WAITING" && !(bool)race["roster_locked"];
            var me = results.Single(p => (string)p["user"]["user_id"] == uid);
            isReady = (bool)me["is_ready"];
            if (!open || isReady) setupMessage = null;
            UpdateReadyButton();
            Stop.Text = done || (bool)me["is_finished"] || (bool)me["is_forfeited"] ? "Close results"
                : status == "STARTED" ? "Forfeit" : open ? "Leave lobby" : "Cancel race";
            heading.Text = $"#{race["race_id"]}   ·   {format.Title}   ·   {results.Length} racers";
            int best = (int?)results[0]["total_frames"] ?? 0;
            players.SetCount(results.Length);
            for (int i = 0; i < results.Length; i++)
            {
                var p = results[i];
                int? frames = (int?)p["total_frames"];
                int rating = (int)p["player_ranked_score"];
                int? delta = (int?)p["ranked_score"] ?? (int?)p["projected_change"];
                bool forfeit = (bool)p["is_forfeited"];
                string state = forfeit ? "Forfeit" : frames.HasValue ? Time(frames.Value)
                    : done ? "Cancelled" : status == "STARTED" ? "Racing"
                    : (bool)p["is_loaded"] ? "Loaded" : !open ? "Loading" : (bool)p["is_ready"] ? "Ready" : "Waiting";

                object[] values = {
                    forfeit ? "DNF" : (int?)p["placement"] > 0 ? "#" + p["placement"] : "—",
                    (p == me ? "You · " : "") + (string)p["user"]["visual_name"],
                    (int?)p["ladder_position"] > 0 ? "#" + p["ladder_position"] : "Unplaced",
                    (int)p["season_races"], state, frames > best ? "+" + Time(frames.Value - best) : "",
                    rating, delta?.ToString("+0;-0;0"), rating + delta
                };
                players.SetRow(i, values, p == me ? Brushes.RoyalBlue : Foreground);
            }
            message.IsEnabled = send.IsEnabled = !done;
            string history = string.Join("\r\n", race["chat"].Select(m =>
                $"{((DateTime)m["at"]).ToLocalTime():HH:mm}   {m["name"]}   {m["text"]}"));
            if (log.Text != history)
            {
                log.Text = history;
                log.CaretIndex = history.Length;
            }
        }
    }
}
