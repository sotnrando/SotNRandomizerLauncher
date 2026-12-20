using Newtonsoft.Json.Linq;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SotNRandomizerLauncher
{
    internal sealed class RaceLobby : Panel
    {
        private readonly Label heading = new Label { Font = new Font("Segoe UI", 19, FontStyle.Bold, GraphicsUnit.Pixel) };
        private readonly DataGridView players = new DataGridView
        {
            ReadOnly = true, AllowUserToAddRows = false, AllowUserToDeleteRows = false,
            RowHeadersVisible = false, MultiSelect = false, AllowUserToResizeRows = false,
            BackgroundColor = Color.White, BorderStyle = BorderStyle.None,
            CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
            ColumnHeadersHeight = 28, SelectionMode = DataGridViewSelectionMode.FullRowSelect
        };
        private readonly TextBox log = new TextBox
        {
            ReadOnly = true, Multiline = true, ScrollBars = ScrollBars.Vertical, BackColor = Color.White
        };
        private readonly TextBox message = new TextBox { MaxLength = 240 };
        private readonly Button send = new Button { Text = "Send" };
        private readonly Button ready = new Button { BackColor = Color.FromArgb(38, 73, 137), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
        private readonly Label hint = new Label { UseMnemonic = false };
        public readonly Button Stop = new Button();
        public event Action<bool> Ready;
        public event Action<string> Chat;
        private bool isReady;

        public RaceLobby()
        {
            Dock = DockStyle.Fill;
            BackColor = Color.FromArgb(240, 243, 249);
            heading.SetBounds(17, 12, 433, 32);
            ready.SetBounds(454, 9, 130, 36);
            Stop.SetBounds(592, 9, 128, 36);
            hint.SetBounds(19, 52, 701, 43);
            players.SetBounds(19, 97, 701, 213);
            players.RowTemplate.Height = 26;
            players.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(247, 249, 253);
            string[] names = { "Place", "Racer", "Ladder", "Races", "Status / time", "Gap", "Elo", "+/−", "New" };
            int[] widths = { 50, 136, 72, 48, 110, 90, 53, 51, 55 };
            for (int i = 0; i < names.Length; i++)
                players.Columns.Add(new DataGridViewTextBoxColumn {
                    HeaderText = names[i], Width = widths[i], SortMode = DataGridViewColumnSortMode.NotSortable
                });
            players.Columns[1].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            var label = new Label { Text = "Lobby chat", Font = new Font("Segoe UI", 14, FontStyle.Bold, GraphicsUnit.Pixel) };
            label.SetBounds(17, 316, 200, 21);
            log.SetBounds(19, 339, 701, 102);
            message.SetBounds(19, 452, 601, 26);
            send.SetBounds(628, 449, 92, 32);
            Controls.AddRange(new Control[] { heading, hint, ready, Stop, players, label, log, message, send });
            ready.Click += (s, e) => { ready.Enabled = false; Ready?.Invoke(!isReady); };
            send.Click += (s, e) =>
            {
                string text = message.Text.Trim();
                if (text.Length == 0) return;
                Chat?.Invoke(text);
                message.Clear();
                message.Focus();
            };
            message.KeyDown += (s, e) =>
            {
                if (e.KeyCode != Keys.Enter) return;
                e.SuppressKeyPress = true;
                send.PerformClick();
            };
        }

        public void Reset()
        {
            players.Rows.Clear();
            message.Clear();
            log.Clear();
            ready.Visible = false;
            send.Enabled = message.Enabled = false;
            Stop.Enabled = true;
            Stop.Text = "Cancel";
            heading.Text = "Ranked matchmaking";
            hint.Text = "";
        }

        public void Report(string text) => hint.Text = text;

        private static string Time(int frames) => TimeSpan.FromSeconds(frames / 60.0).ToString(@"hh\:mm\:ss\.ff");

        public void UpdateRace(JObject race, RaceFormat format, string uid)
        {
            var results = race["results"].OrderBy(p => (bool)p["is_forfeited"])
                .ThenBy(p => (int?)p["total_frames"] ?? int.MaxValue).ToArray();
            bool pending = (bool)race["pending_review"];
            string status = (string)race["status"];
            bool done = pending || status == "CLOSED" || status == "FINISHED";
            bool open = status == "WAITING" && !(bool)race["roster_locked"];
            var me = results.Single(p => (string)p["user"]["user_id"] == uid);
            isReady = (bool)me["is_ready"];
            ready.Enabled = ready.Visible = open;
            ready.Text = isReady ? "Wait for more" : "Ready";
            Stop.Text = done || (bool)me["is_finished"] || (bool)me["is_forfeited"] ? "Close results"
                : status == "STARTED" ? "Forfeit" : open ? "Leave lobby" : "Cancel race";
            heading.Text = $"#{race["race_id"]}   ·   {format.Title}   ·   {results.Length} racers";
            int best = (int?)results[0]["total_frames"] ?? 0;
            if (players.Rows.Count != results.Length) players.RowCount = results.Length;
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
                var row = players.Rows[i];
                object[] values = {
                    forfeit ? "DNF" : (int?)p["placement"] > 0 ? "#" + p["placement"] : "—",
                    (p == me ? "You · " : "") + (string)p["user"]["visual_name"],
                    (int?)p["ladder_position"] > 0 ? "#" + p["ladder_position"] : "Unplaced",
                    (int)p["season_races"], state, frames > best ? "+" + Time(frames.Value - best) : "",
                    rating, delta?.ToString("+0;-0;0"), rating + delta
                };
                for (int j = 0; j < values.Length; j++)
                    if (!Equals(row.Cells[j].Value, values[j])) row.Cells[j].Value = values[j];
                row.DefaultCellStyle.ForeColor = p == me ? Color.RoyalBlue : ForeColor;
            }
            players.ClearSelection();
            message.Enabled = send.Enabled = !done;
            string history = string.Join("\r\n", race["chat"].Select(m =>
                $"{((DateTime)m["at"]).ToLocalTime():HH:mm}   {m["name"]}   {m["text"]}"));
            if (log.Text != history)
            {
                log.Text = history;
                log.SelectionStart = log.TextLength;
                log.ScrollToCaret();
            }
        }
    }
}
