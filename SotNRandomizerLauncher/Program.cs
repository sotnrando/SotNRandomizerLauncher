using System;
using System.Linq;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Themes.Simple;

namespace SotNRandomizerLauncher;

internal static class Program
{
    [STAThread]
    public static int Main(string[] args) => AppBuilder.Configure<LauncherApp>()
        .UsePlatformDetect().StartWithClassicDesktopLifetime(args, ShutdownMode.OnMainWindowClose);
}

public sealed class LauncherApp : Application
{
    public override void Initialize()
    {
        Styles.Add(new SimpleTheme());
        RequestedThemeVariant = Avalonia.Styling.ThemeVariant.Light;
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var args = desktop.Args ?? [];
            if (args is ["--updated", var directory, var old] && int.TryParse(old, out int previous))
                SelfUpdate.Cleanup(directory, previous);
            desktop.MainWindow = args is ["--apply-update", var id] && int.TryParse(id, out int pid)
                ? SelfUpdate.Apply(pid) : new frmMain(args.Contains("--online"), args.Contains("--demo"));
        }
        base.OnFrameworkInitializationCompleted();
    }
}
