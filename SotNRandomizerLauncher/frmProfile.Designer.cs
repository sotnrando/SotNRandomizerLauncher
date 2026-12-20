namespace SotNRandomizerLauncher;

partial class frmProfile
{
    private readonly cntLeaderboards cntLeaderboards1 = new();
    private readonly Button btnReturn = new();
    private readonly Button btnPlayerProfile = new();
    private readonly Button btnLeaderboards = new();
    private readonly cntProfile cntProfile1 = new();

    private void InitializeComponent()
    {
        cntLeaderboards1.Name = "cntLeaderboards1";
        cntLeaderboards1.Width = 1007;
        cntLeaderboards1.Height = 532;
        cntLeaderboards1.Background = Artwork.Gradient(true);
        cntLeaderboards1.IsVisible = false;
        cntLeaderboards1.TabIndex = 0;
        cntLeaderboards1.Place(0, 32);

        btnReturn.Name = "btnReturn";
        btnReturn.Text = "Back to Launcher";
        btnReturn.Width = 126;
        btnReturn.Height = 27;
        btnReturn.FontFamily = Layout.Ui;
        btnReturn.FontSize = 11;
        btnReturn.FontWeight = FontWeight.Normal;
        btnReturn.TabIndex = 1;
        btnReturn.Place(873, 2);

        btnPlayerProfile.Name = "btnPlayerProfile";
        btnPlayerProfile.Text = "Player Profile";
        btnPlayerProfile.Width = 158;
        btnPlayerProfile.Height = 27;
        btnPlayerProfile.FontFamily = Layout.Ui;
        btnPlayerProfile.FontSize = 13;
        btnPlayerProfile.FontWeight = FontWeight.Bold;
        btnPlayerProfile.Foreground = Brushes.White;
        btnPlayerProfile.Flat = true;
        btnPlayerProfile.TabIndex = 3;
        btnPlayerProfile.Place(12, 1);

        btnLeaderboards.Name = "btnLeaderboards";
        btnLeaderboards.Text = "Racing Leaderboards";
        btnLeaderboards.Width = 158;
        btnLeaderboards.Height = 27;
        btnLeaderboards.FontFamily = Layout.Ui;
        btnLeaderboards.FontSize = 13;
        btnLeaderboards.FontWeight = FontWeight.Bold;
        btnLeaderboards.Foreground = Brushes.White;
        btnLeaderboards.Flat = true;
        btnLeaderboards.TabIndex = 4;
        btnLeaderboards.Place(176, 1);

        cntProfile1.Name = "cntProfile1";
        cntProfile1.Width = 1007;
        cntProfile1.Height = 532;
        cntProfile1.FontFamily = Layout.Ui;
        cntProfile1.FontSize = 12;
        cntProfile1.FontWeight = FontWeight.Normal;
        cntProfile1.Background = Artwork.Gradient(true);
        cntProfile1.IsVisible = false;
        cntProfile1.TabIndex = 5;
        cntProfile1.Place(0, 32);

        Title = "Profile - Racing Leaderboards";
        Width = 1006;
        Height = 564;
        Background = Brushes.Black;

        Children.AddRange([cntProfile1, cntLeaderboards1, btnReturn, btnPlayerProfile, btnLeaderboards]);
        cntLeaderboards1.Loaded += cntLeaderboards1_Load;
        btnReturn.Click += btnReturn_Click;
        btnPlayerProfile.Click += btnPpfFile_Click;
        btnLeaderboards.Click += button1_Click;
        this.Opened += frmProfile_Load;
    }
}
