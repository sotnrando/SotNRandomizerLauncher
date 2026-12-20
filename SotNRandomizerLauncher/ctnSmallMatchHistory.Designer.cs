namespace SotNRandomizerLauncher;

partial class ctnSmallMatchHistory
{
    private readonly Label lblPlace = new();
    private readonly Label lblTime = new();
    private readonly Label lblEloChange = new();
    private readonly Label lblPreset = new();
    private readonly Label lblMatchType = new();
    private readonly Label lblDate = new();
    private readonly PictureBox pbPresetImage = new();

    private void InitializeComponent()
    {
        lblPlace.Name = "lblPlace";
        lblPlace.Text = "1st Place";
        lblPlace.Padding = new Thickness(2, 0);
        lblPlace.FontFamily = Layout.Ui;
        lblPlace.FontSize = 19;
        lblPlace.FontWeight = FontWeight.Bold;
        lblPlace.Foreground = Brushes.SandyBrown;
        lblPlace.TabIndex = 1;
        lblPlace.Place(78, 3);

        lblTime.Name = "lblTime";
        lblTime.Text = "Time: 00:49:00";
        lblTime.Padding = new Thickness(2, 0);
        lblTime.FontFamily = Layout.Ui;
        lblTime.FontSize = 12;
        lblTime.FontWeight = FontWeight.Bold;
        lblTime.Foreground = Brushes.White;
        lblTime.TabIndex = 2;
        lblTime.Place(80, 47);

        lblEloChange.Name = "lblEloChange";
        lblEloChange.Text = "Elo Change: -60";
        lblEloChange.Padding = new Thickness(2, 0);
        lblEloChange.FontFamily = Layout.Ui;
        lblEloChange.FontSize = 12;
        lblEloChange.FontWeight = FontWeight.Bold;
        lblEloChange.Foreground = Brushes.White;
        lblEloChange.TabIndex = 3;
        lblEloChange.Place(80, 62);

        lblPreset.Name = "lblPreset";
        lblPreset.Text = "Preset: Bounty Hunter";
        lblPreset.Padding = new Thickness(2, 0);
        lblPreset.FontFamily = Layout.Ui;
        lblPreset.FontSize = 12;
        lblPreset.FontWeight = FontWeight.Bold;
        lblPreset.Foreground = Brushes.White;
        lblPreset.TabIndex = 4;
        lblPreset.Place(80, 32);

        lblMatchType.Name = "lblMatchType";
        lblMatchType.Text = "Ranked Race";
        lblMatchType.Width = 89;
        lblMatchType.Height = 15;
        lblMatchType.FontFamily = Layout.Ui;
        lblMatchType.FontSize = 12;
        lblMatchType.FontWeight = FontWeight.Bold;
        lblMatchType.Foreground = Brushes.White;
        lblMatchType.TextAlignment = TextAlignment.Center;
        lblMatchType.TabIndex = 5;
        lblMatchType.Place(225, 47);

        lblDate.Name = "lblDate";
        lblDate.Text = "2024-12-26";
        lblDate.Padding = new Thickness(2, 0);
        lblDate.FontFamily = Layout.Ui;
        lblDate.FontSize = 12;
        lblDate.FontWeight = FontWeight.Bold;
        lblDate.Foreground = Brushes.White;
        lblDate.TabIndex = 6;
        lblDate.Place(233, 62);

        pbPresetImage.Name = "pbPresetImage";
        pbPresetImage.Width = 69;
        pbPresetImage.Height = 74;
        pbPresetImage.TabIndex = 0;
        pbPresetImage.Stretch = Stretch.Fill;
        pbPresetImage.Place(3, 3);


        Width = 314;
        Height = 80;
        FontFamily = Layout.Ui;
        FontSize = 12;
        FontWeight = FontWeight.Normal;

        Children.AddRange([pbPresetImage, lblPlace, lblTime, lblEloChange, lblPreset, lblMatchType, lblDate]);
        lblDate.Tapped += label6_Click;
        pbPresetImage.Tapped += pbPresetImage_Click;
        this.Loaded += ctnSmallMatchHistory_Load;
    }
}
