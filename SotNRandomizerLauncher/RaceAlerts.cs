using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace SotNRandomizerLauncher
{
    internal sealed class RaceSearch
    {
        public readonly RaceFormat Format;
        public readonly int Count;
        public string Title => Format.Title;
        public override string ToString() => Title + "  (" + Count + ")";

        private RaceSearch(RaceFormat format, int count)
        {
            Format = format;
            Count = count;
        }

        public bool SameRules(RaceSearch other) => other?.Format == Format;

        public static IEnumerable<RaceSearch> Parse(JArray queues)
        {
            foreach (var row in queues)
            {
                var format = RaceFormat.All.FirstOrDefault(f => f.Category == (string)row["category"]
                    && f.Preset == (string)row["preset_code"]);
                string mode = (string)row["mode"];
                int count = (int?)row["waiting"] ?? 0;
                if (format == null || count <= 0) continue;
                if (mode == "bizhawk")
                    yield return new RaceSearch(format, count);
            }
        }
    }

    internal sealed class RaceAlerts : Page
    {
        private readonly Label heading = new Label();
        private readonly Label detail = new Label();
        private readonly ComboBox choices = new ComboBox();
        private readonly Button join = new Button();
        private readonly TrayIcon tray;
        private readonly WindowsBalloon balloon;
        private RaceApi watching;
        private CancellationTokenSource polling;
        private RaceSearch notified;
        private RaceSearch[] previous = Array.Empty<RaceSearch>();
        public event Action<RaceSearch> JoinRequested;

        public RaceAlerts(Window owner)
        {
            IsVisible = false;
            Width = owner.Width; Height = 84; FontFamily = Layout.Ui;
            Background = Layout.Rgb(23, 43, 76);
            Foreground = Brushes.White;
            var gold = Layout.Rgb(255, 208, 97);
            Children.Add(new Panel { Height = Height, Width = 6, Background = gold });
            heading.FontSize = 21; heading.FontWeight = FontWeight.Bold;
            heading.SetBounds(21, 8, 494, 31);
            detail.FontSize = 17;
            detail.Foreground = gold;
            detail.SetBounds(22, 44, 494, 30);
            choices.FontSize = 15;
            choices.SetBounds(24, 43, 464, 28);
            join.SetBounds(517, 18, 200, 48);
            join.FontSize = 17; join.FontWeight = FontWeight.Bold;
            join.Background = gold;
            join.Foreground = Background;
            join.Flat = true;

            join.Click += (s, e) =>
            {
                if (choices.SelectedItem is RaceSearch search) JoinRequested?.Invoke(search);
            };
            Children.AddRange(new Control[] { heading, detail, choices, join });

            tray = new TrayIcon { IsVisible = false, Icon = owner.Icon, ToolTipText = "SotN matchmaking" };
            void OnClick()
            {
                if (owner.WindowState == WindowState.Minimized) owner.WindowState = WindowState.Normal;
                owner.Activate();
                var target = choices.Items.Cast<RaceSearch>().FirstOrDefault(q => q.SameRules(notified));
                if (!IsVisible || target == null) return;
                choices.SelectedItem = target;
                join.Focus();
            }
            tray.Clicked += (_, _) => OnClick();
            if (OperatingSystem.IsWindows()) balloon = new WindowsBalloon(owner, OnClick);
            DetachedFromVisualTree += (s, e) => { polling?.Cancel(); balloon?.Dispose(); tray.Dispose(); };
        }

        private void HideAlert()
        {
            IsVisible = tray.IsVisible = false;
            balloon?.Dispose();
        }

        public void Watch(RaceApi client)
        {
            if (client == watching || IsDisposed) return;
            polling?.Cancel();
            watching = client;
            HideAlert();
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
                        HideAlert();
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
                HideAlert();
                return;
            }
            int total = queues.Sum(q => q.Count);
            heading.Text = total == 1 ? "A player is looking for a race" : total + " players are looking for a race";
            detail.Text = "Ranked   ·   " + queues[0].Title;
            detail.IsVisible = queues.Length == 1;
            choices.IsVisible = queues.Length > 1;
            if (changed)
            {
                var selected = choices.SelectedItem as RaceSearch;
                choices.Items.Clear();
                choices.Items.AddRange(queues);
                choices.SelectedItem = queues.FirstOrDefault(q => q.SameRules(selected)) ?? queues[0];
            }
            IsVisible = true;
            if (added.Length == 0) return;
            notified = added[0];
            try
            {
                tray.IsVisible = balloon == null;
                tray.ToolTipText = "SotN • " + heading.Text;
                string body = string.Join(", ", added.Select(q => q.Title)) + ". Open the launcher to join.";
                if (balloon != null) balloon.Show(tray.ToolTipText, body);
                else Platform.Notify(tray.ToolTipText, body);
            }
            catch (System.ComponentModel.Win32Exception) { /* The banner works without a system tray. */ }
        }
    }
}
