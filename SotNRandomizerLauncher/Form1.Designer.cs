namespace SotNRandomizerLauncher;

partial class frmMain
{
    private readonly GroupFrame grpNews = new();
    private readonly LinkLabel lblWeekSeed = new();
    private readonly Label lblEventSubtext = new();
    private readonly Label label2 = new();
    private readonly Label lblNextEvent = new();
    private readonly Button btnTutorials = new();
    private readonly Button btnConfigure = new();
    private readonly GroupFrame grpOptions = new();
    private readonly Button button1 = new();
    private readonly Button btnPlaceholder = new();
    private readonly GroupFrame grpTools = new();
    private readonly PictureBox pbBizhawk = new();
    private readonly PictureBox pbLiveSplit = new();
    private readonly PictureBox pbRandoTools = new();
    private readonly Label lblBizhawk = new();
    private readonly Label lblLivesplit = new();
    private readonly Label lblRandoTools = new();
    private readonly Button btnUpdateBizhawk = new();
    private readonly Button btnUpdateLiveSplit = new();
    private readonly Button btnUpdateRandoTools = new();
    private readonly Button btnPlay = new();
    private readonly GroupFrame grpSeed = new();
    private readonly Label lblStatus = new();
    private readonly ProgressBar pgbRandomizing = new();
    private readonly Label lblSelectedSeed = new();
    private readonly Button btnPpfFile = new();
    private readonly Label lblPlayLastSeed = new();
    private readonly Label lblOfflineMode = new();
    private readonly Label label1 = new();
    private readonly Button btnReloadSkin = new();
    private readonly Button btnRandomizer = new();
    private readonly Label lblVersion = new();
    private readonly Label lblCore = new();
    private readonly GroupFrame groupBox1 = new();
    private readonly Button button2 = new();

