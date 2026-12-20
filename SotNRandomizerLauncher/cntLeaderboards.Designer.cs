namespace SotNRandomizerLauncher;

partial class cntLeaderboards
{
    private readonly Label lblPreset = new();
    private readonly ComboBox cbPreset = new();
    private readonly ComboBox cbBestBy = new();
    private readonly Label label1 = new();
    private readonly Label lblDefaultMessage = new();
    private readonly Label lblTitle = new();
    private readonly LeaderboardItem leaderboardItem5 = new();
    private readonly LeaderboardItem leaderboardItem4 = new();
    private readonly LeaderboardItem leaderboardItem3 = new();
    private readonly LeaderboardItem leaderboardItem2 = new();
    private readonly LeaderboardItem leaderboardItem1 = new();
    private readonly TopLeaderboardItem topLeaderboardItem2 = new();
    private readonly TopLeaderboardItem topLeaderboardItem3 = new();
    private readonly TopLeaderboardItem topLeaderboardItem1 = new();

    private void InitializeComponent()
    {
        lblPreset.Name = "lblPreset";
        lblPreset.Text = "Preset";
        lblPreset.Padding = new Thickness(2, 0);
        lblPreset.FontFamily = Layout.Ui;
        lblPreset.FontSize = 15;
        lblPreset.FontWeight = FontWeight.SemiBold;
        lblPreset.Foreground = Brushes.White;
        lblPreset.VerticalContentAlignment = VerticalAlignment.Center;
        lblPreset.TabIndex = 9;
        lblPreset.Place(58, 11);

        cbPreset.Name = "cbPreset";
        cbPreset.Width = 138;
        cbPreset.Height = 21;
        cbPreset.Background = Brushes.Black;
        cbPreset.Foreground = Brushes.White;
        cbPreset.TabIndex = 10;
        cbPreset.Place(16, 34);
        cbPreset.Items.AddRange(["First Castle"]);

        cbBestBy.Name = "cbBestBy";
        cbBestBy.Width = 138;
        cbBestBy.Height = 21;
        cbBestBy.Background = Brushes.Black;
        cbBestBy.Foreground = Brushes.White;
        cbBestBy.TabIndex = 12;
        cbBestBy.Place(16, 97);
        cbBestBy.Items.AddRange(["Time", "Elo"]);

        label1.Name = "label1";
        label1.Text = "Best By";
        label1.Padding = new Thickness(2, 0);
        label1.FontFamily = Layout.Ui;
        label1.FontSize = 15;
        label1.FontWeight = FontWeight.SemiBold;
        label1.Foreground = Brushes.White;
        label1.VerticalContentAlignment = VerticalAlignment.Center;
        label1.TabIndex = 11;
        label1.Place(55, 74);

        lblDefaultMessage.Name = "lblDefaultMessage";
        lblDefaultMessage.Text = "Select a Preset to \r\nsee the Leaderboards";
        lblDefaultMessage.Padding = new Thickness(2, 0);
        lblDefaultMessage.FontFamily = Layout.Ui;
        lblDefaultMessage.FontSize = 27;
        lblDefaultMessage.FontWeight = FontWeight.Bold;
        lblDefaultMessage.Foreground = Brushes.White;
        lblDefaultMessage.TextAlignment = TextAlignment.Center;
        lblDefaultMessage.TabIndex = 13;
        lblDefaultMessage.Place(435, 220);

        lblTitle.Name = "lblTitle";
        lblTitle.Text = "Bounty Hunter (by Time)";
        lblTitle.Width = 272;
        lblTitle.Height = 31;
        lblTitle.FontFamily = Layout.Ui;
        lblTitle.FontSize = 19;
        lblTitle.FontWeight = FontWeight.Bold;
        lblTitle.Foreground = Brushes.White;
        lblTitle.TextAlignment = TextAlignment.Center;
        lblTitle.IsVisible = false;
        lblTitle.TabIndex = 14;
        lblTitle.Place(454, 11);

        leaderboardItem5.Name = "leaderboardItem5";
        leaderboardItem5.Width = 828;
        leaderboardItem5.Height = 47;
        leaderboardItem5.TabIndex = 7;
        leaderboardItem5.Place(176, 465);

        leaderboardItem4.Name = "leaderboardItem4";
        leaderboardItem4.Width = 828;
        leaderboardItem4.Height = 47;
        leaderboardItem4.TabIndex = 6;
        leaderboardItem4.Place(176, 412);

        leaderboardItem3.Name = "leaderboardItem3";
        leaderboardItem3.Width = 828;
        leaderboardItem3.Height = 47;
        leaderboardItem3.TabIndex = 5;
        leaderboardItem3.Place(176, 359);

        leaderboardItem2.Name = "leaderboardItem2";
        leaderboardItem2.Width = 828;
        leaderboardItem2.Height = 47;
        leaderboardItem2.TabIndex = 4;
        leaderboardItem2.Place(176, 306);

        leaderboardItem1.Name = "leaderboardItem1";
        leaderboardItem1.Width = 828;
        leaderboardItem1.Height = 47;
        leaderboardItem1.TabIndex = 3;
        leaderboardItem1.Place(176, 253);

        topLeaderboardItem2.Name = "topLeaderboardItem2";
        topLeaderboardItem2.Width = 272;
        topLeaderboardItem2.Height = 213;
        topLeaderboardItem2.TabIndex = 2;
        topLeaderboardItem2.Place(176, 4);

        topLeaderboardItem3.Name = "topLeaderboardItem3";
        topLeaderboardItem3.Width = 272;
        topLeaderboardItem3.Height = 213;
        topLeaderboardItem3.TabIndex = 1;
        topLeaderboardItem3.Place(732, 4);

        topLeaderboardItem1.Name = "topLeaderboardItem1";
        topLeaderboardItem1.Width = 272;
        topLeaderboardItem1.Height = 213;
        topLeaderboardItem1.TabIndex = 0;
        topLeaderboardItem1.Place(454, 34);

        Width = 1007;
        Height = 532;
        Background = Artwork.Gradient(true);

        Children.AddRange([topLeaderboardItem1, topLeaderboardItem3, topLeaderboardItem2, leaderboardItem1, leaderboardItem2, leaderboardItem3, leaderboardItem4, leaderboardItem5, lblPreset, cbPreset, label1, cbBestBy, lblDefaultMessage, lblTitle]);
        cbPreset.SelectionChanged += cbPreset_SelectedIndexChanged;
        cbBestBy.SelectionChanged += cbBestBy_SelectedIndexChanged;
        topLeaderboardItem1.Loaded += topLeaderboardItem1_Load;
        this.Loaded += cntLeaderboards_Load;
        this.OnChange(IsVisibleProperty, cntLeaderboards_VisibleChanged);
    }
}
