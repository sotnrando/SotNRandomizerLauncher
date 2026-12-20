namespace SotNRandomizerLauncher;

partial class TopLeaderboardItem
{
    private readonly GroupFrame groupBox1 = new();
    private readonly Label lblTime = new();
    private readonly Label lblPosition = new();
    private readonly Label lblPlayerTitle = new();
    private readonly Label lblPlayerName = new();
    private readonly PictureBox pbUserIcon = new();
    private readonly LinkLabel lblSeed = new();

    private void InitializeComponent()
    {
        groupBox1.Name = "groupBox1";
        groupBox1.Width = 269;
        groupBox1.Height = 207;
        groupBox1.TabIndex = 0;
        groupBox1.Place(2, 2);

        lblTime.Name = "lblTime";
        lblTime.Text = "HH:MM:SS";
        lblTime.Width = 257;
        lblTime.Height = 31;
        lblTime.FontFamily = Layout.Ui;
        lblTime.FontSize = 19;
        lblTime.FontWeight = FontWeight.Black;
        lblTime.Foreground = Brushes.White;
        lblTime.TextAlignment = TextAlignment.Center;
        lblTime.VerticalContentAlignment = VerticalAlignment.Center;
        lblTime.TabIndex = 4;
        lblTime.Place(6, 150);

        lblPosition.Name = "lblPosition";
        lblPosition.Text = "#1";
        lblPosition.Width = 257;
        lblPosition.Height = 31;
        lblPosition.FontFamily = Layout.Ui;
        lblPosition.FontSize = 19;
        lblPosition.FontWeight = FontWeight.Black;
        lblPosition.Foreground = Brushes.White;
        lblPosition.TextAlignment = TextAlignment.Center;
        lblPosition.VerticalContentAlignment = VerticalAlignment.Center;
        lblPosition.TabIndex = 3;
        lblPosition.Place(6, 119);

        lblPlayerTitle.Name = "lblPlayerTitle";
        lblPlayerTitle.Text = "Player Title";
        lblPlayerTitle.Width = 257;
        lblPlayerTitle.Height = 22;
        lblPlayerTitle.FontFamily = Layout.Ui;
        lblPlayerTitle.FontSize = 13;
        lblPlayerTitle.FontWeight = FontWeight.SemiBold;
        lblPlayerTitle.Foreground = Brushes.White;
        lblPlayerTitle.TextAlignment = TextAlignment.Center;
        lblPlayerTitle.VerticalContentAlignment = VerticalAlignment.Center;
        lblPlayerTitle.TabIndex = 2;
        lblPlayerTitle.Place(6, 97);

        lblPlayerName.Name = "lblPlayerName";
        lblPlayerName.Text = "Player Name";
        lblPlayerName.Width = 257;
        lblPlayerName.Height = 23;
        lblPlayerName.FontFamily = Layout.Ui;
        lblPlayerName.FontSize = 19;
        lblPlayerName.FontWeight = FontWeight.Bold;
        lblPlayerName.Foreground = Brushes.White;
        lblPlayerName.TextAlignment = TextAlignment.Center;
        lblPlayerName.VerticalContentAlignment = VerticalAlignment.Center;
        lblPlayerName.TabIndex = 1;
        lblPlayerName.Place(6, 72);

        pbUserIcon.Name = "pbUserIcon";
        pbUserIcon.Width = 56;
        pbUserIcon.Height = 50;
        pbUserIcon.TabIndex = 0;
        pbUserIcon.Stretch = Stretch.Fill;
        pbUserIcon.Place(107, 19);

        lblSeed.Name = "lblSeed";
        lblSeed.Text = "Seed: preset-seed";
        lblSeed.Width = 269;
        lblSeed.Height = 23;
        lblSeed.FontFamily = Layout.Ui;
        lblSeed.FontSize = 13;
        lblSeed.FontWeight = FontWeight.Bold;
        lblSeed.Foreground = Brushes.IndianRed;
        lblSeed.TextAlignment = TextAlignment.Center;
        lblSeed.IsVisible = false;
        lblSeed.TabIndex = 5;
        lblSeed.Place(1, 181);

        Width = 272;
        Height = 213;

        groupBox1.Children.AddRange([pbUserIcon, lblPlayerName, lblPlayerTitle, lblPosition, lblTime, lblSeed]);
        Children.AddRange([groupBox1]);
        lblPosition.Tapped += lblPosition_Click;
        lblPlayerTitle.Tapped += label2_Click;
        pbUserIcon.Tapped += pbUserIcon_Click;
        lblSeed.Tapped += lblSeed_LinkClicked;
        this.Loaded += TopLeaderboardItem_Load;
    }
}
