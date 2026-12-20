using Newtonsoft.Json.Linq;
using System;
using System.Threading.Tasks;

namespace SotNRandomizerLauncher
{
    internal sealed class StandingsForm : LauncherWindow
    {
        private static readonly IBrush Navy = Layout.Rgb(27, 44, 75);
        private static readonly IBrush Blue = Layout.Rgb(41, 85, 157);
        private readonly RaceApi api;
        private readonly Label season, identity, footer;
        private readonly Label[] values = new Label[4], notes = new Label[4];
        private readonly Label[,] cells = new Label[7, 6];
        private readonly ComboBox category, order;
        private readonly Button previous, next, mine, refresh;
        private int offset, myOffset;

        private T Add<T>(T control, int x, int y, int w, int h) where T : Control
        {
            control.SetBounds(x, y, w, h);
            Children.Add(control);
            return control;
        }

        private Label Caption(string text, int x, int y, int w, int h, int size, IBrush ink, IBrush fill, bool bold = false)
        {
            return Add(new Label
            {
                Text = text, AutoEllipsis = true, Foreground = ink, Background = fill,
                FontSize = size, FontWeight = bold ? FontWeight.Bold : FontWeight.Normal,
                Padding = new Thickness(10, 0, 2, 0), VerticalContentAlignment = VerticalAlignment.Center
            }, x, y, w, h);
        }

        public StandingsForm(RaceApi api, RaceFormat selected)
        {
            this.api = api;
            Title = "Season standings";
            FontFamily = Layout.Ui;
            FontSize = 14;
            Width = 772; Height = 525;
            Background = Layout.Rgb(239, 243, 249);
            Foreground = Navy;
            Caption("Season standings", 0, 0, 270, 54, 23, Brushes.White, Navy, true);
            season = Caption("", 270, 0, 502, 54, 15, Brushes.White, Navy);
            identity = Caption("", 6, 59, 365, 34, 15, Navy, Background, true);
            category = Add(new ComboBox(), 376, 65, 201, 28);
            category.Items.AddRange(RaceFormat.All);
            category.SelectedItem = selected;
            order = Add(new ComboBox(), 585, 65, 171, 28);
            order.Items.AddRange(new[] { "Sort by Elo", "Sort by points" });
            order.SelectedIndex = 0;
            var headings = new[] { "Elo", "Elo standing", "Season points", "Ranked races" };
            for (int i = 0; i < 4; i++)
            {
                int x = 16 + i * 187;
                Caption(headings[i], x, 102, 179, 26, 14, Navy, Brushes.White, true);
                values[i] = Caption("", x, 128, 179, 34, 24, Blue, Brushes.White, true);
                notes[i] = Caption("", x, 162, 179, 27, 13, Navy, Brushes.White);
            }
            string[] columns = { "Place", "Racer", "Tier", "Elo", "Points", "Races" };
            int[] widths = { 76, 257, 137, 90, 91, 89 };
            int left = 16;
            for (int j = 0; j < columns.Length; j++)
            {
                Caption(columns[j], left, 203, widths[j], 30, 14, Brushes.White, Navy, true);
                for (int i = 0; i < 7; i++)
                    cells[i, j] = Caption("", left, 233 + i * 31, widths[j], 31, 14, Navy, Brushes.White);
                left += widths[j];
            }
            footer = Caption("", 6, 453, 750, 26, 14, Navy, Background);
            previous = Add(new Button { Text = "Previous" }, 16, 482, 108, 32);
            next = Add(new Button { Text = "Next" }, 128, 482, 93, 32);
            mine = Add(new Button { Text = "My position" }, 225, 482, 129, 32);
            refresh = Add(new Button { Text = "Refresh" }, 509, 482, 110, 32);
            var back = Add(new Button { Text = "Back to races", IsCancel = true }, 623, 482, 133, 32);
            back.Click += (_, _) => Close();
            Opened += async (s, e) => await LoadPage(0);
            category.SelectionChanged += async (s, e) => await LoadPage(0);
            order.SelectionChanged += async (s, e) => await LoadPage(0);
            previous.Click += async (s, e) => await LoadPage(offset - 7);
            next.Click += async (s, e) => await LoadPage(offset + 7);
            mine.Click += async (s, e) => await LoadPage(myOffset);
            refresh.Click += async (s, e) => await LoadPage(offset);
        }

        private async Task LoadPage(int start)
        {
            offset = Math.Max(0, start);
            bool points = order.SelectedIndex == 1;
            string position = points ? "points_position" : "position";
            previous.IsEnabled = next.IsEnabled = mine.IsEnabled = refresh.IsEnabled = category.IsEnabled = order.IsEnabled = false;
            footer.Text = "Loading standings…";
            foreach (var label in values) label.Text = "";
            foreach (var note in notes) note.Text = "";
            foreach (var cell in cells) cell.Text = "";
            try
            {
                var data = await api.Standings((RaceFormat)category.SelectedItem, points, offset);
                if (IsDisposed) return;
                var player = data["player"];
                int total = (int)data["total"];
                int? place = (int?)player[position];
                int? change = (int?)player["change"];
                season.Text = $"{data["season"]}    /    Ends {DateTime.Parse((string)data["ends"]):dd MMM yyyy}";
                identity.Text = $"{player["name"]}    ·    Level {player["level"]}    ·    {player["xp"]} XP";
                values[0].Text = player["rating"].ToString();
                notes[0].Text = $"Peak {player["peak"]}" + (change.HasValue ? $"   ·   Last {change.Value:+0;-0;0}" : "");
                values[1].Text = place.HasValue ? $"#{player["position"]} of {total}" : "Unplaced";
                notes[1].Text = (string)player["tier"] ?? "Provisional Elo";
                values[2].Text = player["points"].ToString();
                notes[2].Text = place.HasValue ? $"#{player["points_position"]} by points" : "Awaiting placement";
                values[3].Text = player["races"].ToString();
                notes[3].Text = place.HasValue ? "Placements complete" : $"{player["placements_left"]} placements left";
                int i = 0;
                foreach (var row in data["rows"])
                {
                    bool me = (string)row["user_id"] == api.UserId;
                    var name = ((string)row["name"]).Replace('\r', ' ').Replace('\n', ' ');
                    string[] rowText = { "#" + row[position], (me ? "You  ·  " : "") + name, (string)row["tier"],
                        (string)row["rating"], (string)row["points"], (string)row["races"] };
                    for (int j = 0; j < rowText.Length; j++)
                    {
                        cells[i, j].Background = me ? Layout.Rgb(203, 229, 255)
                            : i % 2 == 0 ? Brushes.White : Layout.Rgb(247, 249, 252);
                        cells[i, j].Text = rowText[j];
                    }
                    i++;
                }
                footer.Text = total == 0 ? $"No placed racers yet. Complete {data["placements"]} ranked races to qualify."
                    : $"{offset + 1}–{offset + i} of {total} racers    ·    " + (points
                        ? "10 points per ranked finish. Elo breaks ties." : "Ordered by current season Elo.");
                myOffset = ((place ?? 1) - 1) / 7 * 7;
                mine.IsEnabled = place.HasValue && offset != myOffset;
                previous.IsEnabled = offset > 0;
                next.IsEnabled = offset + i < total;
            }
            catch (Exception)
            {
                if (!IsDisposed) footer.Text = "Standings unavailable. Refresh or check the matchmaking server version.";
            }
            finally
            {
                if (!IsDisposed) refresh.IsEnabled = category.IsEnabled = order.IsEnabled = true;
            }
        }
    }
}
