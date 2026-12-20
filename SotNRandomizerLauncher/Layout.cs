global using Avalonia;
global using Avalonia.Controls;
global using Avalonia.Input;
global using Avalonia.Input.Platform;
global using Avalonia.Layout;
global using Avalonia.Media;
global using Avalonia.Media.Imaging;
global using Avalonia.Platform.Storage;
global using Avalonia.Threading;
using Avalonia.Controls.Templates;
using Avalonia.Controls.Presenters;
using Avalonia.Platform;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SotNRandomizerLauncher;

internal static class Artwork
{
    private static readonly Dictionary<string, Bitmap> Cache = new();

    public static Bitmap Get(string name)
    {
        if (!Cache.TryGetValue(name, out var image))
        {
            using var stream = AssetLoader.Open(new Uri($"avares://SotNRandomizerLauncher/Resources/{name}"));
            Cache[name] = image = new Bitmap(stream);
        }
        return image;
    }

    public static ImageBrush Gradient(bool stretch)
    {
        var image = Get("gradient.png");
        var brush = new ImageBrush(image) { Stretch = Stretch.Fill };
        if (!stretch)
        {
            brush.TileMode = TileMode.Tile;
            brush.DestinationRect = new RelativeRect(0, 0, image.PixelSize.Width, image.PixelSize.Height, RelativeUnit.Absolute);
        }
        return brush;
    }
}

// The artwork and controls share the original 96-DPI coordinate system.
// Avalonia scales the entire surface at the monitor's device scale.
internal static class Layout
{
    public static IBrush Rgb(byte red, byte green, byte blue) => new SolidColorBrush(Color.FromRgb(red, green, blue));
    public static FontFamily Sans => new(OperatingSystem.IsWindows() ? "Microsoft Sans Serif" : "Liberation Sans, DejaVu Sans");
    public static FontFamily Ui => new(OperatingSystem.IsWindows() ? "Segoe UI" : "Segoe UI, Carlito, Liberation Sans, DejaVu Sans");

    public static void Place(this Control control, double x, double y)
    {
        Canvas.SetLeft(control, x);
        Canvas.SetTop(control, y);
    }

    public static void SetBounds(this Control control, double x, double y, double width, double height)
    {
        control.Place(x, y);
        control.Width = width;
        control.Height = height;
    }

    public static void OnChange(this Control control, AvaloniaProperty property, EventHandler handler)
    {
        control.PropertyChanged += (_, e) =>
        {
            if (e.Property == property) handler(control, EventArgs.Empty);
        };
    }

    public static void Hide(this Control control) => control.IsVisible = false;
    public static void Show(this Control control) => control.IsVisible = true;
    public static void AddRange(this ItemCollection items, IEnumerable<object> source)
    {
        foreach (var item in source) items.Add(item);
    }
}

public class LauncherWindow : Window
{
    private readonly Canvas surface = new();
    protected Controls Children => surface.Children;
    internal bool IsDisposed { get; private set; }

    public LauncherWindow()
    {
        Content = surface;
        CanResize = false;
        CanMaximize = false;
        FontFamily = Layout.Sans;
        FontSize = 11;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        using var icon = AssetLoader.Open(new Uri("avares://SotNRandomizerLauncher/Captykure.ico"));
        Icon = new WindowIcon(icon);
        Closed += (_, _) => IsDisposed = true;
    }

    public void ShowModal() => Dialogs.Wait(ShowDialog<object>(Dialogs.Owner));
}

public class Page : Canvas
{
    public double FontSize { get => GetValue(TextBlock.FontSizeProperty); set => SetValue(TextBlock.FontSizeProperty, value); }
    public FontFamily FontFamily { get => GetValue(TextBlock.FontFamilyProperty); set => SetValue(TextBlock.FontFamilyProperty, value); }
    public FontWeight FontWeight { get => GetValue(TextBlock.FontWeightProperty); set => SetValue(TextBlock.FontWeightProperty, value); }
    public IBrush Foreground { get => GetValue(TextBlock.ForegroundProperty); set => SetValue(TextBlock.ForegroundProperty, value); }
    internal bool IsDisposed { get; private set; }
    public Page()
    {
        ClipToBounds = true;
        DetachedFromVisualTree += (_, _) => IsDisposed = true;
    }
}

internal sealed class GroupFrame : Page
{
    public string Caption { get; set; }
    public GroupFrame()
    {
        var line = new Outline(this) { IsHitTestVisible = false };
        Children.Add(line);
        SizeChanged += (_, e) => { line.Width = e.NewSize.Width; line.Height = e.NewSize.Height; };
    }

