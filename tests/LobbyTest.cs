using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Threading;
using Avalonia.VisualTree;
using SotNRandomizerLauncher;
using Button = SotNRandomizerLauncher.Button;
using TextBox = Avalonia.Controls.TextBox;

// Run against an isolated local SotNAPI instance, without any game installation.
internal static class LobbyTest
{
    public static void Run(string address)
    {
        if (!Uri.TryCreate(address, UriKind.Absolute, out var uri) || uri.Host != "127.0.0.1" || uri.Scheme != "http")
            throw new ArgumentException("Expected a local test server.");
        LauncherClient.DeleteAppConfig("Track1Path");
        var first = Open("RacerOne");
        var second = Open("RacerTwo");
        try
        {
            foreach (var window in new[] { first, second })
            {
                Wait(() => Find(window, "Find race") != null, "signed in");
                Click(window, "Find race");
                Wait(() => Lobby(window).IsEffectivelyVisible, "search lobby visible without game setup");
            }
            foreach (var window in new[] { first, second })
                Wait(() => Find(window, "Ready") != null, "matched lobby");
            Click(first, "Ready");
            Wait(() => Find(first, "Configure") != null, "missing game setup handled inside lobby");
            Wait(() => Lobby(first).GetVisualDescendants().OfType<TextBlock>()
                .Any(t => t.Text?.Contains("both game tracks") == true), "setup message visible");
            Click(first, "Leave lobby");
            Wait(() => Find(first, "Find race") != null, "leave lobby");
        }
        finally
        {
            first.Close();
            second.Close();
        }

        Window Open(string racer)
        {
            var window = new Window { Width = 739, Height = 497 };
            var page = new OnlineRaces(true, new RaceAlerts(window));
            window.Content = page;
            window.Show();
            Dispatcher.UIThread.RunJobs();
            var inputs = page.Children.OfType<TextBox>().ToArray();
            inputs[0].Text = address;
            inputs[1].Text = racer;
            Click(window, "Create racer");
            return window;
        }
    }

    private static RaceLobby Lobby(Window window) => window.GetVisualDescendants().OfType<RaceLobby>().Single();

    private static Button Find(Window window, string text) =>
        window.GetVisualDescendants().OfType<Button>().SingleOrDefault(b =>
            b.IsEffectivelyVisible && b.IsEffectivelyEnabled && b.Text == text);

    private static void Click(Window window, string text)
    {
        Dispatcher.UIThread.RunJobs();
        window.UpdateLayout();
        var button = Find(window, text) ?? throw new Exception("Missing button " + text);
        var point = button.TranslatePoint(new Point(button.Width / 2, button.Height / 2), window).Value;
        window.MouseDown(point, Avalonia.Input.MouseButton.Left);
        window.MouseUp(point, Avalonia.Input.MouseButton.Left);
        Dispatcher.UIThread.RunJobs();
    }

    private static void Wait(Func<bool> check, string action)
    {
        var until = DateTime.UtcNow.AddSeconds(12);
        while (!check())
        {
            Dispatcher.UIThread.RunJobs();
            if (DateTime.UtcNow > until) throw new TimeoutException(action);
            Thread.Sleep(15);
        }
        Console.WriteLine("OK " + action);
    }
}
