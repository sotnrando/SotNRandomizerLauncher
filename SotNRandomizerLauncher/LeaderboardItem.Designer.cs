namespace SotNRandomizerLauncher;

partial class LeaderboardItem
{
    private readonly PictureBox pbUserIcon = new();
    private readonly Label lblPosition = new();
    private readonly Label lblPlayerName = new();
    private readonly Label lblPlayerTitle = new();
    private readonly Label lblTime = new();
    private readonly LinkLabel lblSeed = new();

    private void InitializeComponent()
    {
        pbUserIcon.Name = "pbUserIcon";
        pbUserIcon.Width = 47;
        pbUserIcon.Height = 47;
        pbUserIcon.TabIndex = 0;
        pbUserIcon.Stretch = Stretch.Fill;
        pbUserIcon.Place(77, 0);

        lblPosition.Name = "lblPosition";
        lblPosition.Text = "#1";
        lblPosition.Width = 36;
        lblPosition.Height = 31;
        lblPosition.FontFamily = Layout.Ui;
        lblPosition.FontSize = 19;
        lblPosition.FontWeight = FontWeight.Black;
        lblPosition.Foreground = Brushes.White;
        lblPosition.TextAlignment = TextAlignment.Center;
        lblPosition.VerticalContentAlignment = VerticalAlignment.Center;
        lblPosition.TabIndex = 4;
        lblPosition.Place(3, 8);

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
        lblPlayerName.TabIndex = 5;
        lblPlayerName.Place(130, 0);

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
        lblPlayerTitle.TabIndex = 6;
        lblPlayerTitle.Place(132, 25);

        lblTime.Name = "lblTime";
        lblTime.Text = "HH:MM:SS";
        lblTime.Width = 172;
        lblTime.Height = 31;
        lblTime.FontFamily = Layout.Ui;
        lblTime.FontSize = 19;
        lblTime.FontWeight = FontWeight.Black;
        lblTime.Foreground = Brushes.White;
        lblTime.TextAlignment = TextAlignment.Center;
        lblTime.VerticalContentAlignment = VerticalAlignment.Center;
        lblTime.TabIndex = 7;
        lblTime.Place(392, 9);

        lblSeed.Name = "lblSeed";
        lblSeed.Text = "Seed: Preset-Seed";
        lblSeed.Width = 255;
        lblSeed.Height = 23;
        lblSeed.FontFamily = Layout.Ui;
        lblSeed.FontSize = 13;
        lblSeed.FontWeight = FontWeight.Bold;
        lblSeed.Foreground = Brushes.IndianRed;
        lblSeed.TextAlignment = TextAlignment.Center;
        lblSeed.VerticalContentAlignment = VerticalAlignment.Center;
        lblSeed.IsVisible = false;
        lblSeed.TabIndex = 9;
        lblSeed.Place(573, 13);

        Width = 828;
        Height = 47;

        Children.AddRange([lblSeed, pbUserIcon, lblPosition, lblPlayerName, lblPlayerTitle, lblTime]);
        lblPlayerTitle.Tapped += lblPlayerTitle_Click;
        lblSeed.Tapped += lblSeed_LinkClicked;
        this.Loaded += LeaderboardItem_Load;
    }
}
