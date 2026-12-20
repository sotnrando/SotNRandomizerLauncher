namespace SotNRandomizerLauncher;

partial class frmRandomizer
{
    private readonly GroupFrame grpRandomizations = new();
    private readonly Button btnPresetList = new();
    private readonly TextBox txtSeed = new();
    private readonly Label label1 = new();
    private readonly ComboBox cbPreset = new();
    private readonly Label lblNextEvent = new();
    private readonly CheckBox cbMisteryMode = new();
    private readonly CheckBox cbEnemyStatRando = new();
    private readonly Button button1 = new();
    private readonly CheckBox cbExcludeSongs = new();
    private readonly CheckBox cbUnlockedMode = new();
    private readonly CheckBox cbWingSmashMode = new();
    private readonly CheckBox cbFastWarp = new();
    private readonly Button btnAROptions = new();
    private readonly CheckBox cbAreaRandomizer = new();
    private readonly ComboBox cbColor = new();
    private readonly CheckBox cbMyPurse = new();
    private readonly CheckBox cbMapColor = new();
    private readonly CheckBox cbColorRando = new();
    private readonly ComboBox cbExtension = new();
    private readonly CheckBox cbRelicExtension = new();
    private readonly CheckBox cbAntiFreeze = new();
    private readonly CheckBox cbMagicMax = new();
    private readonly CheckBox cbShowEquipment = new();
    private readonly CheckBox cbVanillaMusic = new();
    private readonly CheckBox cbTournamentMode = new();
    private readonly Button btnGeneratePPF = new();
    private readonly Button button2 = new();
    private readonly Label lblSeed = new();
    private readonly Label lblStartingEquipment = new();
    private readonly ProgressBar pgbRandomizingProgress = new();
    private readonly Label lblTimeGenerating = new();
    private readonly DispatcherTimer randomizerTimer = new();
    private readonly CheckBox cbCloseOnGeneration = new();
    private readonly CheckBox cbRandoShop = new();
    private readonly CheckBox cbStartingZoneRando = new();
    private readonly CheckBox cbNoPrologue = new();
    private readonly CheckBox cbStartingEquipment = new();
    private readonly CheckBox cbItemLocations = new();
    private readonly CheckBox cbTurkeyMode = new();
    private readonly CheckBox cbEnemyDrops = new();
    private readonly CheckBox cbPrologueRewards = new();
    private readonly CheckBox cbItemStats = new();
    private readonly CheckBox cbCustomComplexity = new();
    private readonly CheckBox cbRelicLocations = new();
    private readonly CheckBox cbStartingZoneRando2 = new();
    private readonly CheckBox cbBatchGenerate = new();
    private readonly CheckBox cbItemNames = new();
    private readonly CheckBox cbGuaranteedDrops = new();
    private readonly CheckBox cbReverseLibraryCard = new();
    private readonly CheckBox cbCustomGoals = new();
    private readonly CheckBox cbPotions = new();
    private readonly CheckBox cbGodspeed = new();
    private readonly CheckBox cbLibShortcut = new();
    private readonly CheckBox cbBossMusic = new();
    private readonly CheckBox cbSeasonalPhrases = new();
    private readonly CheckBox cbElementalChaos = new();
    private readonly CheckBox cbSimplifiedInputs = new();
    private readonly Button button3 = new();
    private readonly CheckBox cbSingleHitGears = new();
    private readonly CheckBox cbRandomStats = new();
    private readonly CheckBox cbOpenClockStatue = new();
    private readonly CheckBox cbZeroDollarRelic = new();
    private readonly CheckBox cbSpikeRoomRando = new();
    private readonly CheckBox cbLycanMode = new();
    private readonly CheckBox cbReverseTeleporter = new();
    private readonly CheckBox cbChaosDrops = new();
    private readonly CheckBox cbLevelOne = new();
    private readonly CheckBox cbInstantDeath = new();
    private readonly CheckBox cbFourBeasts = new();
    private readonly CheckBox cbForbiddenShortcut = new();
    private readonly CheckBox cbMaxMuramasa = new();
    private readonly CheckBox cbSwordBrawn = new();
    private readonly CheckBox cbEntranceTrap = new();
    private readonly CheckBox cbEnhancedCross = new();
    private readonly CheckBox cbEnhancedDark = new();
    private readonly CheckBox cbListOfNames = new();
    private readonly CheckBox cbWarlockMode = new();
    private readonly CheckBox cbOptionOverride = new();
    private readonly Button btnCopySeed = new();
    private readonly TextBox rtbBingoInformation = new();
    private readonly LauncherTabs tabOptions = new();
    private readonly Page Randomizations = new();
    private readonly Canvas tableLayoutPanel2 = new();
    private readonly NumericUpDown numRandomStats = new();
    private readonly Page Basics = new();
    private readonly Canvas tableLayoutPanel1 = new();
    private readonly Label label2 = new();
    private readonly Page QoL = new();
    private readonly Canvas tableLayoutPanel3 = new();
    private readonly Page Additions = new();
    private readonly Canvas tableLayoutPanel4 = new();
    private readonly CheckBox cbNimbleLiteMode = new();
    private readonly Page Misc = new();
    private readonly Canvas tableLayoutPanel5 = new();
    private readonly ComboBox cbGoalsList = new();
    private readonly NumericUpDown numBatchSeeds = new();
    private readonly ComboBox cbComplexity = new();
    private readonly Page Cosmetics = new();
    private readonly PictureBox pbMapColor = new();
    private readonly Canvas tableLayoutPanel6 = new();
    private readonly Page tabPage1 = new();
    private readonly Canvas tableLayoutPanel8 = new();
    private readonly CheckBox cbRainbowMantle = new();
    private readonly LauncherTabs tabInformation = new();
    private readonly Page BasicInfo = new();
    private readonly Label lblAuthors = new();
    private readonly Label lblKnowledge = new();
    private readonly Label lblPresetDescription = new();
    private readonly Page RandomizationDetails = new();
    private readonly LinkLabel lnkLocations = new();
    private readonly Label lblItemStats = new();
    private readonly Label lblComplexity = new();
    private readonly Label lblExtension = new();
    private readonly Page AdditionalRules = new();
    private readonly Label lblModLevel = new();
    private readonly Label lblTransformationFocus = new();
    private readonly Label lblEarlyTransformation = new();
    private readonly Label lblWinCondition = new();
    private readonly Label lblCompletionPace = new();
    private readonly Label lblCastleType = new();
    private readonly Label lblBatchSeeds = new();
    private readonly Button btnChaosMode = new();