    private void InitializeComponent()
    {
        grpNews.Name = "grpNews";
        grpNews.Caption = "News";
        grpNews.Width = 444;
        grpNews.Height = 100;
        grpNews.FontFamily = Layout.Ui;
        grpNews.FontSize = 11;
        grpNews.FontWeight = FontWeight.Bold;
        grpNews.Foreground = Brushes.White;
        grpNews.TabIndex = 0;
        grpNews.Place(15, 12);

        lblWeekSeed.Name = "lblWeekSeed";
        lblWeekSeed.Text = "Seed Not Available";
        lblWeekSeed.Padding = new Thickness(2, 0);
        lblWeekSeed.FontFamily = Layout.Ui;
        lblWeekSeed.FontSize = 16;
        lblWeekSeed.FontWeight = FontWeight.Bold;
        lblWeekSeed.Foreground = Brushes.IndianRed;
        lblWeekSeed.TabIndex = 3;
        lblWeekSeed.Place(157, 69);

        lblEventSubtext.Name = "lblEventSubtext";
        lblEventSubtext.Text = "Event info not available\r\n";
        lblEventSubtext.Width = 331;
        lblEventSubtext.Height = 28;
        lblEventSubtext.TabIndex = 2;
        lblEventSubtext.Place(107, 39);

        label2.Name = "label2";
        label2.Text = "Seed of the Week: ";
        label2.Padding = new Thickness(2, 0);
        label2.FontFamily = Layout.Ui;
        label2.FontSize = 16;
        label2.FontWeight = FontWeight.Bold;
        label2.TabIndex = 1;
        label2.Place(14, 69);

        lblNextEvent.Name = "lblNextEvent";
        lblNextEvent.Text = "Next Event: Event title not available";
        lblNextEvent.Padding = new Thickness(2, 0);
        lblNextEvent.FontFamily = Layout.Ui;
        lblNextEvent.FontSize = 16;
        lblNextEvent.FontWeight = FontWeight.Bold;
        lblNextEvent.TabIndex = 0;
        lblNextEvent.Place(14, 18);

        btnTutorials.Name = "btnTutorials";
        btnTutorials.Text = "Tutorials";
        btnTutorials.Width = 164;
        btnTutorials.Height = 29;
        btnTutorials.FontFamily = Layout.Ui;
        btnTutorials.FontSize = 11;
        btnTutorials.FontWeight = FontWeight.Normal;
        btnTutorials.TabIndex = 1;
        btnTutorials.Place(552, 17);

        btnConfigure.Name = "btnConfigure";
        btnConfigure.Text = "Settings";
        btnConfigure.Width = 164;
        btnConfigure.Height = 29;
        btnConfigure.FontFamily = Layout.Ui;
        btnConfigure.FontSize = 11;
        btnConfigure.FontWeight = FontWeight.Normal;
        btnConfigure.TabIndex = 2;
        btnConfigure.Place(552, 83);

        grpOptions.Name = "grpOptions";
        grpOptions.Caption = "Community and Tools";
        grpOptions.Width = 189;
        grpOptions.Height = 152;
        grpOptions.FontFamily = Layout.Ui;
        grpOptions.FontSize = 11;
        grpOptions.FontWeight = FontWeight.Bold;
        grpOptions.Foreground = Brushes.White;
        grpOptions.TabIndex = 3;
        grpOptions.Place(538, 138);

        button1.Name = "button1";
        button1.Text = "Profile and Leaderboards";
        button1.Width = 164;
        button1.Height = 29;
        button1.FontFamily = Layout.Ui;
        button1.FontSize = 11;
        button1.FontWeight = FontWeight.Normal;
        button1.Foreground = Brushes.Black;
        button1.TabIndex = 12;
        button1.Place(14, 65);

        btnPlaceholder.Name = "btnPlaceholder";
        btnPlaceholder.Text = "Replay Viewer";
        btnPlaceholder.Width = 164;
        btnPlaceholder.Height = 29;
        btnPlaceholder.FontFamily = Layout.Ui;
        btnPlaceholder.FontSize = 11;
        btnPlaceholder.FontWeight = FontWeight.Normal;
        btnPlaceholder.Foreground = Brushes.Black;
        btnPlaceholder.TabIndex = 11;
        btnPlaceholder.Place(14, 21);

        grpTools.Name = "grpTools";
        grpTools.Caption = "Tool Versions";
        grpTools.Width = 444;
        grpTools.Height = 152;
        grpTools.FontFamily = Layout.Ui;
        grpTools.FontSize = 11;
        grpTools.FontWeight = FontWeight.Bold;
        grpTools.Foreground = Brushes.White;
        grpTools.TabIndex = 7;
        grpTools.Place(15, 138);

        pbBizhawk.Name = "pbBizhawk";
        pbBizhawk.Width = 30;
        pbBizhawk.Height = 30;
        pbBizhawk.Image = Artwork.Get("v_update.png");
        pbBizhawk.TabIndex = 12;
        pbBizhawk.Place(210, 109);

        pbLiveSplit.Name = "pbLiveSplit";
        pbLiveSplit.Width = 30;
        pbLiveSplit.Height = 30;
        pbLiveSplit.Image = Artwork.Get("v_update.png");
        pbLiveSplit.TabIndex = 11;
        pbLiveSplit.Place(210, 65);

        pbRandoTools.Name = "pbRandoTools";
        pbRandoTools.Width = 30;
        pbRandoTools.Height = 30;
        pbRandoTools.Image = Artwork.Get("v_update.png");
        pbRandoTools.TabIndex = 10;
        pbRandoTools.Place(210, 20);

        lblBizhawk.Name = "lblBizhawk";
        lblBizhawk.Text = "Bizhawk v1.4.3";
        lblBizhawk.Padding = new Thickness(2, 0);
        lblBizhawk.FontFamily = Layout.Ui;
        lblBizhawk.FontSize = 13;
        lblBizhawk.FontWeight = FontWeight.Bold;
        lblBizhawk.TabIndex = 9;
        lblBizhawk.Place(15, 115);

        lblLivesplit.Name = "lblLivesplit";
        lblLivesplit.Text = "LiveSplit v1.8.2";
        lblLivesplit.Padding = new Thickness(2, 0);
        lblLivesplit.FontFamily = Layout.Ui;
        lblLivesplit.FontSize = 13;
        lblLivesplit.FontWeight = FontWeight.Bold;
        lblLivesplit.TabIndex = 8;
        lblLivesplit.Place(15, 70);

        lblRandoTools.Name = "lblRandoTools";
        lblRandoTools.Text = "SotN Rando Tools v1.9";
        lblRandoTools.Padding = new Thickness(2, 0);
        lblRandoTools.FontFamily = Layout.Ui;
        lblRandoTools.FontSize = 13;
        lblRandoTools.FontWeight = FontWeight.Bold;
        lblRandoTools.TabIndex = 7;
        lblRandoTools.Place(15, 26);

        btnUpdateBizhawk.Name = "btnUpdateBizhawk";
        btnUpdateBizhawk.Text = "Up to Date";
        btnUpdateBizhawk.Width = 182;
        btnUpdateBizhawk.Height = 29;
        btnUpdateBizhawk.FontFamily = Layout.Ui;
        btnUpdateBizhawk.FontSize = 11;
        btnUpdateBizhawk.FontWeight = FontWeight.Normal;
        btnUpdateBizhawk.Foreground = Brushes.Black;
        btnUpdateBizhawk.IsEnabled = false;
        btnUpdateBizhawk.TabIndex = 6;
        btnUpdateBizhawk.Place(246, 110);

        btnUpdateLiveSplit.Name = "btnUpdateLiveSplit";
        btnUpdateLiveSplit.Text = "Up to Date";
        btnUpdateLiveSplit.Width = 182;
        btnUpdateLiveSplit.Height = 29;
        btnUpdateLiveSplit.FontFamily = Layout.Ui;
        btnUpdateLiveSplit.FontSize = 11;
        btnUpdateLiveSplit.FontWeight = FontWeight.Normal;
        btnUpdateLiveSplit.Foreground = Brushes.Black;
        btnUpdateLiveSplit.IsEnabled = false;
        btnUpdateLiveSplit.TabIndex = 5;
        btnUpdateLiveSplit.Place(246, 65);

        btnUpdateRandoTools.Name = "btnUpdateRandoTools";
        btnUpdateRandoTools.Text = "Up to Date";
        btnUpdateRandoTools.Width = 182;
        btnUpdateRandoTools.Height = 29;
        btnUpdateRandoTools.FontFamily = Layout.Ui;
        btnUpdateRandoTools.FontSize = 11;
        btnUpdateRandoTools.FontWeight = FontWeight.Normal;
        btnUpdateRandoTools.Foreground = Brushes.Black;
        btnUpdateRandoTools.IsEnabled = false;
        btnUpdateRandoTools.TabIndex = 4;
        btnUpdateRandoTools.Place(246, 21);

        btnPlay.Name = "btnPlay";
        btnPlay.Text = "Play";
        btnPlay.Width = 189;
        btnPlay.Height = 95;
        btnPlay.FontFamily = Layout.Ui;
        btnPlay.FontSize = 48;
        btnPlay.FontWeight = FontWeight.Bold;
        btnPlay.Background = Brushes.WhiteSmoke;
        btnPlay.Foreground = Brushes.Black;
        btnPlay.IsEnabled = false;
        btnPlay.TabIndex = 7;
        btnPlay.Place(538, 371);

        grpSeed.Name = "grpSeed";
        grpSeed.Caption = "Select Seed";
        grpSeed.Width = 517;
        grpSeed.Height = 101;
        grpSeed.FontFamily = Layout.Ui;
        grpSeed.FontSize = 11;
        grpSeed.FontWeight = FontWeight.Bold;
        grpSeed.Foreground = Brushes.White;
        grpSeed.TabIndex = 1;
        grpSeed.Place(15, 365);

        lblStatus.Name = "lblStatus";
        lblStatus.Text = "Waiting for Randomization";
        lblStatus.Padding = new Thickness(2, 0);
        lblStatus.TabIndex = 3;
        lblStatus.Place(243, 72);

        pgbRandomizing.Name = "pgbRandomizing";
        pgbRandomizing.Background = Brushes.Gainsboro;
        pgbRandomizing.Foreground = Brushes.LimeGreen;
        pgbRandomizing.Width = 250;
        pgbRandomizing.Height = 23;
        pgbRandomizing.TabIndex = 2;
        pgbRandomizing.Place(246, 46);

        lblSelectedSeed.Name = "lblSelectedSeed";
        lblSelectedSeed.Text = "No Seed Selected";
        lblSelectedSeed.Padding = new Thickness(2, 0);
        lblSelectedSeed.TabIndex = 1;
        lblSelectedSeed.Place(243, 30);

        btnPpfFile.Name = "btnPpfFile";
        btnPpfFile.Text = "Select your Randomizer\r\nSeed file (.ppf)";
        btnPpfFile.Width = 210;
        btnPpfFile.Height = 49;
        btnPpfFile.FontFamily = Layout.Ui;
        btnPpfFile.FontSize = 13;
        btnPpfFile.FontWeight = FontWeight.Bold;
        btnPpfFile.Foreground = Brushes.White;
        btnPpfFile.Image = Artwork.Get("upload_icon.png");
        btnPpfFile.Flat = true;
        btnPpfFile.TabIndex = 0;
        btnPpfFile.Place(18, 30);

        lblPlayLastSeed.Name = "lblPlayLastSeed";
        lblPlayLastSeed.Text = "Play Last Seed:\r\n-seedname-";
        lblPlayLastSeed.Width = 247;
        lblPlayLastSeed.Height = 37;
        lblPlayLastSeed.FontFamily = Layout.Ui;
        lblPlayLastSeed.FontSize = 11;
        lblPlayLastSeed.FontWeight = FontWeight.Normal;
        lblPlayLastSeed.Foreground = Brushes.White;
        lblPlayLastSeed.TabIndex = 3;
        lblPlayLastSeed.Place(538, 465);

        lblOfflineMode.Name = "lblOfflineMode";
        lblOfflineMode.Text = "Offline Mode";
        lblOfflineMode.Padding = new Thickness(2, 0);
        lblOfflineMode.FontFamily = Layout.Ui;
        lblOfflineMode.FontSize = 11;
        lblOfflineMode.FontWeight = FontWeight.Normal;
        lblOfflineMode.Foreground = Brushes.White;
        lblOfflineMode.IsVisible = false;
        lblOfflineMode.TabIndex = 9;
        lblOfflineMode.Place(662, 1);

        label1.Name = "label1";
        label1.Text = "?";
        label1.Padding = new Thickness(2, 0);
        label1.FontFamily = Layout.Ui;
        label1.FontSize = 15;
        label1.FontWeight = FontWeight.Black;
        label1.TabIndex = 17;
        label1.Place(19, 25);
        label1.Cursor = new Cursor(StandardCursorType.Hand);

        btnReloadSkin.Name = "btnReloadSkin";
        btnReloadSkin.Text = "Reload Skin";
        btnReloadSkin.Width = 182;
        btnReloadSkin.Height = 29;
        btnReloadSkin.FontFamily = Layout.Ui;
        btnReloadSkin.FontSize = 11;
        btnReloadSkin.FontWeight = FontWeight.Normal;
        btnReloadSkin.Foreground = Brushes.Black;
        btnReloadSkin.TabIndex = 13;
        btnReloadSkin.Place(246, 22);

        btnRandomizer.Name = "btnRandomizer";
        btnRandomizer.Text = "Randomizer";
        btnRandomizer.Width = 164;
        btnRandomizer.Height = 29;
        btnRandomizer.FontFamily = Layout.Ui;
        btnRandomizer.FontSize = 11;
        btnRandomizer.FontWeight = FontWeight.Normal;
        btnRandomizer.TabIndex = 8;
        btnRandomizer.Place(552, 50);

        lblVersion.Name = "lblVersion";
        lblVersion.Text = "v0.4.4";
        lblVersion.Padding = new Thickness(2, 0);
        lblVersion.FontFamily = Layout.Ui;
        lblVersion.FontSize = 9;
        lblVersion.FontWeight = FontWeight.Normal;
        lblVersion.Foreground = Brushes.White;
        lblVersion.TabIndex = 10;
        lblVersion.Place(1, 482);

        lblCore.Name = "lblCore";
        lblCore.Text = "Core: FastCore";
        lblCore.Width = 116;
        lblCore.Height = 14;
        lblCore.FontFamily = Layout.Ui;
        lblCore.FontSize = 11;
        lblCore.FontWeight = FontWeight.Bold;
        lblCore.Foreground = Brushes.White;
        lblCore.TextAlignment = TextAlignment.Right;
        lblCore.TabIndex = 11;
        lblCore.Place(611, 355);

        groupBox1.Name = "groupBox1";
        groupBox1.Caption = "Visual Customization";
        groupBox1.Width = 444;
        groupBox1.Height = 63;
        groupBox1.FontFamily = Layout.Ui;
        groupBox1.FontSize = 11;
        groupBox1.FontWeight = FontWeight.Bold;
        groupBox1.Foreground = Brushes.White;
        groupBox1.TabIndex = 13;
        groupBox1.Place(15, 296);

        button2.Name = "button2";
        button2.Text = "Open Skin Selector";
        button2.Width = 182;
        button2.Height = 29;
        button2.Foreground = Brushes.Black;
        button2.TabIndex = 15;
        button2.Place(49, 22);

        Title = "Symphony of the Night Randomizer Launcher";
        Width = 739;
        Height = 497;
        Background = Artwork.Gradient(false);

        grpNews.Children.AddRange([lblNextEvent, label2, lblEventSubtext, lblWeekSeed]);
        grpOptions.Children.AddRange([btnPlaceholder, button1]);
        grpTools.Children.AddRange([btnUpdateRandoTools, btnUpdateLiveSplit, btnUpdateBizhawk, lblRandoTools, lblLivesplit, lblBizhawk, pbRandoTools, pbLiveSplit, pbBizhawk]);
        grpSeed.Children.AddRange([btnPpfFile, lblSelectedSeed, pgbRandomizing, lblStatus]);
        groupBox1.Children.AddRange([label1, button2, btnReloadSkin]);
        Children.AddRange([lblCore, grpNews, btnTutorials, btnConfigure, grpOptions, grpTools, btnPlay, grpSeed, lblPlayLastSeed, btnRandomizer, lblOfflineMode, lblVersion, groupBox1]);
        ToolTip.SetTip(pbBizhawk, "Double Click Here to force an update.");
        ToolTip.SetTip(pbLiveSplit, "Double Click Here to force an update.");
        ToolTip.SetTip(pbRandoTools, "Double Click Here to force an update.");
        ToolTip.SetTip(lblOfflineMode, "You have no internet connection. Restart the Launcher when you have connection to reload the Launcher.");
        ToolTip.SetTip(label1, "Modifies the Colors of Alucard in-game. You must choose\r\nyour Palette & Liner before selecting the PPF file.\r\nClick to see all the possible Skins (will open in your browser).");
        ToolTip.SetTip(btnReloadSkin, "Skins are loaded when you select the Randomizer Seed.\r\nPress here if you haven\'t selected your preferred skin\r\nbefore loading the Randomizer Seed file.");
        lblWeekSeed.Tapped += linkLabel1_LinkClicked;
        btnTutorials.Click += btnTutorials_Click;
        btnConfigure.Click += button1_Click;
        button1.Click += button1_Click_2;
        btnPlaceholder.Click += btnPlaceholder_Click;
        pbBizhawk.Tapped += pbBizhawk_Click;
        pbLiveSplit.DoubleTapped += pbLiveSplit_DoubleClick;
        pbRandoTools.DoubleTapped += pbRandoTools_DoubleClick;
        btnUpdateBizhawk.Click += btnUpdateBizhawk_Click;
        btnUpdateLiveSplit.Click += btnUpdateLiveSplit_Click;
        btnUpdateRandoTools.Click += btnUpdateRandoTools_Click;
        btnPlay.Click += btnPlay_Click;
        lblSelectedSeed.Tapped += lblSelectedSeed_Click;
        btnPpfFile.Click += btnPpfFile_Click;
        label1.Tapped += label1_Click_2;
        btnReloadSkin.Click += btnReloadSkin_Click;
        btnRandomizer.Click += btnRandomizer_Click;
        lblVersion.Tapped += lblVersion_Click;
        lblCore.Tapped += label1_Click_1;
        button2.Click += button2_Click;

    }
}
