namespace SotNRandomizerLauncher;

partial class cntProfile
{
    private readonly PictureBox pbUserIcon = new();
    private readonly Label lblUsername = new();
    private readonly Label lblTwitch = new();
    private readonly Label lblBestPreset = new();
    private readonly Label lblPresetsPlayed = new();
    private readonly Label lblTotalMatches = new();
    private readonly Label label5 = new();
    private readonly Button btnShareProfile = new();
    private readonly ctnSmallMatchHistory ctnSmallMatchHistory5 = new();
    private readonly ctnSmallMatchHistory ctnSmallMatchHistory4 = new();
    private readonly ctnSmallMatchHistory ctnSmallMatchHistory3 = new();
    private readonly ctnSmallMatchHistory ctnSmallMatchHistory2 = new();
    private readonly ctnSmallMatchHistory ctnSmallMatchHistory1 = new();

    private void InitializeComponent()
    {
        pbUserIcon.Name = "pbUserIcon";
        pbUserIcon.Width = 164;
        pbUserIcon.Height = 153;
        pbUserIcon.TabIndex = 0;
        pbUserIcon.Stretch = Stretch.Fill;
        pbUserIcon.Place(63, 42);

        lblUsername.Name = "lblUsername";
        lblUsername.Text = "Crazy4Blades";
        lblUsername.Padding = new Thickness(2, 0);
        lblUsername.FontFamily = Layout.Ui;
        lblUsername.FontSize = 37;
        lblUsername.FontWeight = FontWeight.Bold;
        lblUsername.Foreground = Brushes.White;
        lblUsername.TextAlignment = TextAlignment.Center;
        lblUsername.TabIndex = 14;
        lblUsername.Place(233, 42);

        lblTwitch.Name = "lblTwitch";
        lblTwitch.Text = "Twitch: ";
        lblTwitch.Padding = new Thickness(2, 0);
        lblTwitch.FontFamily = Layout.Ui;
        lblTwitch.FontSize = 19;
        lblTwitch.FontWeight = FontWeight.Bold;
        lblTwitch.Foreground = Brushes.White;
        lblTwitch.TextAlignment = TextAlignment.Center;
        lblTwitch.TabIndex = 15;
        lblTwitch.Place(237, 92);

        lblBestPreset.Name = "lblBestPreset";
        lblBestPreset.Text = "Best Preset: ";
        lblBestPreset.Padding = new Thickness(2, 0);
        lblBestPreset.FontFamily = Layout.Ui;
        lblBestPreset.FontSize = 19;
        lblBestPreset.FontWeight = FontWeight.Bold;
        lblBestPreset.Foreground = Brushes.White;
        lblBestPreset.TextAlignment = TextAlignment.Center;
        lblBestPreset.TabIndex = 16;
        lblBestPreset.Place(237, 170);

        lblPresetsPlayed.Name = "lblPresetsPlayed";
        lblPresetsPlayed.Text = "Presets Played:";
        lblPresetsPlayed.Padding = new Thickness(2, 0);
        lblPresetsPlayed.FontFamily = Layout.Ui;
        lblPresetsPlayed.FontSize = 19;
        lblPresetsPlayed.FontWeight = FontWeight.Bold;
        lblPresetsPlayed.Foreground = Brushes.White;
        lblPresetsPlayed.VerticalContentAlignment = VerticalAlignment.Center;
        lblPresetsPlayed.TabIndex = 17;
        lblPresetsPlayed.Place(58, 216);

        lblTotalMatches.Name = "lblTotalMatches";
        lblTotalMatches.Text = "Total Matches:";
        lblTotalMatches.Padding = new Thickness(2, 0);
        lblTotalMatches.FontFamily = Layout.Ui;
        lblTotalMatches.FontSize = 19;
        lblTotalMatches.FontWeight = FontWeight.Bold;
        lblTotalMatches.Foreground = Brushes.White;
        lblTotalMatches.TextAlignment = TextAlignment.Center;
        lblTotalMatches.TabIndex = 18;
        lblTotalMatches.Place(237, 145);

        label5.Name = "label5";
        label5.Text = "Match History";
        label5.Padding = new Thickness(2, 0);
        label5.FontFamily = Layout.Ui;
        label5.FontSize = 19;
        label5.FontWeight = FontWeight.Bold;
        label5.Foreground = Brushes.White;
        label5.TextAlignment = TextAlignment.Center;
        label5.TabIndex = 19;
        label5.Place(754, 42);

        btnShareProfile.Name = "btnShareProfile";
        btnShareProfile.Text = "Share Profile";
        btnShareProfile.Width = 106;
        btnShareProfile.Height = 23;
        btnShareProfile.TabIndex = 27;
        btnShareProfile.Place(0, 506);

        ctnSmallMatchHistory5.Name = "ctnSmallMatchHistory5";
        ctnSmallMatchHistory5.Width = 314;
        ctnSmallMatchHistory5.Height = 80;
        ctnSmallMatchHistory5.FontFamily = Layout.Ui;
        ctnSmallMatchHistory5.FontSize = 12;
        ctnSmallMatchHistory5.FontWeight = FontWeight.Normal;
        ctnSmallMatchHistory5.IsVisible = false;
        ctnSmallMatchHistory5.TabIndex = 26;
        ctnSmallMatchHistory5.Place(662, 433);

        ctnSmallMatchHistory4.Name = "ctnSmallMatchHistory4";
        ctnSmallMatchHistory4.Width = 314;
        ctnSmallMatchHistory4.Height = 80;
        ctnSmallMatchHistory4.FontFamily = Layout.Ui;
        ctnSmallMatchHistory4.FontSize = 12;
        ctnSmallMatchHistory4.FontWeight = FontWeight.Normal;
        ctnSmallMatchHistory4.IsVisible = false;
        ctnSmallMatchHistory4.TabIndex = 25;
        ctnSmallMatchHistory4.Place(662, 347);

        ctnSmallMatchHistory3.Name = "ctnSmallMatchHistory3";
        ctnSmallMatchHistory3.Width = 314;
        ctnSmallMatchHistory3.Height = 80;
        ctnSmallMatchHistory3.FontFamily = Layout.Ui;
        ctnSmallMatchHistory3.FontSize = 12;
        ctnSmallMatchHistory3.FontWeight = FontWeight.Normal;
        ctnSmallMatchHistory3.IsVisible = false;
        ctnSmallMatchHistory3.TabIndex = 24;
        ctnSmallMatchHistory3.Place(662, 261);

        ctnSmallMatchHistory2.Name = "ctnSmallMatchHistory2";
        ctnSmallMatchHistory2.Width = 314;
        ctnSmallMatchHistory2.Height = 80;
        ctnSmallMatchHistory2.FontFamily = Layout.Ui;
        ctnSmallMatchHistory2.FontSize = 12;
        ctnSmallMatchHistory2.FontWeight = FontWeight.Normal;
        ctnSmallMatchHistory2.IsVisible = false;
        ctnSmallMatchHistory2.TabIndex = 23;
        ctnSmallMatchHistory2.Place(662, 175);

        ctnSmallMatchHistory1.Name = "ctnSmallMatchHistory1";
        ctnSmallMatchHistory1.Width = 314;
        ctnSmallMatchHistory1.Height = 80;
        ctnSmallMatchHistory1.FontFamily = Layout.Ui;
        ctnSmallMatchHistory1.FontSize = 12;
        ctnSmallMatchHistory1.FontWeight = FontWeight.Normal;
        ctnSmallMatchHistory1.IsVisible = false;
        ctnSmallMatchHistory1.TabIndex = 22;
        ctnSmallMatchHistory1.Place(662, 89);


        Width = 1007;
        Height = 532;
        FontFamily = Layout.Ui;
        FontSize = 12;
        FontWeight = FontWeight.Normal;
        Background = Artwork.Gradient(true);

        Children.AddRange([pbUserIcon, lblUsername, lblTwitch, lblBestPreset, lblPresetsPlayed, lblTotalMatches, label5, ctnSmallMatchHistory1, ctnSmallMatchHistory2, ctnSmallMatchHistory3, ctnSmallMatchHistory4, ctnSmallMatchHistory5, btnShareProfile]);
        this.OnChange(IsVisibleProperty, pbUserIcon_VisibleChanged);
        btnShareProfile.Click += button1_Click;
        this.Loaded += cntProfile_Load;
    }
}