    private sealed class Outline(GroupFrame owner) : Control
    {
        public override void Render(DrawingContext context)
        {
            base.Render(context);
            var title = new FormattedText(owner.Caption ?? "", System.Globalization.CultureInfo.CurrentCulture,
                FlowDirection.LeftToRight, new Typeface(owner.FontFamily, FontStyle.Normal, owner.FontWeight), owner.FontSize, owner.Foreground);
            var pen = new Pen(Brushes.Gainsboro, 1);
            double y = Math.Floor(title.Height / 2) + .5, right = Bounds.Width - .5, bottom = Bounds.Height - .5;
            context.DrawLine(pen, new Point(.5, y), new Point(7, y));
            context.DrawLine(pen, new Point(11 + title.Width, y), new Point(right, y));
            context.DrawLine(pen, new Point(.5, y), new Point(.5, bottom));
            context.DrawLine(pen, new Point(.5, bottom), new Point(right, bottom));
            context.DrawLine(pen, new Point(right, y), new Point(right, bottom));
            context.DrawText(title, new Point(9, 0));
        }
    }
}

internal class Label : Border
{
    private readonly TextBlock body = new() { TextWrapping = TextWrapping.Wrap, VerticalAlignment = VerticalAlignment.Top };
    public Label() { Child = body; ClipToBounds = true; }
    public string Text { get => body.Text; set => body.Text = value; }
    public double FontSize { get => body.FontSize; set => body.FontSize = value; }
    public FontWeight FontWeight { get => body.FontWeight; set => body.FontWeight = value; }
    public FontFamily FontFamily { get => body.FontFamily; set => body.FontFamily = value; }
    public IBrush Foreground { get => body.Foreground; set => body.Foreground = value; }
    public TextAlignment TextAlignment { set => body.TextAlignment = value; }
    public VerticalAlignment VerticalContentAlignment { set => body.VerticalAlignment = value; }
    public bool AutoEllipsis { set { if (value) { body.TextWrapping = TextWrapping.NoWrap; body.TextTrimming = TextTrimming.CharacterEllipsis; } } }
}

internal sealed class LinkLabel : Label
{
    public LinkLabel()
    {
        ((TextBlock)Child).TextDecorations = TextDecorations.Underline;
        Cursor = new Cursor(StandardCursorType.Hand);
        Foreground = Brushes.Blue;
    }
}

internal class Button : Avalonia.Controls.Button
{
    private readonly TextBlock caption = new() { TextAlignment = TextAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
    private static readonly IBrush Face = Brush.Parse("#fcfcfc");
    private static readonly IBrush Edge = Brush.Parse("#cfcfcf");
    public string Text { get => caption.Text; set => caption.Text = value; }
    public IImage Image
    {
        set => Content = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6,
            Children = { caption, new Image { Source = value, Width = 40, Height = 40, Stretch = Stretch.Uniform } } };
    }
    public bool Flat { get; set; }

    public Button()
    {
        Content = caption;
        Foreground = Brushes.Black;
        HorizontalContentAlignment = HorizontalAlignment.Center;
        VerticalContentAlignment = VerticalAlignment.Center;
        Template = new FuncControlTemplate<Button>((button, scope) =>
        {
            var border = new Border { Child = new ContentPresenter
            {
                Content = button.Content, HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            }};
            void Paint()
            {
                bool hot = button.IsPointerOver && button.IsEffectivelyEnabled;
                border.Margin = new Thickness(Flat ? 0 : 1);
                border.CornerRadius = new CornerRadius(Flat ? 0 : 4);
                border.Background = button.IsPressed ? Flat ? Brushes.Brown : Brush.Parse("#cce4f7")
                    : hot ? Flat ? Brushes.IndianRed : Brush.Parse("#e5f1fb")
                    : !button.IsEffectivelyEnabled && !Flat ? Brush.Parse("#f9f9f9")
                    : button.Background ?? (Flat ? Brushes.Transparent : Face);
                border.BorderBrush = hot || button.IsFocused ? Brushes.DodgerBlue : Edge;
                border.BorderThickness = new Thickness(Flat ? 0 : 1);
                caption.Foreground = button.IsEffectivelyEnabled ? button.Foreground : Brush.Parse("#a1a1a1");
            }
            Paint();
            button.PropertyChanged += (_, e) =>
            {
                if (e.Property == IsPointerOverProperty || e.Property == IsPressedProperty || e.Property == IsFocusedProperty
                    || e.Property == IsEffectivelyEnabledProperty || e.Property == BackgroundProperty || e.Property == ForegroundProperty)
                    Paint();
            };
            return border;
        });
    }
    public void PerformClick() { if (IsEffectivelyEnabled) OnClick(); }
}

internal enum CheckState { Unchecked, Checked, Indeterminate }