    private void InitializeComponent()
    {
        grpRandomizations.Name = "grpRandomizations";
        grpRandomizations.Caption = "Randomizations";
        grpRandomizations.Width = 584;
        grpRandomizations.Height = 80;
        grpRandomizations.FontFamily = Layout.Ui;
        grpRandomizations.FontSize = 11;
        grpRandomizations.FontWeight = FontWeight.Bold;
        grpRandomizations.Foreground = Brushes.White;
        grpRandomizations.TabIndex = 4;
        grpRandomizations.Place(12, 12);

        btnPresetList.Name = "btnPresetList";
        btnPresetList.Text = "Preset List";
        btnPresetList.Width = 78;
        btnPresetList.Height = 22;
        btnPresetList.FontFamily = Layout.Ui;
        btnPresetList.FontSize = 11;
        btnPresetList.FontWeight = FontWeight.Normal;
        btnPresetList.Foreground = Brushes.Black;
        btnPresetList.TabIndex = 26;
        btnPresetList.Place(500, 18);

        txtSeed.Name = "txtSeed";
        txtSeed.Text = "(Optional)";
        txtSeed.Width = 495;
        txtSeed.Height = 22;
        txtSeed.Background = Brushes.Black;
        txtSeed.Foreground = Brushes.White;
        txtSeed.TabIndex = 7;
        txtSeed.Place(83, 46);

        label1.Name = "label1";
        label1.Text = "Seed:";
        label1.Padding = new Thickness(2, 0);
        label1.FontFamily = Layout.Ui;
        label1.FontSize = 15;
        label1.FontWeight = FontWeight.Bold;
        label1.TabIndex = 6;
        label1.Place(19, 47);

        cbPreset.Name = "cbPreset";
        cbPreset.Width = 411;
        cbPreset.Height = 21;
        cbPreset.Background = Brushes.Black;
        cbPreset.Foreground = Brushes.White;
        cbPreset.TabIndex = 5;
        cbPreset.Place(83, 19);
        cbPreset.Items.AddRange(["Casual", "Adventure", "Bountyhunter", "Legday", "Magicmirror"]);

        lblNextEvent.Name = "lblNextEvent";
        lblNextEvent.Text = "Preset:";
        lblNextEvent.Padding = new Thickness(2, 0);
        lblNextEvent.FontFamily = Layout.Ui;
        lblNextEvent.FontSize = 15;
        lblNextEvent.FontWeight = FontWeight.Bold;
        lblNextEvent.TabIndex = 1;
        lblNextEvent.Place(8, 18);

        cbMisteryMode.Name = "cbMisteryMode";
        cbMisteryMode.Text = "Relic Surprise!";
        cbMisteryMode.FontFamily = Layout.Ui;
        cbMisteryMode.FontSize = 13;
        cbMisteryMode.FontWeight = FontWeight.Bold;
        cbMisteryMode.TabIndex = 27;
        cbMisteryMode.Place(188, 28);

        cbEnemyStatRando.Name = "cbEnemyStatRando";
        cbEnemyStatRando.Text = "Enemy Stats";
        cbEnemyStatRando.FontFamily = Layout.Ui;
        cbEnemyStatRando.FontSize = 13;
        cbEnemyStatRando.FontWeight = FontWeight.Bold;
        cbEnemyStatRando.TabIndex = 26;
        cbEnemyStatRando.Place(3, 3);

        button1.Name = "button1";
        button1.Text = "Choose Songs to Exclude";
        button1.Width = 162;
        button1.Height = 23;
        button1.FontFamily = Layout.Ui;
        button1.FontSize = 11;
        button1.FontWeight = FontWeight.Normal;
        button1.Foreground = Brushes.Black;
        button1.IsEnabled = false;
        button1.TabIndex = 25;
        button1.Place(188, 63);

        cbExcludeSongs.Name = "cbExcludeSongs";
        cbExcludeSongs.Text = "Exclude Songs:";
        cbExcludeSongs.FontFamily = Layout.Ui;
        cbExcludeSongs.FontSize = 13;
        cbExcludeSongs.FontWeight = FontWeight.Bold;
        cbExcludeSongs.TabIndex = 24;
        cbExcludeSongs.Place(3, 63);

        cbUnlockedMode.Name = "cbUnlockedMode";
        cbUnlockedMode.Text = "Unlocked Mode";
        cbUnlockedMode.FontFamily = Layout.Ui;
        cbUnlockedMode.FontSize = 13;
        cbUnlockedMode.FontWeight = FontWeight.Bold;
        cbUnlockedMode.TabIndex = 23;
        cbUnlockedMode.Place(3, 28);

        cbWingSmashMode.Name = "cbWingSmashMode";
        cbWingSmashMode.Text = "Infinite Wing Smash";
        cbWingSmashMode.FontFamily = Layout.Ui;
        cbWingSmashMode.FontSize = 13;
        cbWingSmashMode.FontWeight = FontWeight.Bold;
        cbWingSmashMode.TabIndex = 22;
        cbWingSmashMode.Place(3, 78);

        cbFastWarp.Name = "cbFastWarp";
        cbFastWarp.Text = "Fast Warps";
        cbFastWarp.FontFamily = Layout.Ui;
        cbFastWarp.FontSize = 13;
        cbFastWarp.FontWeight = FontWeight.Bold;
        cbFastWarp.TabIndex = 21;
        cbFastWarp.Place(373, 28);

        btnAROptions.Name = "btnAROptions";
        btnAROptions.Text = "AR Advanced Options";
        btnAROptions.Width = 162;
        btnAROptions.Height = 23;
        btnAROptions.FontFamily = Layout.Ui;
        btnAROptions.FontSize = 11;
        btnAROptions.FontWeight = FontWeight.Normal;
        btnAROptions.Foreground = Brushes.Black;
        btnAROptions.IsEnabled = false;
        btnAROptions.TabIndex = 20;
        btnAROptions.Place(188, 123);

        cbAreaRandomizer.Name = "cbAreaRandomizer";
        cbAreaRandomizer.Text = "Area Randomizer (AR)";
        cbAreaRandomizer.FontFamily = Layout.Ui;
        cbAreaRandomizer.FontSize = 13;
        cbAreaRandomizer.FontWeight = FontWeight.Bold;
        cbAreaRandomizer.Tag = "NoInclude";
        cbAreaRandomizer.TabIndex = 19;
        cbAreaRandomizer.Place(3, 123);

        cbColor.Name = "cbColor";
        cbColor.Width = 160;
        cbColor.Height = 23;
        cbColor.Background = Brushes.Black;
        cbColor.Foreground = Brushes.White;
        cbColor.IsEnabled = false;
        cbColor.TabIndex = 16;
        cbColor.Place(188, 3);
        cbColor.Items.AddRange(["Blue", "Crimson", "Brown", "Green", "Gray", "Purple", "Pink", "Black", "Invisible"]);

        cbMyPurse.Name = "cbMyPurse";
        cbMyPurse.Text = "That\'s My Purse!";
        cbMyPurse.FontFamily = Layout.Ui;
        cbMyPurse.FontSize = 13;
        cbMyPurse.FontWeight = FontWeight.Bold;
        cbMyPurse.TabIndex = 15;
        cbMyPurse.Place(373, 28);

        cbMapColor.Name = "cbMapColor";
        cbMapColor.Text = "Custom Map Color:";
        cbMapColor.FontFamily = Layout.Ui;
        cbMapColor.FontSize = 13;
        cbMapColor.FontWeight = FontWeight.Bold;
        cbMapColor.TabIndex = 14;
        cbMapColor.Place(3, 3);

        cbColorRando.Name = "cbColorRando";
        cbColorRando.Text = "Color Randomizer";
        cbColorRando.FontFamily = Layout.Ui;
        cbColorRando.FontSize = 13;
        cbColorRando.FontWeight = FontWeight.Bold;
        cbColorRando.TabIndex = 13;
        cbColorRando.Place(3, 33);

        cbExtension.Name = "cbExtension";
        cbExtension.Width = 160;
        cbExtension.Height = 23;
        cbExtension.Background = Brushes.Black;
        cbExtension.Foreground = Brushes.White;
        cbExtension.IsEnabled = false;
        cbExtension.TabIndex = 8;
        cbExtension.Place(194, 63);
        cbExtension.Items.AddRange(["Guarded", "GuardedPlus", "Equipment", "Scenic", "Extended"]);

        cbRelicExtension.Name = "cbRelicExtension";
        cbRelicExtension.Text = "Custom Relic Extension:";
        cbRelicExtension.FontFamily = Layout.Ui;
        cbRelicExtension.FontSize = 13;
        cbRelicExtension.FontWeight = FontWeight.Bold;
        cbRelicExtension.Tag = "NoInclude";
        cbRelicExtension.TabIndex = 12;
        cbRelicExtension.Place(3, 63);

        cbAntiFreeze.Name = "cbAntiFreeze";
        cbAntiFreeze.Text = "Anti Freeze";
        cbAntiFreeze.FontFamily = Layout.Ui;
        cbAntiFreeze.FontSize = 13;
        cbAntiFreeze.FontWeight = FontWeight.Bold;
        cbAntiFreeze.TabIndex = 11;
        cbAntiFreeze.Place(3, 53);

        cbMagicMax.Name = "cbMagicMax";
        cbMagicMax.Text = "Magic Vessels";
        cbMagicMax.FontFamily = Layout.Ui;
        cbMagicMax.FontSize = 13;
        cbMagicMax.FontWeight = FontWeight.Bold;
        cbMagicMax.TabIndex = 10;
        cbMagicMax.Place(3, 28);

        cbShowEquipment.Name = "cbShowEquipment";
        cbShowEquipment.Text = "Show Starting Equipment";
        cbShowEquipment.FontFamily = Layout.Ui;
        cbShowEquipment.FontSize = 13;
        cbShowEquipment.FontWeight = FontWeight.Bold;
        cbShowEquipment.TabIndex = 9;
        cbShowEquipment.Place(3, 3);

        cbVanillaMusic.Name = "cbVanillaMusic";
        cbVanillaMusic.Text = "Vanilla Music";
        cbVanillaMusic.FontFamily = Layout.Ui;
        cbVanillaMusic.FontSize = 13;
        cbVanillaMusic.FontWeight = FontWeight.Bold;
        cbVanillaMusic.TabIndex = 8;
        cbVanillaMusic.Place(3, 123);

        cbTournamentMode.Name = "cbTournamentMode";
        cbTournamentMode.Text = "Tournament Mode";
        cbTournamentMode.FontFamily = Layout.Ui;
        cbTournamentMode.FontSize = 13;
        cbTournamentMode.FontWeight = FontWeight.Bold;
        cbTournamentMode.TabIndex = 7;
        cbTournamentMode.Place(188, 28);

        btnGeneratePPF.Name = "btnGeneratePPF";
        btnGeneratePPF.Text = "Generate PPF";
        btnGeneratePPF.Width = 394;
        btnGeneratePPF.Height = 29;
        btnGeneratePPF.FontFamily = Layout.Ui;
        btnGeneratePPF.FontSize = 11;
        btnGeneratePPF.FontWeight = FontWeight.Normal;
        btnGeneratePPF.IsEnabled = false;
        btnGeneratePPF.TabIndex = 9;
        btnGeneratePPF.Place(12, 477);

        button2.Name = "button2";
        button2.Text = "Back to Launcher";
        button2.Width = 107;
        button2.Height = 29;
        button2.FontFamily = Layout.Ui;
        button2.FontSize = 11;
        button2.FontWeight = FontWeight.Normal;
        button2.TabIndex = 11;
        button2.Place(11, 643);

        lblSeed.Name = "lblSeed";
        lblSeed.Text = "Seed: No seed generated yet";
        lblSeed.Padding = new Thickness(2, 0);
        lblSeed.FontFamily = Layout.Ui;
        lblSeed.FontSize = 15;
        lblSeed.FontWeight = FontWeight.Bold;
        lblSeed.Foreground = Brushes.White;
        lblSeed.TabIndex = 8;
        lblSeed.Place(10, 509);

        lblStartingEquipment.Name = "lblStartingEquipment";
        lblStartingEquipment.Text = "Starting equipment: No seed generated yet";
        lblStartingEquipment.Padding = new Thickness(2, 0);
        lblStartingEquipment.FontFamily = Layout.Ui;
        lblStartingEquipment.FontSize = 12;
        lblStartingEquipment.FontWeight = FontWeight.Normal;
        lblStartingEquipment.Foreground = Brushes.White;
        lblStartingEquipment.TabIndex = 12;
        lblStartingEquipment.Place(11, 529);

        pgbRandomizingProgress.Name = "pgbRandomizingProgress";
        pgbRandomizingProgress.Background = Brushes.Gainsboro;
        pgbRandomizingProgress.Foreground = Brushes.LimeGreen;
        pgbRandomizingProgress.Width = 478;
        pgbRandomizingProgress.Height = 29;
        pgbRandomizingProgress.TabIndex = 13;
        pgbRandomizingProgress.Place(124, 643);

        lblTimeGenerating.Name = "lblTimeGenerating";
        lblTimeGenerating.Text = "Time Generating: {time}";
        lblTimeGenerating.Width = 275;
        lblTimeGenerating.Height = 21;
        lblTimeGenerating.FontFamily = Layout.Ui;
        lblTimeGenerating.FontSize = 12;
        lblTimeGenerating.FontWeight = FontWeight.Normal;
        lblTimeGenerating.Foreground = Brushes.White;
        lblTimeGenerating.VerticalContentAlignment = VerticalAlignment.Center;
        lblTimeGenerating.IsVisible = false;
        lblTimeGenerating.TabIndex = 14;
        lblTimeGenerating.Place(124, 619);

        randomizerTimer.Interval = System.TimeSpan.FromMilliseconds(1000);
        cbCloseOnGeneration.Name = "cbCloseOnGeneration";
        cbCloseOnGeneration.Text = "Close on Generation";
        cbCloseOnGeneration.FontFamily = Layout.Ui;
        cbCloseOnGeneration.FontSize = 12;
        cbCloseOnGeneration.FontWeight = FontWeight.Bold;
        cbCloseOnGeneration.Foreground = Brushes.White;
        cbCloseOnGeneration.RightCheck = true;
        cbCloseOnGeneration.TabIndex = 21;
        cbCloseOnGeneration.Place(464, 598);

        cbRandoShop.Name = "cbRandoShop";
        cbRandoShop.Text = "Shop Prices";
        cbRandoShop.FontFamily = Layout.Ui;
        cbRandoShop.FontSize = 13;
        cbRandoShop.FontWeight = FontWeight.Bold;
        cbRandoShop.TabIndex = 27;
        cbRandoShop.Place(3, 63);

        cbStartingZoneRando.Name = "cbStartingZoneRando";
        cbStartingZoneRando.Text = "Starting Zone 1st Castle";
        cbStartingZoneRando.FontFamily = Layout.Ui;
        cbStartingZoneRando.FontSize = 13;
        cbStartingZoneRando.FontWeight = FontWeight.Bold;
        cbStartingZoneRando.TabIndex = 28;
        cbStartingZoneRando.Place(188, 3);

        cbNoPrologue.Name = "cbNoPrologue";
        cbNoPrologue.Text = "Remove Prologue";
        cbNoPrologue.FontFamily = Layout.Ui;
        cbNoPrologue.FontSize = 13;
        cbNoPrologue.FontWeight = FontWeight.Bold;
        cbNoPrologue.TabIndex = 28;
        cbNoPrologue.Place(3, 78);

        cbStartingEquipment.Name = "cbStartingEquipment";
        cbStartingEquipment.Text = "Starting Equipment";
        cbStartingEquipment.FontFamily = Layout.Ui;
        cbStartingEquipment.FontSize = 13;
        cbStartingEquipment.FontWeight = FontWeight.Bold;
        cbStartingEquipment.TabIndex = 32;
        cbStartingEquipment.IsThreeState = true;
        cbStartingEquipment.IsChecked = true;
        cbStartingEquipment.IsChecked = null;
        cbStartingEquipment.Place(170, 36);

        cbItemLocations.Name = "cbItemLocations";
        cbItemLocations.Text = "Item Locations";
        cbItemLocations.FontFamily = Layout.Ui;
        cbItemLocations.FontSize = 13;
        cbItemLocations.FontWeight = FontWeight.Bold;
        cbItemLocations.TabIndex = 31;
        cbItemLocations.IsThreeState = true;
        cbItemLocations.IsChecked = true;
        cbItemLocations.IsChecked = null;
        cbItemLocations.Place(170, 3);

        cbTurkeyMode.Name = "cbTurkeyMode";
        cbTurkeyMode.Text = "Turkey Mode";
        cbTurkeyMode.FontFamily = Layout.Ui;
        cbTurkeyMode.FontSize = 13;
        cbTurkeyMode.FontWeight = FontWeight.Bold;
        cbTurkeyMode.TabIndex = 29;
        cbTurkeyMode.IsThreeState = true;
        cbTurkeyMode.IsChecked = true;
        cbTurkeyMode.IsChecked = null;
        cbTurkeyMode.Place(3, 69);

        cbEnemyDrops.Name = "cbEnemyDrops";
        cbEnemyDrops.Text = "Enemy Drops";
        cbEnemyDrops.FontFamily = Layout.Ui;
        cbEnemyDrops.FontSize = 13;
        cbEnemyDrops.FontWeight = FontWeight.Bold;
        cbEnemyDrops.TabIndex = 30;
        cbEnemyDrops.IsThreeState = true;
        cbEnemyDrops.IsChecked = true;
        cbEnemyDrops.IsChecked = null;
        cbEnemyDrops.Place(3, 36);

        cbPrologueRewards.Name = "cbPrologueRewards";
        cbPrologueRewards.Text = "Prologue Rewards";
        cbPrologueRewards.FontFamily = Layout.Ui;
        cbPrologueRewards.FontSize = 13;
        cbPrologueRewards.FontWeight = FontWeight.Bold;
        cbPrologueRewards.TabIndex = 33;
        cbPrologueRewards.IsThreeState = true;
        cbPrologueRewards.IsChecked = true;
        cbPrologueRewards.IsChecked = null;
        cbPrologueRewards.Place(337, 3);

        cbItemStats.Name = "cbItemStats";
        cbItemStats.Text = "Item Stats";
        cbItemStats.FontFamily = Layout.Ui;
        cbItemStats.FontSize = 13;
        cbItemStats.FontWeight = FontWeight.Bold;
        cbItemStats.TabIndex = 34;
        cbItemStats.IsThreeState = true;
        cbItemStats.IsChecked = null;
        cbItemStats.Place(3, 3);

        cbCustomComplexity.Name = "cbCustomComplexity";
        cbCustomComplexity.Text = "Custom Complexity:";
        cbCustomComplexity.FontFamily = Layout.Ui;
        cbCustomComplexity.FontSize = 13;
        cbCustomComplexity.FontWeight = FontWeight.Bold;
        cbCustomComplexity.Tag = "NoInclude";
        cbCustomComplexity.TabIndex = 17;
        cbCustomComplexity.Place(3, 33);

        cbRelicLocations.Name = "cbRelicLocations";
        cbRelicLocations.Text = "Relic Locations";
        cbRelicLocations.FontFamily = Layout.Ui;
        cbRelicLocations.FontSize = 13;
        cbRelicLocations.FontWeight = FontWeight.Bold;
        cbRelicLocations.TabIndex = 35;
        cbRelicLocations.IsThreeState = true;
        cbRelicLocations.IsChecked = true;
        cbRelicLocations.IsChecked = null;
        cbRelicLocations.Place(337, 36);

        cbStartingZoneRando2.Name = "cbStartingZoneRando2";
        cbStartingZoneRando2.Text = "Starting Zone 2nd Castle";
        cbStartingZoneRando2.FontFamily = Layout.Ui;
        cbStartingZoneRando2.FontSize = 13;
        cbStartingZoneRando2.FontWeight = FontWeight.Bold;
        cbStartingZoneRando2.TabIndex = 29;
        cbStartingZoneRando2.Place(188, 33);

        cbBatchGenerate.Name = "cbBatchGenerate";
        cbBatchGenerate.Text = "Batch Generate";
        cbBatchGenerate.FontFamily = Layout.Ui;
        cbBatchGenerate.FontSize = 13;
        cbBatchGenerate.FontWeight = FontWeight.Bold;
        cbBatchGenerate.Tag = "NoInclude";
        cbBatchGenerate.TabIndex = 26;
        cbBatchGenerate.Place(3, 93);

        cbItemNames.Name = "cbItemNames";
        cbItemNames.Text = "Item Names";
        cbItemNames.FontFamily = Layout.Ui;
        cbItemNames.FontSize = 13;
        cbItemNames.FontWeight = FontWeight.Bold;
        cbItemNames.TabIndex = 30;
        cbItemNames.Place(3, 33);

        cbGuaranteedDrops.Name = "cbGuaranteedDrops";
        cbGuaranteedDrops.Text = "Guaranteed Drops";
        cbGuaranteedDrops.FontFamily = Layout.Ui;
        cbGuaranteedDrops.FontSize = 13;
        cbGuaranteedDrops.FontWeight = FontWeight.Bold;
        cbGuaranteedDrops.TabIndex = 29;
        cbGuaranteedDrops.Place(373, 53);

        cbReverseLibraryCard.Name = "cbReverseLibraryCard";
        cbReverseLibraryCard.Text = "Reverse Library Card";
        cbReverseLibraryCard.FontFamily = Layout.Ui;
        cbReverseLibraryCard.FontSize = 13;
        cbReverseLibraryCard.FontWeight = FontWeight.Bold;
        cbReverseLibraryCard.TabIndex = 30;
        cbReverseLibraryCard.Place(188, 53);

        cbCustomGoals.Name = "cbCustomGoals";
        cbCustomGoals.Text = "Custom Goals:";
        cbCustomGoals.FontFamily = Layout.Ui;
        cbCustomGoals.FontSize = 13;
        cbCustomGoals.FontWeight = FontWeight.Bold;
        cbCustomGoals.Tag = "NoInclude";
        cbCustomGoals.TabIndex = 28;
        cbCustomGoals.Place(3, 123);

        cbPotions.Name = "cbPotions";
        cbPotions.Text = "Immunity Potions";
        cbPotions.FontFamily = Layout.Ui;
        cbPotions.FontSize = 13;
        cbPotions.FontWeight = FontWeight.Bold;
        cbPotions.TabIndex = 31;
        cbPotions.Place(3, 53);

        cbGodspeed.Name = "cbGodspeed";
        cbGodspeed.Text = "Godspeed Shoes";
        cbGodspeed.FontFamily = Layout.Ui;
        cbGodspeed.FontSize = 13;
        cbGodspeed.FontWeight = FontWeight.Bold;
        cbGodspeed.TabIndex = 32;
        cbGodspeed.Place(373, 53);

        cbLibShortcut.Name = "cbLibShortcut";
        cbLibShortcut.Text = "Library Shortcut";
        cbLibShortcut.FontFamily = Layout.Ui;
        cbLibShortcut.FontSize = 13;
        cbLibShortcut.FontWeight = FontWeight.Bold;
        cbLibShortcut.TabIndex = 33;
        cbLibShortcut.Place(188, 78);

        cbBossMusic.Name = "cbBossMusic";
        cbBossMusic.Text = "Separate Boss Music";
        cbBossMusic.FontFamily = Layout.Ui;
        cbBossMusic.FontSize = 13;
        cbBossMusic.FontWeight = FontWeight.Bold;
        cbBossMusic.TabIndex = 26;
        cbBossMusic.Place(3, 93);

        cbSeasonalPhrases.Name = "cbSeasonalPhrases";
        cbSeasonalPhrases.Text = "No Seasonal Phrases";
        cbSeasonalPhrases.FontFamily = Layout.Ui;
        cbSeasonalPhrases.FontSize = 13;
        cbSeasonalPhrases.FontWeight = FontWeight.Bold;
        cbSeasonalPhrases.TabIndex = 30;
        cbSeasonalPhrases.IsChecked = true;
        cbSeasonalPhrases.Place(194, 3);

        cbElementalChaos.Name = "cbElementalChaos";
        cbElementalChaos.Text = "Elemental Chaos";
        cbElementalChaos.FontFamily = Layout.Ui;
        cbElementalChaos.FontSize = 13;
        cbElementalChaos.FontWeight = FontWeight.Bold;
        cbElementalChaos.TabIndex = 31;
        cbElementalChaos.Place(373, 3);

        cbSimplifiedInputs.Name = "cbSimplifiedInputs";
        cbSimplifiedInputs.Text = "Easy Mode";
        cbSimplifiedInputs.FontFamily = Layout.Ui;
        cbSimplifiedInputs.FontSize = 13;
        cbSimplifiedInputs.FontWeight = FontWeight.Bold;
        cbSimplifiedInputs.TabIndex = 32;
        cbSimplifiedInputs.Place(188, 78);

        button3.Name = "button3";
        button3.Text = "Default Options";
        button3.Width = 139;
        button3.Height = 21;
        button3.FontFamily = Layout.Ui;
        button3.FontSize = 11;
        button3.FontWeight = FontWeight.Normal;
        button3.TabIndex = 27;
        button3.Place(463, 619);

        cbSingleHitGears.Name = "cbSingleHitGears";
        cbSingleHitGears.Text = "Single-Hit Gears";
        cbSingleHitGears.FontFamily = Layout.Ui;
        cbSingleHitGears.FontSize = 13;
        cbSingleHitGears.FontWeight = FontWeight.Bold;
        cbSingleHitGears.TabIndex = 33;
        cbSingleHitGears.Place(188, 53);

        cbRandomStats.Name = "cbRandomStats";
        cbRandomStats.Text = "Random Starting Stats";
        cbRandomStats.FontFamily = Layout.Ui;
        cbRandomStats.FontSize = 13;
        cbRandomStats.FontWeight = FontWeight.Bold;
        cbRandomStats.TabIndex = 32;
        cbRandomStats.Place(3, 93);

        cbOpenClockStatue.Name = "cbOpenClockStatue";
        cbOpenClockStatue.Text = "Open Clock Statue";
        cbOpenClockStatue.FontFamily = Layout.Ui;
        cbOpenClockStatue.FontSize = 13;
        cbOpenClockStatue.FontWeight = FontWeight.Bold;
        cbOpenClockStatue.TabIndex = 34;
        cbOpenClockStatue.Place(3, 103);

        cbZeroDollarRelic.Name = "cbZeroDollarRelic";
        cbZeroDollarRelic.Text = "Zero-Dollar Relic";
        cbZeroDollarRelic.FontFamily = Layout.Ui;
        cbZeroDollarRelic.FontSize = 13;
        cbZeroDollarRelic.FontWeight = FontWeight.Bold;
        cbZeroDollarRelic.TabIndex = 35;
        cbZeroDollarRelic.Place(373, 78);

        cbSpikeRoomRando.Name = "cbSpikeRoomRando";
        cbSpikeRoomRando.Text = "Spike Room";
        cbSpikeRoomRando.FontFamily = Layout.Ui;
        cbSpikeRoomRando.FontSize = 13;
        cbSpikeRoomRando.FontWeight = FontWeight.Bold;
        cbSpikeRoomRando.TabIndex = 34;
        cbSpikeRoomRando.Place(188, 63);

        cbLycanMode.Name = "cbLycanMode";
        cbLycanMode.Text = "Lycanthrope Mode";
        cbLycanMode.FontFamily = Layout.Ui;
        cbLycanMode.FontSize = 13;
        cbLycanMode.FontWeight = FontWeight.Bold;
        cbLycanMode.TabIndex = 35;
        cbLycanMode.Place(3, 103);

        cbReverseTeleporter.Name = "cbReverseTeleporter";
        cbReverseTeleporter.Text = "Reverse Teleporter";
        cbReverseTeleporter.FontFamily = Layout.Ui;
        cbReverseTeleporter.FontSize = 13;
        cbReverseTeleporter.FontWeight = FontWeight.Bold;
        cbReverseTeleporter.TabIndex = 36;
        cbReverseTeleporter.Place(373, 78);

        cbChaosDrops.Name = "cbChaosDrops";
        cbChaosDrops.Text = "Chaos Drops";
        cbChaosDrops.FontFamily = Layout.Ui;
        cbChaosDrops.FontSize = 13;
        cbChaosDrops.FontWeight = FontWeight.Bold;
        cbChaosDrops.TabIndex = 35;
        cbChaosDrops.Place(373, 33);

        cbLevelOne.Name = "cbLevelOne";
        cbLevelOne.Text = "Level 1 Mode";
        cbLevelOne.FontFamily = Layout.Ui;
        cbLevelOne.FontSize = 13;
        cbLevelOne.FontWeight = FontWeight.Bold;
        cbLevelOne.TabIndex = 27;
        cbLevelOne.Place(3, 28);

        cbInstantDeath.Name = "cbInstantDeath";
        cbInstantDeath.Text = "Instant Death";
        cbInstantDeath.FontFamily = Layout.Ui;
        cbInstantDeath.FontSize = 13;
        cbInstantDeath.FontWeight = FontWeight.Bold;
        cbInstantDeath.TabIndex = 28;
        cbInstantDeath.Place(188, 28);

        cbFourBeasts.Name = "cbFourBeasts";
        cbFourBeasts.Text = "Four Beasts Spell";
        cbFourBeasts.FontFamily = Layout.Ui;
        cbFourBeasts.FontSize = 13;
        cbFourBeasts.FontWeight = FontWeight.Bold;
        cbFourBeasts.TabIndex = 29;
        cbFourBeasts.Place(373, 28);

        cbForbiddenShortcut.Name = "cbForbiddenShortcut";
        cbForbiddenShortcut.Text = "Forbidden Shortcut";
        cbForbiddenShortcut.FontFamily = Layout.Ui;
        cbForbiddenShortcut.FontSize = 13;
        cbForbiddenShortcut.FontWeight = FontWeight.Bold;
        cbForbiddenShortcut.TabIndex = 30;
        cbForbiddenShortcut.Place(3, 53);

        cbMaxMuramasa.Name = "cbMaxMuramasa";
        cbMaxMuramasa.Text = "Maximum Muramasa";
        cbMaxMuramasa.FontFamily = Layout.Ui;
        cbMaxMuramasa.FontSize = 13;
        cbMaxMuramasa.FontWeight = FontWeight.Bold;
        cbMaxMuramasa.TabIndex = 31;
        cbMaxMuramasa.Place(188, 53);

        cbSwordBrawn.Name = "cbSwordBrawn";
        cbSwordBrawn.Text = "Sword of Brawn";
        cbSwordBrawn.FontFamily = Layout.Ui;
        cbSwordBrawn.FontSize = 13;
        cbSwordBrawn.FontWeight = FontWeight.Bold;
        cbSwordBrawn.TabIndex = 32;
        cbSwordBrawn.Place(373, 53);

        cbEntranceTrap.Name = "cbEntranceTrap";
        cbEntranceTrap.Text = "Entrance Trap Door";
        cbEntranceTrap.FontFamily = Layout.Ui;
        cbEntranceTrap.FontSize = 13;
        cbEntranceTrap.FontWeight = FontWeight.Bold;
        cbEntranceTrap.TabIndex = 33;
        cbEntranceTrap.Place(3, 78);

        cbEnhancedCross.Name = "cbEnhancedCross";
        cbEnhancedCross.Text = "Enhanced Cross Subweapon";
        cbEnhancedCross.FontFamily = Layout.Ui;
        cbEnhancedCross.FontSize = 13;
        cbEnhancedCross.FontWeight = FontWeight.Bold;
        cbEnhancedCross.TabIndex = 34;
        cbEnhancedCross.Place(188, 78);

        cbEnhancedDark.Name = "cbEnhancedDark";
        cbEnhancedDark.Text = "Enhanced Dark Shield Spell";
        cbEnhancedDark.FontFamily = Layout.Ui;
        cbEnhancedDark.FontSize = 13;
        cbEnhancedDark.FontWeight = FontWeight.Bold;
        cbEnhancedDark.TabIndex = 35;
        cbEnhancedDark.Place(373, 78);

        cbListOfNames.Name = "cbListOfNames";
        cbListOfNames.Text = "A List of Names";
        cbListOfNames.FontFamily = Layout.Ui;
        cbListOfNames.FontSize = 13;
        cbListOfNames.FontWeight = FontWeight.Bold;
        cbListOfNames.TabIndex = 36;
        cbListOfNames.Place(3, 103);

        cbWarlockMode.Name = "cbWarlockMode";
        cbWarlockMode.Text = "Warlock Mode";
        cbWarlockMode.FontFamily = Layout.Ui;
        cbWarlockMode.FontSize = 13;
        cbWarlockMode.FontWeight = FontWeight.Bold;
        cbWarlockMode.TabIndex = 37;
        cbWarlockMode.Place(188, 103);

        cbOptionOverride.Name = "cbOptionOverride";
        cbOptionOverride.Text = "Option Override";
        cbOptionOverride.FontFamily = Layout.Ui;
        cbOptionOverride.FontSize = 12;
        cbOptionOverride.FontWeight = FontWeight.Bold;
        cbOptionOverride.Foreground = Brushes.White;
        cbOptionOverride.RightCheck = true;
        cbOptionOverride.TabIndex = 29;
        cbOptionOverride.Place(289, 509);

        btnCopySeed.Name = "btnCopySeed";
        btnCopySeed.Text = "Copy Seed and Equipment";
        btnCopySeed.Width = 194;
        btnCopySeed.Height = 29;
        btnCopySeed.FontFamily = Layout.Ui;
        btnCopySeed.FontSize = 11;
        btnCopySeed.FontWeight = FontWeight.Normal;
        btnCopySeed.IsVisible = false;
        btnCopySeed.TabIndex = 22;
        btnCopySeed.Place(412, 477);

        rtbBingoInformation.Name = "rtbBingoInformation";
        rtbBingoInformation.Text = "Join at: https://bingosync.com/room/wzsisvi7RZygAYPR8Nhm7w\nPassword: 123456";
        rtbBingoInformation.Width = 591;
        rtbBingoInformation.Height = 45;
        rtbBingoInformation.FontFamily = Layout.Ui;
        rtbBingoInformation.FontSize = 12;
        rtbBingoInformation.FontWeight = FontWeight.Normal;
        rtbBingoInformation.Background = Brushes.Black;
        rtbBingoInformation.Foreground = Brushes.White;
        rtbBingoInformation.IsVisible = false;
        rtbBingoInformation.IsReadOnly = true;
        rtbBingoInformation.TabIndex = 23;
        rtbBingoInformation.AcceptsReturn = true;
        rtbBingoInformation.Place(11, 552);

        tabOptions.Name = "tabOptions";
        tabOptions.Width = 592;
        tabOptions.Height = 203;
        tabOptions.FontFamily = Layout.Ui;
        tabOptions.FontSize = 12;
        tabOptions.FontWeight = FontWeight.Bold;
        tabOptions.TabIndex = 24;
        tabOptions.Place(14, 268);

        Randomizations.Name = "Randomizations";
        Randomizations.Width = 584;
        Randomizations.Height = 175;
        Randomizations.Background = Artwork.Gradient(false);
        Randomizations.Foreground = Brushes.White;
        Randomizations.TabIndex = 1;

        tableLayoutPanel2.Name = "tableLayoutPanel2";
        tableLayoutPanel2.Width = 555;
        tableLayoutPanel2.Height = 155;
        tableLayoutPanel2.TabIndex = 29;
        tableLayoutPanel2.Place(14, 10);

        numRandomStats.Name = "numRandomStats";
        numRandomStats.Width = 160;
        numRandomStats.Height = 23;
        numRandomStats.Padding = new Thickness(2, 0);
        numRandomStats.Foreground = Brushes.Black;
        numRandomStats.TabIndex = 33;
        numRandomStats.Maximum = 99;
        numRandomStats.Minimum = 1;
        numRandomStats.Value = 25;
        numRandomStats.Place(188, 93);

        Basics.Name = "Basics";
        Basics.Width = 584;
        Basics.Height = 175;
        Basics.Background = Artwork.Gradient(false);
        Basics.Foreground = Brushes.White;
        Basics.TabIndex = 3;

        tableLayoutPanel1.Name = "tableLayoutPanel1";
        tableLayoutPanel1.Width = 502;
        tableLayoutPanel1.Height = 100;
        tableLayoutPanel1.TabIndex = 36;
        tableLayoutPanel1.Place(41, 56);

        label2.Name = "label2";
        label2.Text = "Indeterminate / Black Box in these checkboxes means \r\nusing the default setting for the selected preset.";
        label2.Padding = new Thickness(2, 0);
        label2.TextAlignment = TextAlignment.Center;
        label2.TabIndex = 29;
        label2.Place(145, 10);

        QoL.Name = "QoL";
        QoL.Width = 584;
        QoL.Height = 175;
        QoL.Background = Artwork.Gradient(false);
        QoL.Foreground = Brushes.White;
        QoL.TabIndex = 5;

        tableLayoutPanel3.Name = "tableLayoutPanel3";
        tableLayoutPanel3.Width = 555;
        tableLayoutPanel3.Height = 155;
        tableLayoutPanel3.TabIndex = 30;
        tableLayoutPanel3.Place(14, 10);

        Additions.Name = "Additions";
        Additions.Width = 584;
        Additions.Height = 175;
        Additions.Background = Artwork.Gradient(false);
        Additions.Foreground = Brushes.White;
        Additions.TabIndex = 0;

        tableLayoutPanel4.Name = "tableLayoutPanel4";
        tableLayoutPanel4.Width = 555;
        tableLayoutPanel4.Height = 155;
        tableLayoutPanel4.TabIndex = 31;
        tableLayoutPanel4.Place(14, 10);

        cbNimbleLiteMode.Name = "cbNimbleLiteMode";
        cbNimbleLiteMode.Text = "Nimble Lite Mode";
        cbNimbleLiteMode.FontFamily = Layout.Ui;
        cbNimbleLiteMode.FontSize = 13;
        cbNimbleLiteMode.FontWeight = FontWeight.Bold;
        cbNimbleLiteMode.TabIndex = 38;
        cbNimbleLiteMode.Place(373, 103);

        Misc.Name = "Misc";
        Misc.Width = 584;
        Misc.Height = 175;
        Misc.Background = Artwork.Gradient(false);
        Misc.Foreground = Brushes.White;
        Misc.TabIndex = 2;

        tableLayoutPanel5.Name = "tableLayoutPanel5";
        tableLayoutPanel5.Width = 555;
        tableLayoutPanel5.Height = 155;
        tableLayoutPanel5.TabIndex = 31;
        tableLayoutPanel5.Place(14, 10);

        cbGoalsList.Name = "cbGoalsList";
        cbGoalsList.Width = 160;
        cbGoalsList.Height = 23;
        cbGoalsList.Background = Brushes.Black;
        cbGoalsList.Foreground = Brushes.White;
        cbGoalsList.IsEnabled = false;
        cbGoalsList.TabIndex = 29;
        cbGoalsList.Place(194, 123);
        cbGoalsList.Items.AddRange(["Default", "All Bosses", "All Relics", "All Bosses & Relics", "All Bosses & Vlad Relics", "Bounty Hunter", "Target Confirmed", "Hitman", "All Bosses & Bounties", "All Bosses, Relics & Bounties"]);

        numBatchSeeds.Name = "numBatchSeeds";
        numBatchSeeds.Width = 160;
        numBatchSeeds.Height = 23;
        numBatchSeeds.Padding = new Thickness(2, 0);
        numBatchSeeds.Foreground = Brushes.Black;
        numBatchSeeds.IsEnabled = false;
        numBatchSeeds.TabIndex = 27;
        numBatchSeeds.Maximum = 1000;
        numBatchSeeds.Minimum = 1;
        numBatchSeeds.Value = 1;
        numBatchSeeds.Place(194, 93);

        cbComplexity.Name = "cbComplexity";
        cbComplexity.Width = 160;
        cbComplexity.Height = 23;
        cbComplexity.Background = Brushes.Black;
        cbComplexity.Foreground = Brushes.White;
        cbComplexity.IsEnabled = false;
        cbComplexity.TabIndex = 18;
        cbComplexity.Place(194, 33);
        cbComplexity.Items.AddRange(["1", "2", "3", "4", "5", "6", "7", "8", "9", "10"]);

        Cosmetics.Name = "Cosmetics";
        Cosmetics.Width = 584;
        Cosmetics.Height = 175;
        Cosmetics.Background = Artwork.Gradient(false);
        Cosmetics.Foreground = Brushes.White;
        Cosmetics.TabIndex = 4;

        pbMapColor.Name = "pbMapColor";
        pbMapColor.Width = 96;
        pbMapColor.Height = 64;
        pbMapColor.Image = Artwork.Get("map_pa10.png");
        pbMapColor.IsVisible = false;
        pbMapColor.TabIndex = 17;
        pbMapColor.Place(381, 2);

        tableLayoutPanel6.Name = "tableLayoutPanel6";
        tableLayoutPanel6.Width = 555;
        tableLayoutPanel6.Height = 155;
        tableLayoutPanel6.TabIndex = 32;
        tableLayoutPanel6.Place(14, 10);

        tabPage1.Name = "tabPage1";
        tabPage1.Width = 584;
        tabPage1.Height = 175;
        tabPage1.Background = Artwork.Gradient(false);
        tabPage1.Foreground = Brushes.White;
        tabPage1.TabIndex = 7;

        tableLayoutPanel8.Name = "tableLayoutPanel8";
        tableLayoutPanel8.Width = 555;
        tableLayoutPanel8.Height = 155;
        tableLayoutPanel8.TabIndex = 33;
        tableLayoutPanel8.Place(14, 10);

        cbRainbowMantle.Name = "cbRainbowMantle";
        cbRainbowMantle.Text = "Rainbow Mantle";
        cbRainbowMantle.FontFamily = Layout.Ui;
        cbRainbowMantle.FontSize = 13;
        cbRainbowMantle.FontWeight = FontWeight.Bold;
        cbRainbowMantle.TabIndex = 37;
        cbRainbowMantle.Place(188, 103);

        tabInformation.Name = "tabInformation";
        tabInformation.Width = 594;
        tabInformation.Height = 164;
        tabInformation.FontFamily = Layout.Ui;
        tabInformation.FontSize = 12;
        tabInformation.FontWeight = FontWeight.Bold;
        tabInformation.TabIndex = 25;
        tabInformation.Place(12, 98);

        BasicInfo.Name = "BasicInfo";
        BasicInfo.Width = 586;
        BasicInfo.Height = 136;
        BasicInfo.Background = Artwork.Gradient(false);
        BasicInfo.Foreground = Brushes.White;
        BasicInfo.TabIndex = 0;

        lblAuthors.Name = "lblAuthors";
        lblAuthors.Text = "Authors:";
        lblAuthors.Padding = new Thickness(2, 0);
        lblAuthors.TabIndex = 28;
        lblAuthors.Place(9, 111);

        lblKnowledge.Name = "lblKnowledge";
        lblKnowledge.Text = "Knowledge Required:";
        lblKnowledge.Padding = new Thickness(2, 0);
        lblKnowledge.TabIndex = 27;
        lblKnowledge.Place(9, 93);

        lblPresetDescription.Name = "lblPresetDescription";
        lblPresetDescription.Text = "Preset Description";
        lblPresetDescription.Width = 571;
        lblPresetDescription.Height = 91;
        lblPresetDescription.FontFamily = Layout.Ui;
        lblPresetDescription.FontSize = 13;
        lblPresetDescription.FontWeight = FontWeight.Normal;
        lblPresetDescription.Foreground = Brushes.White;
        lblPresetDescription.TabIndex = 26;
        lblPresetDescription.Place(9, 3);

        RandomizationDetails.Name = "RandomizationDetails";
        RandomizationDetails.Width = 586;
        RandomizationDetails.Height = 136;
        RandomizationDetails.Background = Artwork.Gradient(false);
        RandomizationDetails.Foreground = Brushes.White;
        RandomizationDetails.TabIndex = 2;

        lnkLocations.Name = "lnkLocations";
        lnkLocations.Text = "More info on Locations";
        lnkLocations.Padding = new Thickness(2, 0);
        lnkLocations.Foreground = Brushes.IndianRed;
        lnkLocations.TabIndex = 32;
        lnkLocations.Place(325, 32);

        lblItemStats.Name = "lblItemStats";
        lblItemStats.Text = "Randomized Item Stats:";
        lblItemStats.Padding = new Thickness(2, 0);
        lblItemStats.TabIndex = 31;
        lblItemStats.Place(103, 83);

        lblComplexity.Name = "lblComplexity";
        lblComplexity.Text = "Minimum Complexity:";
        lblComplexity.Padding = new Thickness(2, 0);
        lblComplexity.TabIndex = 30;
        lblComplexity.Place(103, 57);

        lblExtension.Name = "lblExtension";
        lblExtension.Text = "Relic Extension: ";
        lblExtension.Padding = new Thickness(2, 0);
        lblExtension.TabIndex = 29;
        lblExtension.Place(103, 32);

        AdditionalRules.Name = "AdditionalRules";
        AdditionalRules.Width = 586;
        AdditionalRules.Height = 136;
        AdditionalRules.Background = Artwork.Gradient(false);
        AdditionalRules.Foreground = Brushes.White;
        AdditionalRules.TabIndex = 1;

        lblModLevel.Name = "lblModLevel";
        lblModLevel.Text = "Modification Level:";
        lblModLevel.Padding = new Thickness(2, 0);
        lblModLevel.TabIndex = 33;
        lblModLevel.Place(298, 82);

        lblTransformationFocus.Name = "lblTransformationFocus";
        lblTransformationFocus.Text = "Transformation Focus:";
        lblTransformationFocus.Padding = new Thickness(2, 0);
        lblTransformationFocus.TabIndex = 32;
        lblTransformationFocus.Place(298, 58);

        lblEarlyTransformation.Name = "lblEarlyTransformation";
        lblEarlyTransformation.Text = "Early Transformations:";
        lblEarlyTransformation.Padding = new Thickness(2, 0);
        lblEarlyTransformation.TabIndex = 31;
        lblEarlyTransformation.Place(298, 33);

        lblWinCondition.Name = "lblWinCondition";
        lblWinCondition.Text = "Win Condition:";
        lblWinCondition.Padding = new Thickness(2, 0);
        lblWinCondition.TabIndex = 30;
        lblWinCondition.Place(103, 82);

        lblCompletionPace.Name = "lblCompletionPace";
        lblCompletionPace.Text = "Completion Pace:";
        lblCompletionPace.Padding = new Thickness(2, 0);
        lblCompletionPace.TabIndex = 29;
        lblCompletionPace.Place(103, 58);

        lblCastleType.Name = "lblCastleType";
        lblCastleType.Text = "Castle Type:";
        lblCastleType.Padding = new Thickness(2, 0);
        lblCastleType.TabIndex = 28;
        lblCastleType.Place(103, 33);

        lblBatchSeeds.Name = "lblBatchSeeds";
        lblBatchSeeds.Text = "Seeds Generated: 1 of 10";
        lblBatchSeeds.Width = 160;
        lblBatchSeeds.Height = 21;
        lblBatchSeeds.FontFamily = Layout.Ui;
        lblBatchSeeds.FontSize = 12;
        lblBatchSeeds.FontWeight = FontWeight.Normal;
        lblBatchSeeds.Foreground = Brushes.White;
        lblBatchSeeds.TextAlignment = TextAlignment.Right;
        lblBatchSeeds.VerticalContentAlignment = VerticalAlignment.Center;
        lblBatchSeeds.IsVisible = false;
        lblBatchSeeds.TabIndex = 26;
        lblBatchSeeds.Place(297, 619);

        btnChaosMode.Name = "btnChaosMode";
        btnChaosMode.Text = "Chaos Mode";
        btnChaosMode.Width = 107;
        btnChaosMode.Height = 29;
        btnChaosMode.FontFamily = Layout.Ui;
        btnChaosMode.FontSize = 12;
        btnChaosMode.FontWeight = FontWeight.Bold;
        btnChaosMode.IsVisible = false;
        btnChaosMode.TabIndex = 28;
        btnChaosMode.Place(11, 611);

        Title = "Symphony of the Night Randomizer";
        Width = 618;
        Height = 681;
        Background = Artwork.Gradient(true);

        grpRandomizations.Children.AddRange([lblNextEvent, cbPreset, label1, txtSeed, btnPresetList]);
        tabOptions.AddPage("Randomization", Randomizations);
        tabOptions.AddPage("Basics", Basics);
        tabOptions.AddPage("QoL", QoL);
        tabOptions.AddPage("Additions", Additions);
        tabOptions.AddPage("Misc.", Misc);
        tabOptions.AddPage("Cosmetics", Cosmetics);
        tabOptions.AddPage("Challenges & Dev\'s Stash", tabPage1);
        Randomizations.Children.AddRange([tableLayoutPanel2]);
        tableLayoutPanel2.Children.AddRange([numRandomStats, cbRandomStats, cbAreaRandomizer, cbStartingZoneRando2, cbElementalChaos, cbItemNames, cbRandoShop, cbStartingZoneRando, btnAROptions, cbChaosDrops, cbEnemyStatRando, cbSpikeRoomRando]);
        Basics.Children.AddRange([label2, tableLayoutPanel1]);
        tableLayoutPanel1.Children.AddRange([cbPrologueRewards, cbStartingEquipment, cbRelicLocations, cbItemLocations, cbEnemyDrops, cbTurkeyMode, cbItemStats]);
        QoL.Children.AddRange([tableLayoutPanel3]);
        tableLayoutPanel3.Children.AddRange([cbFastWarp, cbGuaranteedDrops, cbZeroDollarRelic, cbTournamentMode, cbSingleHitGears, cbSimplifiedInputs, cbMagicMax, cbAntiFreeze, cbNoPrologue, cbOpenClockStatue]);
        Additions.Children.AddRange([tableLayoutPanel4]);
        tableLayoutPanel4.Children.AddRange([cbNimbleLiteMode, cbWarlockMode, cbMyPurse, cbGodspeed, cbReverseTeleporter, cbMisteryMode, cbReverseLibraryCard, cbLibShortcut, cbUnlockedMode, cbPotions, cbWingSmashMode, cbLycanMode]);
        Misc.Children.AddRange([tableLayoutPanel5]);
        tableLayoutPanel5.Children.AddRange([cbRelicExtension, cbExtension, cbComplexity, cbBatchGenerate, cbCustomComplexity, numBatchSeeds, cbShowEquipment, cbGoalsList, cbSeasonalPhrases, cbCustomGoals]);
        Cosmetics.Children.AddRange([tableLayoutPanel6, pbMapColor]);
        tableLayoutPanel6.Children.AddRange([button1, cbColorRando, cbExcludeSongs, cbColor, cbMapColor, cbVanillaMusic, cbBossMusic]);
        tabPage1.Children.AddRange([tableLayoutPanel8]);
        tableLayoutPanel8.Children.AddRange([cbRainbowMantle, cbFourBeasts, cbSwordBrawn, cbEnhancedDark, cbInstantDeath, cbMaxMuramasa, cbEnhancedCross, cbLevelOne, cbForbiddenShortcut, cbEntranceTrap, cbListOfNames]);
        tabInformation.AddPage("Preset Details", BasicInfo);
        tabInformation.AddPage("Randomization Details", RandomizationDetails);
        tabInformation.AddPage("Additional Rules", AdditionalRules);
        BasicInfo.Children.AddRange([lblPresetDescription, lblKnowledge, lblAuthors]);
        RandomizationDetails.Children.AddRange([lblExtension, lblComplexity, lblItemStats, lnkLocations]);
        AdditionalRules.Children.AddRange([lblCastleType, lblCompletionPace, lblWinCondition, lblEarlyTransformation, lblTransformationFocus, lblModLevel]);
        Children.AddRange([rtbBingoInformation, lblStartingEquipment, grpRandomizations, btnGeneratePPF, button2, lblSeed, pgbRandomizingProgress, lblTimeGenerating, cbCloseOnGeneration, btnCopySeed, tabOptions, tabInformation, lblBatchSeeds, button3, btnChaosMode, cbOptionOverride]);
        ToolTip.SetTip(cbMisteryMode, "All relics are now secret scrolls. The player can\'t tell which relic it is until they grab it.");
        ToolTip.SetTip(cbEnemyStatRando, "Randomizes enemy stats, resistances and damage types.");
        ToolTip.SetTip(cbExcludeSongs, "Exclude songs from randomization. Does not work if you\'re using vanilla music.");
        ToolTip.SetTip(cbUnlockedMode, "Opens all shortcuts in both castles. (WARNING: This may break logic)");
        ToolTip.SetTip(cbWingSmashMode, "Wing Smash does not end until you drop transformation or bonk against a wall.");
        ToolTip.SetTip(cbFastWarp, "Quickens warp animation when using teleporters.");
        ToolTip.SetTip(cbAreaRandomizer, "Randomizes Red Doors, making them teleport you to another random red door in the same castle.");
        ToolTip.SetTip(cbMyPurse, "Prevents Death from stealing your gear.");
        ToolTip.SetTip(cbMapColor, "Changes the color of the map ingame");
        ToolTip.SetTip(cbColorRando, "Randomizes various color palettes.");
        ToolTip.SetTip(cbRelicExtension, "Modifies the Preset\'s Relic Locations");
        ToolTip.SetTip(cbAntiFreeze, "Removes screen freezes from Level Ups");
        ToolTip.SetTip(cbMagicMax, "Replaces \"Heart Max Ups\" with \"Magic Max Ups\".");
        ToolTip.SetTip(cbTournamentMode, "Changes seed generation and prevents displaying spoilers.\r\nFor use when racing.");
        ToolTip.SetTip(cbCloseOnGeneration, "Close the Randomizer window after a seed finished generating");
        ToolTip.SetTip(cbRandoShop, "Shop prices are randomized ranging from 50% to 150% of their \r\noriginal value and they are shuffled between each other.");
        ToolTip.SetTip(cbStartingZoneRando, "Start in the entrance as usual but after the first Warg, you are\r\nteleported to a random zone in the 1st castle to start the rest of your run.");
        ToolTip.SetTip(cbNoPrologue, "Removes the Prologue from the Game (Also removes any potential rewards from it).");
        ToolTip.SetTip(cbStartingEquipment, "Randomizes the equipment you start the game with.\r\nConsider that Death will try to take your equipment.");
        ToolTip.SetTip(cbItemLocations, "Randomizes the locations of items in the map.");
        ToolTip.SetTip(cbTurkeyMode, "Replaces the subweapons in the glass vats at Alchemy Lab \r\nand Black Marble Gallery with useless turkeys.\r\n");
        ToolTip.SetTip(cbEnemyDrops, "Randomizes the possible drops of enemies.");
        ToolTip.SetTip(cbPrologueRewards, "Randomizes the rewards given by completing the Prologue in different ways.");
        ToolTip.SetTip(cbItemStats, "Randomizes the stats, effects and sprites of all items.\r\nWith this setting enabled, the only way to know what \r\nthe item truly does is by reading its description, which\r\nis always unchanged.");
        ToolTip.SetTip(cbCustomComplexity, "Changes the complexity of the preset. CAUTION: This can break a seed.");
        ToolTip.SetTip(cbRelicLocations, "Randomizes the locations of relics across the castle.\r\nWarning: If you have selected a Relic Extension,\r\nthis setting will be ignored.");
        ToolTip.SetTip(cbStartingZoneRando2, "Start in the entrance as usual but after the first Warg, you are\r\nteleported to a random zone in the 2nd castle to start the rest of your run.");
        ToolTip.SetTip(cbBatchGenerate, "Generate multiple seeds at once.");
        ToolTip.SetTip(cbItemNames, "If enabled alongside Item Stat Randomizer, randomizes the item names.\r\nThe description of the item will tell what the original item is.");
        ToolTip.SetTip(cbGuaranteedDrops, "Guarantees drops from every enemy that has one. Ring of Arcana makes them drop their rare items instead.");
        ToolTip.SetTip(cbReverseLibraryCard, "Allows Library Cards to teleport to the 2nd Castle version of the library.\r\nHold down while using the Library Card to teleport there instead.\r\nOnly works after you have saved Richter.\r\n");
        ToolTip.SetTip(cbCustomGoals, "Changes the complexity of the preset. CAUTION: This can break a seed.");
        ToolTip.SetTip(cbPotions, "Converts Resist Fire, Resist Ice, etc. potions to grant\r\nImmunity to the element in question and allows\r\nthem to grant invincibility frames.\r\n                        ");
        ToolTip.SetTip(cbGodspeed, "Allows Alucard to run by double-pressing in the direction you intend to move in.");
        ToolTip.SetTip(cbLibShortcut, "Opens a shortcut to allow players to swiftly exit the Long Library.");
        ToolTip.SetTip(cbBossMusic, "Separates Boss music and Normal stage music randomization.\r\nPrevents hearing Enchanted Banquet for 10 minutes.");
        ToolTip.SetTip(cbSeasonalPhrases, "If enabled, hides the seasonal phrases (i.e. Pride Month) from the Start Menu\r\nand regular splash text will be shown instead.");
        ToolTip.SetTip(cbElementalChaos, "Randomizes almost every single element in the game.");
        ToolTip.SetTip(cbSimplifiedInputs, "Simplifies inputs so spells no longer need complex sequences to execute. \nL2 for Gravity Boots. \nR3 and any of the following: Left / Right for Hellfire, Up for Soul Steal, and 2x Down for Tetra Spirit");
        ToolTip.SetTip(button3, "Returns all the randomization options to their default value.");
        ToolTip.SetTip(cbSingleHitGears, "Makes all gear puzzles only require one hit to open the respective door.");
        ToolTip.SetTip(cbRandomStats, "Setting this option allows you to change your starting stats\r\nup to the number selected to the right.");
        ToolTip.SetTip(cbOpenClockStatue, "Statue in Clock Room is always open");
        ToolTip.SetTip(cbZeroDollarRelic, "Changes the price of the Shop Relic to 0.");
        ToolTip.SetTip(cbSpikeRoomRando, "Randomizes the dark Spike Room between a set of pre-built room layouts.");
        ToolTip.SetTip(cbLycanMode, "Allows the player to use full wolf at reduced cost.\r\n");
        ToolTip.SetTip(cbReverseTeleporter, "Randomizes where the teleporter pad in Second Castle is located.\r\n");
        ToolTip.SetTip(cbChaosDrops, "Enemies can drop any item in the game. Full chaos!");
        ToolTip.SetTip(cbLevelOne, "Forces Alucard to remain at level 1 the entire seed.");
        ToolTip.SetTip(cbInstantDeath, "Alucard will die if he takes any damage.");
        ToolTip.SetTip(cbFourBeasts, "Enables the use of Four Beasts spell from the Sega Saturn version.");
        ToolTip.SetTip(cbForbiddenShortcut, "Opens a shortcut in Marble Gallery \'Forbidden Route\', \r\nthe red area with Plate Lord and Ctulhu.");
        ToolTip.SetTip(cbMaxMuramasa, "\"Maximizes the attack on the Muramasa.");
        ToolTip.SetTip(cbSwordBrawn, "Allows the Dawn Warriors summoned by Sword of Dawn\r\nto have their strength scaled with Alucard\'s STR stat.");
        ToolTip.SetTip(cbEntranceTrap, "Allows Jewel of Open to open the trap door in the entrance of the castle.");
        ToolTip.SetTip(cbEnhancedCross, "Reduces the cost of the Cross subweapon for Alucard\r\nto 50 hearts and lets it return health.");
        ToolTip.SetTip(cbEnhancedDark, "Reduces the enemy invincibility frames granted by the\r\nShield Rod spell with the Dark Shield from 80 to 10.");
        ToolTip.SetTip(cbListOfNames, "Updates the names of the enemies in the game to\r\nmatch earlier and later entries as well as translations.");
        ToolTip.SetTip(cbWarlockMode, "Enables Warlock Mode allowing the player to use Mist from the\r\nbeginning for free and increasing INT to 99 while lower spell costs.");
        ToolTip.SetTip(cbOptionOverride, "Usually unchecked options will result in the randomizer\nusing the preset definition for that option. Checking\nthis setting will completely override the preset options\nwith the options you have selected, allowing you to \ndisable options that are defined in the preset. When\nenabling this setting, make sure to double-check every\noption you have selected, as it may prevent certain presets\nfrom being completable if you disable their expected settings.\n");
        btnPresetList.Click += btnPresetList_Click;
        txtSeed.Tapped += txtSeed_MouseClick;
        txtSeed.LostFocus += txtSeed_Leave;
        cbPreset.SelectionChanged += cbPreset_SelectedIndexChanged;
        cbPreset.SelectionChanged += cbPreset_SelectedValueChanged;
        cbPreset.PointerMoved += cbPreset_MouseMove;
        button1.Click += button1_Click;
        cbExcludeSongs.IsCheckedChanged += cbExcludeSongs_CheckedChanged;
        cbFastWarp.IsCheckedChanged += checkBox1_CheckedChanged;
        btnAROptions.Click += btnAROptions_Click;
        cbAreaRandomizer.IsCheckedChanged += cbAreaRandomizer_CheckedChanged;
        cbColor.SelectionChanged += cbColor_SelectedIndexChanged;
        cbColor.OnChange(IsEnabledProperty, cbColor_EnabledChanged);
        cbMapColor.IsCheckedChanged += cbMapColor_CheckedChanged;
        cbExtension.OnChange(IsEnabledProperty, cbExtension_EnabledChanged);
        cbRelicExtension.IsCheckedChanged += cbRelicExtension_CheckedChanged;
        btnGeneratePPF.Click += btnConfigure_Click;
        button2.Click += button2_Click;
        lblSeed.Tapped += lblSeed_Click;
        lblStartingEquipment.Tapped += label2_Click;
        randomizerTimer.Tick += randomizerTimer_Tick;
        cbCloseOnGeneration.IsCheckedChanged += cbCloseOnGeneration_CheckedChanged;
        cbCustomComplexity.IsCheckedChanged += cbCustomComplexity_CheckedChanged;
        cbStartingZoneRando2.IsCheckedChanged += cbStartingZoneRando2_CheckedChanged;
        cbBatchGenerate.IsCheckedChanged += cbBatchGenerate_CheckedChanged;
        cbCustomGoals.IsCheckedChanged += cbCustomGoals_CheckedChanged;
        cbSimplifiedInputs.IsCheckedChanged += cbSimplifiedInputs_CheckedChanged;
        button3.Click += button3_Click;
        btnCopySeed.Click += btnCopySeed_Click;
        rtbBingoInformation.Tapped += rtbBingoInformation_LinkClicked;
        Additions.Tapped += Enhancements_Click;
        cbComplexity.SelectionChanged += cbComplexity_SelectedIndexChanged;
        cbComplexity.OnChange(IsEnabledProperty, cbComplexity_EnabledChanged);
        Cosmetics.Tapped += tabPage2_Click;
        lblKnowledge.Tapped += label3_Click;
        lnkLocations.Tapped += lnkLocations_LinkClicked;
        btnChaosMode.Click += btnChaosMode_Click;
        this.Closing += frmRandomizer_FormClosing;
        this.Opened += frmRandomizer_Load;
        this.Opened += frmRandomizer_Shown;
    }
}
