using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Threading;
using Avalonia.VisualTree;
using SotNRandomizerLauncher;

AppBuilder.Configure<LauncherApp>().UseSkia().UseHeadless(new AvaloniaHeadlessPlatformOptions
{
    UseHeadlessDrawing = false
}).SetupWithoutStarting();

if (args is ["--lobby", var address])
{
    LobbyTest.Run(address);
    return;
}

var root = AppContext.BaseDirectory;
var presets = Path.Combine(root, "Randomizer");
Directory.CreateDirectory(presets);
File.Copy(Path.Combine(root, "baseFiles", "preset-data.json"), Path.Combine(presets, "preset-data.json"), true);
LauncherClient.SetAppConfig(new Dictionary<string, string>
{
    ["RandomizerPath"] = root,
    ["LastPreset"] = "Safe",
    ["TournamentModeQoLWarning"] = "Shown",
    ["Track1Path"] = "A & B.bin"
});
Assert(LauncherClient.GetConfigValue("Track1Path") == "A & B.bin", "settings round trip");

void Assert(bool value, string test)
{
    if (!value) throw new Exception(test);
    Console.WriteLine("OK " + test);
}

void Render(Window window, string name)
{
    window.Show();
    Dispatcher.UIThread.RunJobs();
    window.UpdateLayout();
    using var frame = window.CaptureRenderedFrame();
    Assert(frame != null && frame.PixelSize.Width == (int)window.Width, name);
    frame.Save(Path.Combine(root, name + ".png"), new Avalonia.Media.Imaging.PngBitmapEncoderOptions());
}

foreach (bool online in new[] { false, true })
{
    var main = new frmMain(online, true);
    // Render the real surface without starting account polling or contacting release servers.
    var content = main.Content;
    main.Content = null;
    var host = new Window { Width = main.Width, Height = main.Height, Content = content,
        FontFamily = main.FontFamily, FontSize = main.FontSize, Background = main.Background };
    Render(host, online ? "matchmaking" : "home");
    if (!online)
    {
        var match = host.GetVisualDescendants().OfType<SotNRandomizerLauncher.Button>().Single(c => c.Text == "Matchmaking");
        match.PerformClick();
        Assert(host.GetVisualDescendants().OfType<OnlineRaces>().Single().IsVisible, "matchmaking navigation");
    }
    host.Close();
}

foreach (var view in new LauncherWindow[] { new frmConfigure(), new frmImport(new frmConfigure()), new frmSkinSelection(),
    new frmAreaRandoOptions(), new frmDownload(), new frmTutorials(), new frmExcludeSongs(), new frmUploadPlayerId(),
    new frmChaosMode(), new frmRandomizer(true), new frmPresetList() })
{
    Render(view, view.GetType().Name);
    if (view is frmRandomizer)
    {
        var controls = view.GetVisualDescendants().OfType<Control>().ToArray();
        Assert(controls.OfType<Avalonia.Controls.CheckBox>().Count() >= 60, "randomizer checkboxes");
        Assert(controls.OfType<Avalonia.Controls.CheckBox>().Count(c => c.IsChecked == null) == 7, "tri-state defaults");
        Assert(controls.OfType<Avalonia.Controls.ComboBox>().Single(c => c.Name == "cbPreset").SelectedItem?.ToString() == "Safe", "saved preset");
        var tabs = controls.OfType<LauncherTabs>().Single(t => t.Name == "tabOptions");
        foreach (var tab in tabs.GetVisualDescendants().OfType<SotNRandomizerLauncher.Button>().Where(b => b.Parent is StackPanel).ToArray())
        {
            tab.PerformClick();
            Dispatcher.UIThread.RunJobs();
            Assert(tabs.TabPages.Count(p => p.IsVisible) == 1, tab.Text);
        }
        var check = controls.OfType<Avalonia.Controls.CheckBox>().Single(c => c.Name == "cbCustomComplexity");
        check.IsChecked = true;
        Assert(controls.OfType<Avalonia.Controls.ComboBox>().Single(c => c.Name == "cbComplexity").SelectedIndex == 0, "complexity default");
        check.IsChecked = false;
    }
    view.Close();
}
var lobby = new RaceLobby { FontFamily = Layout.Ui, FontSize = 14, Foreground = Avalonia.Media.Brushes.Black };
lobby.Reset();
lobby.UpdateRace(Newtonsoft.Json.Linq.JObject.Parse("""
    {"results":[{"user":{"user_id":"a","visual_name":"Test"},"is_ready":true,"player_ranked_score":1200,
    "is_finished":false,"is_forfeited":false,"is_loaded":false,"season_races":5}],"chat":[],
    "race_id":123,"pending_review":false,"status":"WAITING","roster_locked":false}
    """), RaceFormat.All[0], "a");
var room = new Window { Content = lobby, Width = 739, Height = 497 };
Render(room, "lobby");
Assert(lobby.Stop.Text == "Leave lobby", "lobby actions");
room.Close();
Integration.Run(args);