internal sealed class CheckBox : Avalonia.Controls.CheckBox
{
    public string Text { get => (string)Content; set => Content = value; }
    public bool Checked { get => IsChecked == true; set => IsChecked = value; }
    public CheckState CheckState => IsChecked switch { true => CheckState.Checked, false => CheckState.Unchecked, _ => CheckState.Indeterminate };
    public bool RightCheck { get; set; }
    public CheckBox()
    {
        Template = new FuncControlTemplate<CheckBox>((box, _) =>
        {
            var mark = new TextBlock { FontSize = 11, Foreground = Brushes.Black, FontWeight = FontWeight.Bold,
                HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
            var square = new Border { Child = mark, Width = 13, Height = 13, Background = Brushes.White,
                BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(2), BorderBrush = Brushes.Gray, VerticalAlignment = VerticalAlignment.Center };
            var text = new TextBlock { Text = Text, VerticalAlignment = VerticalAlignment.Center };
            var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 4, Background = Brushes.Transparent };
            row.Children.Add(RightCheck ? text : square);
            row.Children.Add(RightCheck ? square : text);
            void Paint()
            {
                mark.Text = IsChecked switch { true => "✓", false => "", null => "■" };
                square.BorderBrush = IsPointerOver || IsFocused ? Brushes.DodgerBlue : Brushes.Gray;
                row.Opacity = IsEffectivelyEnabled ? 1 : .5;
                text.Text = Text;
            }
            Paint();
            box.PropertyChanged += (_, e) =>
            {
                if (e.Property == IsCheckedProperty || e.Property == ContentProperty || e.Property == IsFocusedProperty
                    || e.Property == IsPointerOverProperty || e.Property == IsEffectivelyEnabledProperty) Paint();
            };
            return row;
        });
    }
}

internal sealed class ComboBox : Avalonia.Controls.ComboBox
{
    protected override Type StyleKeyOverride => typeof(Avalonia.Controls.ComboBox);
    public new string Text => SelectedItem?.ToString() ?? "";
    public int FindStringExact(string name) => Items.Cast<object>().ToList().FindIndex(x => x.ToString() == name);
    public ComboBox()
    {
        Padding = new Thickness(3, 0);
        MinHeight = 0;
        VerticalContentAlignment = VerticalAlignment.Center;
        TemplateApplied += (_, _) =>
        {
            foreach (var arrow in Avalonia.VisualTree.VisualExtensions.GetVisualDescendants(this).OfType<Avalonia.Controls.Shapes.Path>())
                arrow.Fill = Foreground;
        };
    }
}

internal sealed class TextBox : Avalonia.Controls.TextBox
{
    protected override Type StyleKeyOverride => typeof(Avalonia.Controls.TextBox);
    public TextBox()
    {
        Padding = new Thickness(3, 0);
        MinHeight = 0;
        VerticalContentAlignment = VerticalAlignment.Center;
        Text = "";
        this.OnChange(IsReadOnlyProperty, (_, _) =>
        {
            if (IsReadOnly && Background == null) Background = Brush.Parse("#f0f0f0");
        });
    }
    public bool UseSystemPasswordChar { set => PasswordChar = value ? '●' : '\0'; }
}

internal sealed class PictureBox : Border
{
    private readonly Image picture = new() { Stretch = Stretch.None };
    private readonly Image underlay = new() { Stretch = Stretch.Fill };
    public PictureBox()
    {
        Child = new Grid { Children = { underlay, picture } };
        ClipToBounds = true;
        RenderOptions.SetBitmapInterpolationMode(this, BitmapInterpolationMode.None);
    }
    public IImage Image { set => picture.Source = value; }
    public IImage BackgroundImage { set => underlay.Source = value; }
    public Stretch Stretch { set => picture.Stretch = value; }
}

internal sealed class LauncherTabs : Page
{
    private readonly StackPanel headers = new() { Orientation = Orientation.Horizontal };
    public List<Page> TabPages { get; } = new();
    public LauncherTabs() { Children.Add(headers); }
    public void AddPage(string header, Page content)
    {
        var button = new Button { Text = header, Height = 24 };
        button.Width = Math.Ceiling(new FormattedText(header, System.Globalization.CultureInfo.CurrentCulture,
            FlowDirection.LeftToRight, new Typeface(Layout.Ui, FontStyle.Normal, FontWeight), FontSize, Brushes.Black).Width) + 16;
        headers.Children.Add(button);
        TabPages.Add(content);
        content.Place(4, 24);
        Children.Add(content);
        void SelectPage()
        {
            for (int i = 0; i < TabPages.Count; i++)
            {
                bool selected = TabPages[i] == content;
                TabPages[i].IsVisible = selected;
                ((Button)headers.Children[i]).Background = selected ? Brushes.White : Brushes.Gainsboro;
            }
        }
        button.Click += (_, _) => SelectPage();
        content.IsVisible = TabPages.Count == 1;
        if (content.IsVisible) SelectPage();
    }
}
