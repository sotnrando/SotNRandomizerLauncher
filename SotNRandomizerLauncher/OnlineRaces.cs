using Newtonsoft.Json.Linq;
using System;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace SotNRandomizerLauncher
{
    internal sealed class OnlineRaces : Page
    {
        private readonly TextBox server = new TextBox { Text = "http://127.0.0.1:8000" };
        private readonly TextBox name = new TextBox { MaxLength = 40 };
        private readonly TextBox key = new TextBox { UseSystemPasswordChar = true };
        private readonly Button create = new Button { Text = "Create racer" };
        private readonly Button login = new Button { Text = "Sign in" };
        private readonly CheckBox show = new CheckBox { Text = "Show private ID" };
        private readonly CheckBox remember = new CheckBox { Text = "Stay signed in on this PC", IsVisible = false };
        private readonly ComboBox rules = new ComboBox();
        private readonly Button standings = new Button { Text = "Season standings" };
        private readonly Button home = new Button { Text = "Back to launcher" };
        private readonly Button refresh = new Button { Text = "Refresh standings" };
        private readonly Label profile = new Label {  };
        private readonly Label leaders = new Label {  };
        private readonly Label goal = new Label();
        private readonly Button find = new Button { Text = "Find race" };
        private readonly Label status = new Label { Background = Brushes.White, Padding = new Thickness(10) };
        private RaceApi api;
        private RaceApi guest;
        private readonly RaceAlerts alerts;
        private bool joining;
        private RaceSession session;
        private CancellationTokenSource cancel;
        private bool signingIn;
        private bool confirmedForfeit;
        private bool refreshing;
        private readonly bool demo;
        private CancellationTokenSource warmup;
        public event EventHandler HomeRequested;

        private readonly Button account = new Button { Text = "Racer ID" };
        private readonly Button check = new Button { Text = "Check active race" };
        private readonly Button last = new Button { Text = "Last results" };
        private readonly Button abandon = new Button();
        private readonly Label identity = new Label { AutoEllipsis = true };
        private readonly Label recovery = new Label { Padding = new Thickness(9), Background = Brushes.White };
        private readonly RaceLobby lobby = new RaceLobby();
        private readonly Label privateId = new Label { Text = "Private racer ID" };
        private readonly Control[] credentials;
        private JObject active;
        private int lastRace;
        private bool accountOpen;
        private readonly DispatcherTimer timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        private DateTime deadline;

        public OnlineRaces(bool demo, RaceAlerts alerts)
        {
            this.alerts = alerts;
            this.demo = demo;
            if (demo)
            {
                server.Text = "http://127.0.0.1:8011";
                server.IsReadOnly = true;
            }
            else server.Text = RaceAccount.DefaultServer() ?? server.Text;
            FontSize = 14;
            FontFamily = Layout.Ui;
            Background = Layout.Rgb(240, 243, 249);
            Foreground = Layout.Rgb(27, 39, 63);
            Width = 739; Height = 497;
            Place(new Label { Text = demo ? "Ranked races   /   Local test" : "Ranked races",
                FontSize = 22, FontWeight = FontWeight.Bold }, 18, 13, 455, 36);
            Place(home, 509, 13, 210, 34);
            var address = new Label { Text = "Server address" };
            var newName = new Label { Text = "New racer name" };
            credentials = new Control[] { address, server, newName, name, create, privateId, show, key };
            Place(address, 20, 57, 172);
            Place(remember, 245, 53, 225);
            Place(server, 20, 80, 450);
            Place(newName, 20, 115, 300);
            Place(name, 20, 138, 300);
            Place(create, 330, 135, 140, 32);
            Place(privateId, 20, 177, 160);
            Place(show, 184, 173, 146);
            Place(key, 20, 200, 300);
            Place(login, 330, 197, 140, 32);
            Place(identity, 20, 60, 245);
            Place(account, 264, 55, 98, 32);
            Place(goal, 20, 109, 450, 45);
            rules.Items.AddRange(RaceFormat.All);
            rules.SelectedIndex = demo ? 2 : 0;
            Place(rules, 20, 161, 231);
            Place(find, 262, 155, 208, 40);
            find.Background = Layout.Rgb(38, 73, 137);
            find.Foreground = Brushes.White;
            find.Flat = true;
            Place(recovery, 20, 210, 450, 100);
            Place(check, 20, 325, 156, 36);
            Place(last, 182, 325, 140, 36);
            Place(abandon, 328, 325, 142, 36);
            Place(status, 20, 381, 450, 97);
            Place(new Label { Text = "Your season", FontWeight = FontWeight.Bold }, 495, 62, 224);
            profile.Background = Brushes.White;
            profile.Padding = new Thickness(8);
            Place(profile, 495, 86, 224, 124);
            Place(new Label { Text = "Top racers by Elo", FontWeight = FontWeight.Bold }, 495, 220, 224);
            Place(leaders, 495, 246, 224, 144);
            standings.Background = Layout.Rgb(38, 73, 137);
            standings.Foreground = Brushes.White;
            standings.Flat = true;
            Place(standings, 495, 399, 224, 38);
            Place(refresh, 495, 443, 224, 35);
            Children.Add(lobby);
            lobby.Hide();
            lobby.Ready += value => session?.SetReady(value);
            lobby.Chat += async text => { if (session != null) await session.Send(text); };
            account.Click += (s, e) => { accountOpen = !accountOpen; show.Checked = false; UpdateControls(); };
            check.Click += async (s, e) => await CheckRace();
            last.Click += async (s, e) => await Run(lastRace);
            abandon.Click += async (s, e) => await Abandon();
            timer.Tick += async (s, e) =>
            {
                RecoveryText();
                if (DateTime.UtcNow >= deadline && !joining && !signingIn && !refreshing && session == null)
                {
                    timer.Stop();
                    await CheckRace();
                }
            };
            status.Text = "Create a racer or sign in with a private ID. Save that ID to sign in again. Only use HTTP for test accounts on a trusted network.";
            show.IsCheckedChanged += (s, e) => key.UseSystemPasswordChar = !show.Checked;
            server.OnChange(TextBox.TextProperty, (s, e) =>
            {
                warmup?.Cancel();
                // Never poll a partially typed or unconfirmed address.
                alerts.Watch(null);
                guest?.Dispose();
                guest = null;
                remember.Checked = false;
                key.Clear();
                UpdateControls();
                status.Text = "Sign in with a racer ID issued by this server.";
            });
            home.Click += (s, e) => { show.Checked = false; HomeRequested?.Invoke(this, e); };
            refresh.Click += async (s, e) => await LoadStandings();
            standings.Click += async (s, e) =>
            {
                await new StandingsForm(api, Format).ShowDialog((Window)TopLevel.GetTopLevel(this));
                await LoadStandings();
            };
            rules.SelectionChanged += async (s, e) =>
            {
                if (joining) return;
                UpdateControls();
                await LoadStandings();
            };
            create.Click += async (s, e) => await SignIn(true, null);
            login.Click += async (s, e) => await SignIn(false, null);
            find.Click += async (s, e) => await Run();
            lobby.Stop.Click += (s, e) =>
            {
                var current = session;
                if (current != null && current.Started && !current.Submitted)
                {
                    if (MessageBox.Show(this, "Forfeit this race?", "Matchmaking", MessageBoxButtons.YesNo) != DialogResult.Yes
                        || session != current || current.Submitted) return;
                    confirmedForfeit = true;
                }
                lobby.Stop.IsEnabled = false;
                cancel.Cancel();
            };
            DetachedFromVisualTree += (s, e) => { timer.Stop(); warmup?.Cancel(); guest?.Dispose(); api?.Dispose(); };
            UpdateControls();
        }

        public async Task Start()
        {
            guest = new RaceApi(server.Text);
            var origin = RaceAccount.HostedOrigin(server.Text);
            var saved = origin == null ? null : RaceAccount.Restore(origin);
            if (saved != null)
            {
                remember.Checked = true;
                await SignIn(false, saved);
                return;
            }
            alerts.Watch(guest);
            if (origin != null && IsVisible) await WakeServer(origin);
        }

        public async Task Join(RaceSearch search)
        {
            if (active != null || session != null || joining || signingIn || refreshing) return;
            joining = true;
            rules.SelectedItem = search.Format;
            if (api == null)
            {
                joining = false;
                warmup?.Cancel();
                UpdateControls();
                status.Text = search.Title + " selected. Sign in or create a racer, then choose Join queue or Find race.";
                key.Focus();
                return;
            }

            UpdateControls();
            status.Text = "Checking for racers...";
            bool waiting = false;
            try
            {
                var queues = await api.Waiting(CancellationToken.None);
                waiting = (!search.Format.FirstBoss || api.HasFirstDracula)
                    && RaceSearch.Parse(queues).Any(search.SameRules);
                if (!waiting) status.Text = "That search has ended. Choose Find race to start a new search.";
            }
            catch (Exception ex) { status.Text = "Could not check the queue. " + ex.Message; }
            finally { joining = false; }
            if (waiting) await Run();
            else await LoadStandings();
        }

        private async Task WakeServer(string origin)
        {
            using (var probe = new RaceApi(origin))
            using (var source = new CancellationTokenSource())
            {
                warmup = source;
                status.Text = "Connecting to matchmaking. A sleeping server may take about a minute to start.";
                try
                {
                    await probe.Connect(source.Token);
                    if (!source.IsCancellationRequested)
                        status.Text = "Connected. Create a racer or sign in with your private racer ID.";
                }
                catch (Exception ex)
                {
                    if (!source.IsCancellationRequested) status.Text = "Server unavailable. " + ex.Message;
                }
                finally { warmup = null; }
            }
        }

        public bool CanLeave()
        {
            if (!signingIn && !joining && session == null) return true;
            status.Text = "Wait for sign-in or use the race cancellation button before leaving.";
            return false;
        }

        private RaceFormat Format => (RaceFormat)rules.SelectedItem;

        private async Task LoadStandings()
        {
            if (api == null || refreshing || IsDisposed) return;
            refreshing = true;
            UpdateControls();
            profile.Text = "Loading...";
            leaders.Text = "";
            try
            {
                if (Format.FirstBoss && !api.HasFirstDracula)
                {
                    profile.Text = "First Dracula is unavailable on this server. Ask the host to update the season.";
                    return;
                }
                JArray rows;
                if (api.HasStandings)
                {
                    var data = await api.Standings(Format, false, 0);
                    if (IsDisposed) return;
                    var score = data["player"];
                    int? position = (int?)score["position"];
                    string rank = position.HasValue ? $"#{position} of {data["total"]}   ·   {score["tier"]}"
                        : $"Unplaced   ·   {score["placements_left"]} placements left";
                    profile.Text = $"{score["rating"]} Elo   ·   Peak {score["peak"]}\r\n{rank}\r\n"
                        + $"{score["points"]} points   ·   {score["races"]} races\r\nLevel {score["level"]}   ·   {score["xp"]} XP";
                    rows = (JArray)data["rows"];
                }
                else
                {
                    // Keep the two existing ladders available during a rolling server update.
                    var data = await api.Race(HttpMethod.Get, "profile", null, CancellationToken.None);
                    var score = data["scores"].FirstOrDefault(s => (string)s["category"] == Format.Category);
                    profile.Text = $"Level {data["level"]}   ·   {data["xp"]} XP\r\n"
                        + (score == null ? "No ranked races yet." : $"{score["rating"]} Elo   ·   {score["points"]} points")
                        + "\r\nUpdate the server for full standings.";
                    rows = await api.LegacyLeaders(Format);
                }
                leaders.Text = rows.Count == 0 ? "Complete your placement races to appear here."
                    : string.Join("\r\n", rows.Select((p, i) =>
                    {
                        var player = ((string)p["name"]).Replace('\n', ' ').Replace('\r', ' ');
                        return $"{i + 1}.   {p["rating"]}   {(player.Length > 15 ? player.Substring(0, 14) + "…" : player)}";
                    }));
            }
            catch (Exception)
            {
                if (IsDisposed) return;
                if (profile.Text == "Loading...") profile.Text = "Profile unavailable.";
                leaders.Text = "Could not load standings. Try refreshing.";
            }
            finally
            {
                refreshing = false;
                if (!IsDisposed) UpdateControls();
            }
        }

        private void Place(Control c, int x, int y, int width, int height = 26)
        {
            c.SetBounds(x, y, width, height);
            Children.Add(c);
        }

        private void UpdateControls()
        {
            bool idle = session == null && !signingIn && !joining && !refreshing;
            home.IsEnabled = session == null && !signingIn && !joining;
            alerts.IsEnabled = idle;
            alerts.Watch(home.IsEnabled && active == null ? api ?? guest : null);
            refresh.IsEnabled = idle && api != null;
            standings.IsEnabled = idle && api?.HasStandings == true;
            if (api == null)
            {
                profile.Text = "Sign in to see your Elo, experience and placements.";
                leaders.Text = "Select a category after signing in.";
            }
            create.IsEnabled = server.IsEnabled = name.IsEnabled = idle && api == null;
            bool signed = api?.UserId != null;
            bool dashboard = signed && !accountOpen;
            foreach (var control in credentials) control.IsVisible = !signed;
            identity.IsVisible = account.IsVisible = signed;
            identity.Text = name.Text;
            account.IsEnabled = idle;
            account.Text = accountOpen ? "Done" : "Racer ID";
            if (accountOpen) privateId.IsVisible = key.IsVisible = show.IsVisible = true;
            remember.IsVisible = !signed && !demo && RaceAccount.HostedOrigin(server.Text) != null;
            remember.IsEnabled = create.IsEnabled;
            key.IsReadOnly = !create.IsEnabled;
            login.IsEnabled = idle;
            login.Text = signed ? "Sign out" : "Sign in";
            if (signed) login.SetBounds(368, 55, 102, 32);
            else login.SetBounds(330, 197, 140, 32);
            rules.IsVisible = goal.IsVisible = find.IsVisible = recovery.IsVisible = check.IsVisible = dashboard;
            rules.IsEnabled = idle && active == null;
            check.IsEnabled = last.IsEnabled = abandon.IsEnabled = idle;
            last.IsVisible = dashboard && lastRace > 0 && active == null;
            bool final = active != null && RaceSession.Final(active, api.UserId);
            bool running = (string)active?["status"] == "STARTED";
            bool automatic = (string)(active?["options"] as JObject)?["automation"] == "bizhawk";
            abandon.IsVisible = dashboard && active != null && !final;
            abandon.Text = running ? "Forfeit" : (bool?)active?["roster_locked"] == true ? "Cancel race" : "Leave lobby";
            find.Text = active == null ? "Find race" : final ? "View results" : running ? "Reconnect" : "Rejoin lobby";
            find.IsEnabled = idle && signed && (active == null ? !Format.FirstBoss || api.HasFirstDracula : automatic);
            goal.Text = Format.FirstBoss ? "First Dracula   ·   Defeat both forms as Richter\r\nVanilla with dialogue and cutscene skips"
                : Format.Safe ? "Safe   ·   Defeat final Dracula\r\nEveryone plays the same randomized seed."
                : "Any%   ·   Defeat final Dracula\r\nVanilla with dialogue and cutscene skips";
            RecoveryText();
        }

        private void RecoveryText()
        {
            if (active == null)
            {
                recovery.Text = "Find a race to open a shared lobby. Chat and wait for more racers, then choose Ready to launch together.\r\n\r\nDisconnected? Check active race to rejoin or forfeit.";
                return;
            }
            string title = $"Race #{active["race_id"]}   ·   {active["preset_code"]}\r\n";
            if ((string)(active["options"] as JObject)?["automation"] != "bizhawk")
                recovery.Text = title + "Continue this race on the server’s /play page.";
            else if (RaceSession.Final(active, api.UserId))
                recovery.Text = title + ((bool)active["pending_review"] ? "Results awaiting organizer approval." : "Result submitted. Follow the race in View results.");
            else if ((string)active["status"] == "WAITING")
                recovery.Text = title + "Rejoin to continue. Leaving after everyone is ready cancels the race for everyone.";
            else
            {
                int left = Math.Max(0, (int)(deadline - DateTime.UtcNow).TotalSeconds);
                recovery.Text = title + (left > 0 ? $"Reconnect within {left / 60}:{left % 60:00} or forfeit. The clock keeps running.\r\n"
                    + "A new game starts from the beginning on the same seed." : "Reconnect time expired. Check active race for the result.");
            }
        }

        private async Task CheckRace()
        {
            joining = true;
            UpdateControls();
            try
            {
                var recoveryState = await api.Race(HttpMethod.Get, "recovery", null, CancellationToken.None);
                lastRace = (int?)recoveryState["last_race_id"] ?? 0;
                var race = recoveryState["active"] as JObject;
                active = race;
                timer.Stop();
                if (race == null) return;
                var format = RaceFormat.All.FirstOrDefault(f => f.Category == (string)race["category"] && f.Preset == (string)race["preset_code"]);
                if (format != null) rules.SelectedItem = format;
                var me = race["results"].Single(p => (string)p["user"]["user_id"] == api.UserId);
                if ((string)race["status"] == "STARTED" && !RaceSession.Final(race, api.UserId))
                {
                    deadline = DateTime.UtcNow + ((DateTime)me["last_seen"] - (DateTime)race["server_time"]) + TimeSpan.FromSeconds((int)recoveryState["grace_seconds"]);
                    if (deadline > DateTime.UtcNow) timer.Start();
                }
            }
            catch (Exception ex) { status.Text = "Could not check active race. " + ex.Message; }
            finally { joining = false; UpdateControls(); }
        }

        private async Task Abandon()
        {
            if (MessageBox.Show(this, $"{abandon.Text} for race #{active["race_id"]}?", "Ranked race",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            joining = true;
            UpdateControls();
            try
            {
                if ((string)active["status"] == "STARTED")
                {
                    await RaceSession.Forfeit(api, active);
                    status.Text = "Forfeit recorded.";
                }
                else
                {
                    await api.Race(HttpMethod.Delete, "?race_id=" + active["race_id"], null, CancellationToken.None);
                    status.Text = "Left lobby.";
                }
            }
            catch (Exception ex) { status.Text = ex.Message; }
            await CheckRace();
            await LoadStandings();
        }

        private async Task SignIn(bool register, string saved)
        {
            warmup?.Cancel();
            if (api != null)
            {
                if (!api.Local && !SaveAccount(null))
                {
                    status.Text = "Cannot remove the saved ID. Check your account storage permissions.";
                    return;
                }
                alerts.Watch(null);
                api.Dispose();
                api = null;
                if (guest == null) guest = new RaceApi((server.Text ?? "").Trim());
                key.Clear();
                name.Clear();
                remember.Checked = show.Checked = false;
                accountOpen = false;
                active = null;
                lastRace = 0;
                timer.Stop();
                status.Text = "Signed out.";
                UpdateControls();
                return;
            }
            string value = saved ?? ((register ? name : key).Text ?? "").Trim();
            if (value.Length == 0)
            {
                status.Text = register ? "Choose a new racer name." : "Enter your private racer ID.";
                return;
            }
            signingIn = true;
            UpdateControls();
            status.Text = "Connecting... A sleeping host may take about a minute to start.";
            try
            {
                api = new RaceApi((server.Text ?? "").Trim());
                var user = await api.SignIn(value, register);
                if (IsDisposed) return;
                name.Text = (string)user["visual_name"];
                key.Text = (string)user["racer_id"];
                accountOpen = false;
                status.Text = "Signed in as " + name.Text + (api.Local ? " · Local test server" : " · Hosted server")
                    + "\r\n" + (register ? "Open Racer ID to save your private login. " : "")
                    + "Choose a category and Find race.";
                if (!api.Local && !SaveAccount(remember.Checked ? key.Text : null))
                    status.Text += "\r\nCould not save preferences. Keep your private ID.";
                await CheckRace();
                await LoadStandings();
            }
            catch (Exception ex)
            {
                api?.Dispose();
                api = null;
                status.Text = "Connection failed. " + ex.Message;
            }
            finally
            {
                signingIn = false;
                if (!IsDisposed) UpdateControls();
            }
        }

        private bool SaveAccount(string id)
        {
            try { RaceAccount.Save((server.Text ?? "").Trim(), id); return true; }
            catch (System.IO.IOException) { return false; }
            catch (UnauthorizedAccessException) { return false; }
            catch (System.Security.Cryptography.CryptographicException) { return false; }
        }

        private async Task Run(int resultsId = 0)
        {
            if (session != null || api == null) return;
            confirmedForfeit = false;
            show.Checked = false;
            timer.Stop();
            cancel = new CancellationTokenSource();
            lobby.Reset();
            lobby.Show();
            lobby.ZIndex = 1;
            lobby.Stop.Focus();
            joining = true;
            UpdateControls();
            try
            {
                var race = resultsId == 0 ? active : await api.Race(HttpMethod.Get, "race/" + resultsId, null, cancel.Token);
                var format = race == null ? Format : RaceFormat.All.Single(f => f.Category == (string)race["category"]);
                session = new RaceSession(api, lobby, cancel.Token, format);
                await session.Run(race);
            }
            catch (Exception ex)
            {
                if (!cancel.IsCancellationRequested)
                {
                    status.Text = ex.Message;
                    MessageBox.Show(this, ex.Message, "Matchmaking", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else if (session != null)
                {
                    try
                    {
                        await session.Leave(confirmedForfeit);
                        status.Text = session.Submitted ? "Results closed." : confirmedForfeit ? "Forfeit recorded." : "Search or lobby cancelled.";
                    }
                    catch (Exception error) { status.Text = "Check active race. " + error.Message; }
                }
            }
            finally
            {
                cancel.Dispose();
                session = null;
                lobby.Hide();
                active = null;
                await CheckRace();
                await LoadStandings();
            }
        }
    }
}
