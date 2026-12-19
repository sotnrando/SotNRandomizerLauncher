using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SotNRandomizerLauncher
{
    internal sealed class RaceSearch
    {
        public readonly RaceFormat Format;
        public readonly bool Debug;
        public readonly int Count;
        public string Title => Debug ? "Debug · First Dracula · " + Format.Title : Format.Title;
        public override string ToString() => Title + "  (" + Count + ")";

        private RaceSearch(RaceFormat format, bool debug, int count)
        {
            Format = format;
            Debug = debug;
            Count = count;
        }

        public bool SameRules(RaceSearch other) => other?.Format == Format && other.Debug == Debug;

        public static IEnumerable<RaceSearch> Parse(JArray queues)
        {
            foreach (var row in queues)
            {
                var format = RaceFormat.All.FirstOrDefault(f => f.Category == (string)row["category"]
                    && f.Preset == (string)row["preset_code"]);
                string mode = (string)row["mode"];
                int count = (int?)row["waiting"] ?? 0;
                if (format == null || count <= 0) continue;
                if (mode == "bizhawk" || (mode == "prologue" && !format.FirstBoss))
                    yield return new RaceSearch(format, mode == "prologue", count);
            }
        }
    }

    internal sealed class RaceAlerts : Panel
    {
        private readonly Label heading = new Label();
        private readonly Label detail = new Label();
        private readonly ComboBox choices = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly Button join = new Button();
        private readonly NotifyIcon tray;
        private RaceApi watching;
        private CancellationTokenSource polling;
        private RaceSearch notified;
        private RaceSearch[] previous = Array.Empty<RaceSearch>();
        public event Action<RaceSearch> JoinRequested;

        public RaceAlerts(Form owner)
        {
            Visible = false;
            Size = new Size(owner.ClientSize.Width, 84);
            BackColor = Color.FromArgb(23, 43, 76);
            ForeColor = Color.White;
            var gold = Color.FromArgb(255, 208, 97);
            Controls.Add(new Panel { Dock = DockStyle.Left, Width = 6, BackColor = gold });
            heading.Font = new Font("Segoe UI", 21, FontStyle.Bold, GraphicsUnit.Pixel);
            heading.SetBounds(21, 8, 494, 31);
            detail.Font = new Font("Segoe UI", 17, GraphicsUnit.Pixel);
            detail.ForeColor = gold;
            detail.SetBounds(22, 44, 494, 30);
            choices.Font = new Font("Segoe UI", 15, GraphicsUnit.Pixel);
            choices.SetBounds(24, 43, 464, 28);
            join.SetBounds(517, 18, 200, 48);
            join.Font = new Font("Segoe UI", 17, FontStyle.Bold, GraphicsUnit.Pixel);
            join.BackColor = gold;
            join.ForeColor = BackColor;
            join.FlatStyle = FlatStyle.Flat;
            join.FlatAppearance.BorderSize = 0;
            join.Click += (s, e) =>
            {
                if (choices.SelectedItem is RaceSearch search) JoinRequested?.Invoke(search);
            };
            Controls.AddRange(new Control[] { heading, detail, choices, join });

            tray = new NotifyIcon { Icon = owner.Icon, Text = "SotN matchmaking" };
            tray.BalloonTipClicked += (s, e) =>
            {
                if (owner.WindowState == FormWindowState.Minimized) owner.WindowState = FormWindowState.Normal;
                owner.Activate();
                var target = choices.Items.Cast<RaceSearch>().FirstOrDefault(q => q.SameRules(notified));
                if (!Visible || target == null) return;
                choices.SelectedItem = target;
                join.Focus();
            };
            Disposed += (s, e) => { polling?.Cancel(); tray.Dispose(); };
        }

        public void Watch(RaceApi client)
        {
            if (client == watching || IsDisposed) return;
            polling?.Cancel();
            watching = client;
            Visible = tray.Visible = false;
            if (client == null) return;
            join.Text = client.UserId == null ? "Sign in to race" : "Join queue";
            polling = new CancellationTokenSource();
            _ = Poll(client, polling);
        }

        private async Task Poll(RaceApi client, CancellationTokenSource source)
        {
            var token = source.Token;
            try
            {
                while (!token.IsCancellationRequested)
                {
                    int seconds = 8;
                    try
                    {
                        var queues = await client.Waiting(token);
                        token.ThrowIfCancellationRequested();
                        Display(RaceSearch.Parse(queues).ToArray());
                    }
                    catch (Exception)
                    {
                        if (token.IsCancellationRequested) return;
                        // Older hosts and offline servers must not interrupt normal play.
                        // Keep the last counts so reconnecting doesn't repeat an alert.
                        Visible = tray.Visible = false;
                        seconds = 30;
                    }
                    await Task.Delay(TimeSpan.FromSeconds(seconds), token);
                }
            }
            catch (OperationCanceledException) when (token.IsCancellationRequested) { }
            finally
            {
                if (polling == source) polling = null;
                source.Dispose();
            }
        }

        private void Display(RaceSearch[] queues)
        {
            var added = queues.Where(q => q.Count > (previous.FirstOrDefault(q.SameRules)?.Count ?? 0)).ToArray();
            bool changed = previous.Length != queues.Length
                || queues.Where((q, i) => !q.SameRules(previous[i]) || q.Count != previous[i].Count).Any();
            previous = queues;
            if (queues.Length == 0)
            {
                Visible = tray.Visible = false;
                return;
            }
            int total = queues.Sum(q => q.Count);
            heading.Text = total == 1 ? "A player is looking for a race" : total + " players are looking for a race";
            detail.Text = (queues[0].Debug ? "" : "Ranked 1v1   ·   ") + queues[0].Title;
            detail.Visible = queues.Length == 1;
            choices.Visible = queues.Length > 1;
            if (changed)
            {
                var selected = choices.SelectedItem as RaceSearch;
                choices.Items.Clear();
                choices.Items.AddRange(queues);
                choices.SelectedItem = queues.FirstOrDefault(q => q.SameRules(selected)) ?? queues[0];
            }
            Visible = true;
            if (added.Length == 0) return;
            notified = added[0];
            try
            {
                tray.Visible = true;
                tray.ShowBalloonTip(8000, "SotN • " + heading.Text,
                    string.Join(", ", added.Select(q => q.Title)) + ". Open the launcher to join.", ToolTipIcon.Info);
            }
            catch (System.ComponentModel.Win32Exception) { /* The banner works without a system tray. */ }
        }
    }
}
