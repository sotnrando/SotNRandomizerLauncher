using Newtonsoft.Json.Linq;
using System;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SotNRandomizerLauncher
{
    internal sealed class OnlineRaces : UserControl
    {
        private readonly TextBox server = new TextBox { Text = "http://127.0.0.1:8000" };
        private readonly TextBox name = new TextBox { MaxLength = 40 };
        private readonly TextBox key = new TextBox { UseSystemPasswordChar = true };
        private readonly Button create = new Button { Text = "Create racer" };
        private readonly Button login = new Button { Text = "Sign in" };
        private readonly CheckBox show = new CheckBox { Text = "Show private ID" };
        private readonly CheckBox remember = new CheckBox { Text = "Stay signed in on this PC", Visible = false };
        private readonly ComboBox rules = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly CheckBox debug = new CheckBox { Text = "Debug · First Dracula (unranked)" };
        private readonly CheckBox showLua = new CheckBox { Text = "Show Lua console" };
        private readonly Button standings = new Button { Text = "Season standings" };
        private readonly Button home = new Button { Text = "Back to launcher" };
        private readonly Button refresh = new Button { Text = "Refresh standings" };
        private readonly Label profile = new Label { UseMnemonic = false };
        private readonly Label leaders = new Label { UseMnemonic = false };
        private readonly Label goal = new Label();
        private readonly Button find = new Button { Text = "Find rival" };
        private readonly Button lobby = new Button { Text = "Queue in BizHawk" };
        private readonly Button stop = new Button { Text = "Cancel", Enabled = false };
        private readonly Label status = new Label { BackColor = Color.White, Padding = new Padding(10), UseMnemonic = false };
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

        public OnlineRaces(bool demo, RaceAlerts alerts)
        {
            this.alerts = alerts;
            this.demo = demo;
            if (demo)
            {
                server.Text = "http://127.0.0.1:8011";
                server.ReadOnly = true;
                debug.Checked = true;
            }
            else server.Text = RaceAccount.DefaultServer() ?? server.Text;
            Font = new Font("Segoe UI", 14, GraphicsUnit.Pixel);
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.FromArgb(240, 243, 249);
            ForeColor = Color.FromArgb(27, 39, 63);
            Size = new Size(739, 497);
            Place(new Label { Text = demo ? "Matchmaking   /   Local test" : "Matchmaking",
                Font = new Font("Segoe UI", 22, FontStyle.Bold, GraphicsUnit.Pixel) }, 18, 13, 455, 36);
            Place(home, 509, 13, 210, 34);
            Place(new Label { Text = "Server address" }, 20, 57, 172);
            Place(remember, 245, 53, 225);
            Place(server, 20, 80, 450);
            Place(new Label { Text = "New racer name" }, 20, 115, 300);
            Place(name, 20, 138, 300);
            Place(create, 330, 135, 140, 32);
            Place(new Label { Text = "Private racer ID" }, 20, 177, 160);
            Place(show, 184, 173, 146);
            Place(key, 20, 200, 300);
            Place(login, 330, 197, 140, 32);
            Place(goal, 20, 242, 460);
            rules.Items.AddRange(RaceFormat.All);
            rules.SelectedIndex = 0;
            Place(rules, 20, 267, 186);
            Place(debug, 218, 266, 263);
            Place(find, 20, 308, 130, 38);
            find.BackColor = Color.FromArgb(38, 73, 137);
            find.ForeColor = Color.White;
            find.FlatStyle = FlatStyle.Flat;
            Place(lobby, 159, 308, 180, 38);
            Place(stop, 348, 308, 122, 38);
            Place(showLua, 20, 350, 178);
            Place(new Label { Text = "Leave hidden for normal play." }, 202, 354, 270);
            Place(status, 20, 381, 450, 97);
            Place(new Label { Text = "Your season", Font = new Font(Font, FontStyle.Bold) }, 495, 62, 224);
            profile.BackColor = Color.White;
            profile.Padding = new Padding(8);
            Place(profile, 495, 86, 224, 124);
            Place(new Label { Text = "Top racers by Elo", Font = new Font(Font, FontStyle.Bold) }, 495, 220, 224);
            Place(leaders, 495, 246, 224, 144);
            standings.BackColor = Color.FromArgb(38, 73, 137);
            standings.ForeColor = Color.White;
            standings.FlatStyle = FlatStyle.Flat;
            Place(standings, 495, 399, 224, 38);
            Place(refresh, 495, 443, 224, 35);
            status.Text = "Create a racer or sign in with a private ID. Save that ID to sign in again. Only use HTTP for test accounts on a trusted network.";
            show.CheckedChanged += (s, e) => key.UseSystemPasswordChar = !show.Checked;
            server.TextChanged += (s, e) =>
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
            };
            home.Click += (s, e) => { show.Checked = false; HomeRequested?.Invoke(this, e); };
            refresh.Click += async (s, e) => await LoadStandings();
            standings.Click += async (s, e) =>
            {
                using (var view = new StandingsForm(api, Format)) view.ShowDialog(this);
                await LoadStandings();
            };
            rules.SelectedIndexChanged += async (s, e) =>
            {
                if (joining) return;
                if (Format.FirstBoss) debug.Checked = false;
                UpdateControls();
                await LoadStandings();
            };
            debug.CheckedChanged += (s, e) => UpdateGoal();
            create.Click += async (s, e) => await SignIn(true, null);
            login.Click += async (s, e) => await SignIn(false, null);
            find.Click += async (s, e) => await Run(false);
            lobby.Click += async (s, e) => await Run(true);
            stop.Click += (s, e) =>
            {
                var current = session;
                if (current.Started && !current.Submitted)
                {
                    if (MessageBox.Show(this, "Forfeit this race?", "Matchmaking", MessageBoxButtons.YesNo) != DialogResult.Yes
                        || session != current || current.Submitted) return;
                    confirmedForfeit = true;
                }
                stop.Enabled = false;
                cancel.Cancel();
            };
            Disposed += (s, e) => { warmup?.Cancel(); guest?.Dispose(); api?.Dispose(); };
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
            if (origin != null && Visible) await WakeServer(origin);
        }

        public async Task Join(RaceSearch search)
        {
            if (session != null || joining || signingIn || refreshing) return;
            joining = true;
            rules.SelectedItem = search.Format;
            debug.Checked = search.Debug;
            if (api == null)
            {
                joining = false;
                warmup?.Cancel();
                UpdateControls();
                status.Text = search.Title + " selected. Sign in or create a racer, then choose Join queue or Find rival.";
                key.Focus();
                return;
            }

            UpdateControls();
            status.Text = "Checking for a rival...";
            bool waiting = false;
            try
            {
                var queues = await api.Waiting(CancellationToken.None);
                waiting = (!search.Debug || api.Local) && (!search.Format.FirstBoss || api.HasFirstDracula)
                    && RaceSearch.Parse(queues).Any(search.SameRules);
                if (!waiting) status.Text = "That search has ended. Choose Find rival to start a new search.";
            }
            catch (Exception ex) { status.Text = "Could not check the queue. " + ex.Message; }
            finally { joining = false; }
            if (waiting) await Run(false);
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

        private void UpdateGoal()
        {
            goal.Text = debug.Checked ? "Local debug  ·  Defeat both forms of Dracula as Richter"
                : Format.FirstBoss ? "Ranked 1v1  ·  Defeat both forms of Dracula as Richter"
                : "Ranked 1v1  ·  Defeat final Dracula";
        }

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
            Controls.Add(c);
        }

        private void UpdateControls()
        {
            bool idle = session == null && !signingIn && !joining && !refreshing;
            home.Enabled = session == null && !signingIn && !joining;
            alerts.Enabled = idle;
            alerts.Watch(home.Enabled ? api ?? guest : null);
            refresh.Enabled = idle && api != null;
            standings.Enabled = idle && api?.HasStandings == true;
            if (api == null)
            {
                profile.Text = "Sign in to see your Elo, experience and placements.";
                leaders.Text = "Select a category after signing in.";
            }
            create.Enabled = server.Enabled = name.Enabled = idle && api == null;
            remember.Visible = !demo && RaceAccount.HostedOrigin(server.Text) != null;
            remember.Enabled = create.Enabled;
            key.ReadOnly = !create.Enabled;
            login.Enabled = idle;
            login.Text = api == null ? "Sign in" : "Sign out";
            rules.Enabled = idle && api != null;
            find.Enabled = lobby.Enabled = rules.Enabled && (!Format.FirstBoss || api.HasFirstDracula);
            debug.Enabled = idle && api?.Local == true && !Format.FirstBoss;
            showLua.Enabled = idle;
            UpdateGoal();
            stop.Enabled = session != null;
            stop.Text = "Cancel";
        }

        private async Task SignIn(bool register, string saved)
        {
            warmup?.Cancel();
            if (api != null)
            {
                if (!api.Local && !SaveAccount(null))
                {
                    status.Text = "Cannot remove the saved ID. Check permissions on the launcher folder in LocalAppData.";
                    return;
                }
                alerts.Watch(null);
                api.Dispose();
                api = null;
                if (guest == null) guest = new RaceApi(server.Text.Trim());
                key.Clear();
                name.Clear();
                remember.Checked = show.Checked = false;
                debug.Checked = demo && !Format.FirstBoss;
                status.Text = "Signed out.";
                UpdateControls();
                return;
            }
            string value = saved ?? (register ? name : key).Text.Trim();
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
                api = new RaceApi(server.Text.Trim());
                var user = await api.SignIn(value, register);
                if (IsDisposed) return;
                name.Text = (string)user["visual_name"];
                key.Text = (string)user["racer_id"];
                if (!api.Local) debug.Checked = false;
                status.Text = "Signed in as " + name.Text + (api.Local ? " · Local test server" : " · Hosted server")
                    + "\r\n" + (register ? "Save your private racer ID now. " : "")
                    + "Find a rival here or press J + K in the BizHawk lobby.";
                if (!api.Local && !SaveAccount(remember.Checked ? key.Text : null))
                    status.Text += "\r\nCould not save preferences. Keep your private ID.";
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
            try { RaceAccount.Save(server.Text.Trim(), id); return true; }
            catch (System.IO.IOException) { return false; }
            catch (UnauthorizedAccessException) { return false; }
            catch (System.Security.Cryptography.CryptographicException) { return false; }
        }

        private async Task Run(bool inGame)
        {
            confirmedForfeit = false;
            show.Checked = false;
            cancel = new CancellationTokenSource();
            session = new RaceSession(api, message =>
            {
                status.Text = message;
                stop.Text = session.Submitted ? "Close results" : session.Started ? "Forfeit" : "Cancel";
            }, cancel.Token, debug.Checked, Format, showLua.Checked);
            UpdateControls();
            try
            {
                status.Text = await session.Run(inGame);
            }
            catch (Exception ex)
            {
                bool cancelled = cancel.IsCancellationRequested;
                bool forfeit = cancelled && confirmedForfeit && !session.Submitted;
                stop.Enabled = false;
                status.Text = cancelled ? "Leaving..." : ex.Message;
                try
                {
                    await session.Leave(forfeit);
                    if (cancelled) status.Text = forfeit ? "Forfeited." : session.Submitted ? "Result recorded." : "Cancelled.";
                }
                catch (Exception error)
                {
                    status.Text = "Check the race at /play. " + error.Message;
                }
            }
            finally
            {
                cancel.Dispose();
                session = null;
                UpdateControls();
                await LoadStandings();
            }
        }
    }
}
