using System;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Controls.ApplicationLifetimes;

namespace SotNRandomizerLauncher;

internal static class Dialogs
{
    private static IClassicDesktopStyleApplicationLifetime Desktop =>
        Application.Current.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime ?? throw new InvalidOperationException("Desktop lifetime required.");
    public static Window Owner => Desktop.Windows.LastOrDefault(w => w.IsActive)
        ?? Desktop.Windows.LastOrDefault(w => w.IsVisible) ?? Desktop.MainWindow;

    public static void Exit() => Desktop.Shutdown();

    // Keep synchronous decisions in the original setup and race state machines
    // while allowing input, paint and network continuations in modal windows.
    public static T Wait<T>(Task<T> task)
    {
        if (!task.IsCompleted && Dispatcher.UIThread.CheckAccess())
        {
            var frame = new DispatcherFrame();
            task.GetAwaiter().OnCompleted(() => frame.Continue = false);
            Dispatcher.UIThread.PushFrame(frame);
        }
        return task.GetAwaiter().GetResult();
    }

    public static string Folder(string title) =>
        Wait(Owner.StorageProvider.OpenFolderPickerAsync(new() { Title = title })).FirstOrDefault()?.TryGetLocalPath();

    public static async Task<string> FileAsync(string title, string ext, string suggestion, string last)
    {
        var provider = Owner.StorageProvider;
        var folder = string.IsNullOrEmpty(last) ? null : await provider.TryGetFolderFromPathAsync(last);
        var type = new FilePickerFileType(ext.ToUpperInvariant() + " files") { Patterns = ["*." + ext, "*." + ext.ToUpperInvariant()] };
        if (suggestion == null)
        {
            var paths = await provider.OpenFilePickerAsync(new() { Title = title, SuggestedStartLocation = folder,
                FileTypeFilter = [type], AllowMultiple = false });
            return paths.FirstOrDefault()?.TryGetLocalPath();
        }
        var file = await provider.SaveFilePickerAsync(new() { Title = title, SuggestedStartLocation = folder,
            SuggestedFileName = suggestion, DefaultExtension = ext, FileTypeChoices = [type], ShowOverwritePrompt = true });
        return file?.TryGetLocalPath();
    }
}

internal enum DialogResult { Cancel, Yes, No, OK }
internal enum MessageBoxButtons { OK, OKCancel, YesNo }
internal enum MessageBoxIcon { Information, Question, Error, Warning, Hand, Exclamation, Asterisk }

internal static class MessageBox
{
    public static DialogResult Show(Control owner, string message, string title, MessageBoxButtons buttons = MessageBoxButtons.OK, MessageBoxIcon icon = MessageBoxIcon.Information)
        => Show(message, title, buttons, icon);

    public static DialogResult Show(string message, string title = "SotN Randomizer Launcher",
        MessageBoxButtons buttons = MessageBoxButtons.OK, MessageBoxIcon icon = MessageBoxIcon.Information)
    {
        if (!Dispatcher.UIThread.CheckAccess())
            return Dispatcher.UIThread.Invoke(() => Show(message, title, buttons, icon));
        var actions = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, HorizontalAlignment = HorizontalAlignment.Right };
        var dialog = new Window
        {
            Title = title, CanResize = false, Width = 440, SizeToContent = SizeToContent.Height,
            WindowStartupLocation = WindowStartupLocation.CenterOwner, ShowInTaskbar = false, FontFamily = Layout.Ui,
            Content = new StackPanel
            {
                Margin = new Thickness(18), Spacing = 20,
                Children =
                {
                    new TextBlock { Text = message, TextWrapping = TextWrapping.Wrap,
                        Foreground = icon == MessageBoxIcon.Error ? Brushes.DarkRed : Brushes.Black },
                    actions
                }
            }
        };
        bool question = buttons == MessageBoxButtons.YesNo;
        void Add(DialogResult choice)
        {
            var button = new Button { Text = choice.ToString(), Width = 83, Height = 27, IsDefault = actions.Children.Count == 0 };
            button.Click += (_, _) => dialog.Close(choice);
            actions.Children.Add(button);
        }
        Add(question ? DialogResult.Yes : DialogResult.OK);
        if (buttons != MessageBoxButtons.OK) Add(question ? DialogResult.No : DialogResult.Cancel);
        var result = Dialogs.Wait(dialog.ShowDialog<DialogResult>(Dialogs.Owner));
        return question && result == DialogResult.Cancel ? DialogResult.No : result;
    }
}
