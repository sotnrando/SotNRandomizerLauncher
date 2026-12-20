namespace SotNRandomizerLauncher;

partial class frmChaosMode
{
    private readonly Label label5 = new();
    private readonly Label label4 = new();
    private readonly ComboBox cbPresetGroup = new();
    private readonly ComboBox cbSettingsGroup = new();
    private readonly Button btnConfirm = new();
    private readonly Label lblDescription = new();
    private readonly Label label2 = new();
    private readonly Label label1 = new();
    private readonly Label lblPresetsIncluded = new();
    private readonly Label lblSettingsIncluded = new();
    private readonly GroupFrame grpForceSettings = new();
    private readonly CheckBox cbForcePrologue = new();
    private readonly CheckBox cbForceStartingEquipment = new();
    private readonly CheckBox cbForceItemLocations = new();
    private readonly CheckBox cbForceEnemyDrops = new();
    private readonly Label label3 = new();
    private readonly CheckBox cbForceEasy = new();
    private readonly CheckBox cbForceTournament = new();

    private void InitializeComponent()
    {
        label5.Name = "label5";
        label5.Text = "Presets included in the group:";
        label5.Padding = new Thickness(2, 0);
        label5.FontFamily = Layout.Ui;
        label5.FontSize = 11;
        label5.FontWeight = FontWeight.Normal;
        label5.Foreground = Brushes.White;
        label5.TabIndex = 19;
        label5.Place(212, 209);

        label4.Name = "label4";
        label4.Text = "Settings included in the group:";
        label4.Padding = new Thickness(2, 0);
        label4.FontFamily = Layout.Ui;
        label4.FontSize = 11;
        label4.FontWeight = FontWeight.Normal;
        label4.Foreground = Brushes.White;
        label4.TabIndex = 18;
        label4.Place(206, 93);

        cbPresetGroup.Name = "cbPresetGroup";
        cbPresetGroup.Width = 132;
        cbPresetGroup.Height = 21;
        cbPresetGroup.TabIndex = 17;
        cbPresetGroup.Place(71, 268);
        cbPresetGroup.Items.AddRange(["Full Chaos", "Classics", "Transform", "Broken Sequence", "Enemy Hunter", "Long Journey", "Chaotic Mix", "New Mechanics", "Limited Power", "One Castle", "Unique Gimmicks"]);

        cbSettingsGroup.Name = "cbSettingsGroup";
        cbSettingsGroup.Width = 132;
        cbSettingsGroup.Height = 21;
        cbSettingsGroup.TabIndex = 16;
        cbSettingsGroup.Place(71, 156);
        cbSettingsGroup.Items.AddRange(["Full Chaos", "Basics", "Additions", "Visuals", "Chaos Castle"]);

        btnConfirm.Name = "btnConfirm";
        btnConfirm.Text = "Shuffle the Chaos!";
        btnConfirm.Width = 131;
        btnConfirm.Height = 30;
        btnConfirm.FontFamily = Layout.Ui;
        btnConfirm.FontSize = 12;
        btnConfirm.FontWeight = FontWeight.Normal;
        btnConfirm.TabIndex = 15;
        btnConfirm.Place(180, 486);

        lblDescription.Name = "lblDescription";
        lblDescription.Text = "Welcome to Chaos Mode! Choose a group of Settings and Presets.\nAny settings included in the group will be randomized, and the preset\nwill be one of the presets part of the presets group of your choice!\n";
        lblDescription.Padding = new Thickness(2, 0);
        lblDescription.FontFamily = Layout.Ui;
        lblDescription.FontSize = 11;
        lblDescription.FontWeight = FontWeight.Normal;
        lblDescription.Foreground = Brushes.White;
        lblDescription.TabIndex = 14;
        lblDescription.Place(68, 22);

        label2.Name = "label2";
        label2.Text = "Presets Group";
        label2.Width = 135;
        label2.Height = 34;
        label2.FontFamily = Layout.Ui;
        label2.FontSize = 11;
        label2.FontWeight = FontWeight.Bold;
        label2.Foreground = Brushes.White;
        label2.TextAlignment = TextAlignment.Center;
        label2.VerticalContentAlignment = VerticalAlignment.Center;
        label2.TabIndex = 13;
        label2.Place(68, 238);

        label1.Name = "label1";
        label1.Text = "Settings Group";
        label1.Width = 135;
        label1.Height = 34;
        label1.FontFamily = Layout.Ui;
        label1.FontSize = 11;
        label1.FontWeight = FontWeight.Bold;
        label1.Foreground = Brushes.White;
        label1.TextAlignment = TextAlignment.Center;
        label1.VerticalContentAlignment = VerticalAlignment.Center;
        label1.TabIndex = 12;
        label1.Place(68, 126);

        lblPresetsIncluded.Name = "lblPresetsIncluded";
        lblPresetsIncluded.Text = " ";
        lblPresetsIncluded.Width = 286;
        lblPresetsIncluded.Height = 115;
        lblPresetsIncluded.FontFamily = Layout.Ui;
        lblPresetsIncluded.FontSize = 11;
        lblPresetsIncluded.FontWeight = FontWeight.Normal;
        lblPresetsIncluded.Foreground = Brushes.White;
        lblPresetsIncluded.TabIndex = 20;
        lblPresetsIncluded.Place(212, 226);

        lblSettingsIncluded.Name = "lblSettingsIncluded";
        lblSettingsIncluded.Text = " ";
        lblSettingsIncluded.Width = 292;
        lblSettingsIncluded.Height = 99;
        lblSettingsIncluded.FontFamily = Layout.Ui;
        lblSettingsIncluded.FontSize = 11;
        lblSettingsIncluded.FontWeight = FontWeight.Normal;
        lblSettingsIncluded.Foreground = Brushes.White;
        lblSettingsIncluded.TabIndex = 21;
        lblSettingsIncluded.Place(206, 110);

        grpForceSettings.Name = "grpForceSettings";
        grpForceSettings.Caption = "Forced Settings";
        grpForceSettings.Width = 364;
        grpForceSettings.Height = 112;
        grpForceSettings.Foreground = Brushes.White;
        grpForceSettings.TabIndex = 22;
        grpForceSettings.Place(71, 351);

        cbForcePrologue.Name = "cbForcePrologue";
        cbForcePrologue.Text = "Prologue Rewards";
        cbForcePrologue.TabIndex = 27;
        cbForcePrologue.Place(191, 84);

        cbForceStartingEquipment.Name = "cbForceStartingEquipment";
        cbForceStartingEquipment.Text = "Starting Equipment";
        cbForceStartingEquipment.TabIndex = 26;
        cbForceStartingEquipment.Place(24, 84);

        cbForceItemLocations.Name = "cbForceItemLocations";
        cbForceItemLocations.Text = "Item Locations";
        cbForceItemLocations.TabIndex = 25;
        cbForceItemLocations.Place(191, 61);

        cbForceEnemyDrops.Name = "cbForceEnemyDrops";
        cbForceEnemyDrops.Text = "Enemy Drops";
        cbForceEnemyDrops.TabIndex = 24;
        cbForceEnemyDrops.Place(24, 61);

        label3.Name = "label3";
        label3.Text = "Any settings enabled here will be enabled regardless of Chaos";
        label3.Padding = new Thickness(2, 0);
        label3.FontFamily = Layout.Ui;
        label3.FontSize = 11;
        label3.FontWeight = FontWeight.Normal;
        label3.Foreground = Brushes.White;
        label3.TabIndex = 23;
        label3.Place(21, 18);

        cbForceEasy.Name = "cbForceEasy";
        cbForceEasy.Text = "Easy Mode";
        cbForceEasy.TabIndex = 1;
        cbForceEasy.Place(191, 38);

        cbForceTournament.Name = "cbForceTournament";
        cbForceTournament.Text = "Tournament Mode";
        cbForceTournament.TabIndex = 0;
        cbForceTournament.Place(24, 38);

        Title = "Chaos Mode";
        Width = 510;
        Height = 528;
        FontFamily = Layout.Ui;
        FontSize = 11;
        FontWeight = FontWeight.Normal;
        Background = Artwork.Gradient(true);

        grpForceSettings.Children.AddRange([cbForceTournament, cbForceEasy, label3, cbForceEnemyDrops, cbForceItemLocations, cbForceStartingEquipment, cbForcePrologue]);
        Children.AddRange([label1, label2, lblDescription, btnConfirm, cbSettingsGroup, cbPresetGroup, label4, label5, lblPresetsIncluded, lblSettingsIncluded, grpForceSettings]);
        cbPresetGroup.SelectionChanged += cbPresetGroup_SelectedIndexChanged;
        cbSettingsGroup.SelectionChanged += cbSettingsGroup_SelectedIndexChanged;
        btnConfirm.Click += btnConfirm_Click;
    }
}
