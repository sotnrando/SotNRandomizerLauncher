namespace SotNRandomizerLauncher;

partial class frmConfigure
{
    private readonly TextBox txtBiosPath = new();
    private readonly Label lblBios = new();
    private readonly Button btnUploadBios = new();
    private readonly Label lblDescription = new();
    private readonly Label label1 = new();
    private readonly Button btnUploadTrack1 = new();
    private readonly Label label2 = new();
    private readonly TextBox txtTrack1Path = new();
    private readonly Button btnUploadTrack2 = new();
    private readonly Label label3 = new();
    private readonly TextBox txtTrack2Path = new();
    private readonly Button btnUploadCue = new();
    private readonly Label label4 = new();
    private readonly TextBox txtCuePath = new();
    private readonly Button btnContinue = new();
    private readonly Button btnExit = new();
    private readonly CheckBox cbImport = new();
    private readonly GroupFrame grpEmulation = new();
    private readonly Label lblCurrentCore = new();
    private readonly Button btnChangeCore = new();
    private readonly CheckBox cbMapTracker = new();
    private readonly Button btnDeleteUserData = new();
    private readonly Button btnReinstall = new();
    private readonly GroupFrame grpLauncherSettings = new();
    private readonly Button btnDeleteCustomPresets = new();
    private readonly Button btnCustomPreset = new();
    private readonly Button button1 = new();
    private readonly CheckBox cbLiveSplit = new();
    private readonly CheckBox cbOpenRandomizerTools = new();

    private void InitializeComponent()
    {
        txtBiosPath.Name = "txtBiosPath";
        txtBiosPath.Width = 448;
        txtBiosPath.Height = 20;
        txtBiosPath.IsReadOnly = true;
        txtBiosPath.TabIndex = 0;
        txtBiosPath.Place(44, 207);

        lblBios.Name = "lblBios";
        lblBios.Text = "Select your BIOS (scph7003.bin) file:";
        lblBios.Padding = new Thickness(2, 0);
        lblBios.FontFamily = Layout.Ui;
        lblBios.FontSize = 13;
        lblBios.FontWeight = FontWeight.Bold;
        lblBios.Foreground = Brushes.White;
        lblBios.TabIndex = 1;
        lblBios.Place(44, 188);

        btnUploadBios.Name = "btnUploadBios";
        btnUploadBios.Text = "Select";
        btnUploadBios.Width = 59;
        btnUploadBios.Height = 23;
        btnUploadBios.TabIndex = 2;
        btnUploadBios.Place(498, 205);

        lblDescription.Name = "lblDescription";
        lblDescription.Text = "Before we begin, we need these 4 files to setup the launcher. They must be specifically those files with the given names. They're the Console BIOS and the game ROM.\n-Required BIOS: SCPH-7003.\n-Required Game ROM version: SLUS-00067 (2 bin, 1 cue)\nIf you don't have them, you can probably find them online somewhere. Please don't ask for them in the discord as distributing these files is not legal and therefore not allowed there.\nUpon pressing Confirm, the latest version of LiveSplit, Bizhawk and SotN Rando Tools will be installed.";
        lblDescription.Width = 516;
        lblDescription.Height = 139;
        lblDescription.FontFamily = Layout.Ui;
        lblDescription.FontSize = 12;
        lblDescription.FontWeight = FontWeight.Bold;
        lblDescription.Foreground = Brushes.White;
        lblDescription.TabIndex = 3;
        lblDescription.Place(41, 48);

        label1.Name = "label1";
        label1.Text = "Welcome to Symphony of the Night Randomizer Launcher";
        label1.Padding = new Thickness(2, 0);
        label1.FontFamily = Layout.Ui;
        label1.FontSize = 13;
        label1.FontWeight = FontWeight.Bold;
        label1.Foreground = Brushes.White;
        label1.TabIndex = 4;
        label1.Place(101, 9);

        btnUploadTrack1.Name = "btnUploadTrack1";
        btnUploadTrack1.Text = "Select";
        btnUploadTrack1.Width = 59;
        btnUploadTrack1.Height = 23;
        btnUploadTrack1.TabIndex = 7;
        btnUploadTrack1.Place(498, 260);

        label2.Name = "label2";
        label2.Text = "Select \"Castlevania - Symphony of the Night (USA) (Track 1).bin\" file:";
        label2.Padding = new Thickness(2, 0);
        label2.FontFamily = Layout.Ui;
        label2.FontSize = 13;
        label2.FontWeight = FontWeight.Bold;
        label2.Foreground = Brushes.White;
        label2.TabIndex = 6;
        label2.Place(44, 244);

        txtTrack1Path.Name = "txtTrack1Path";
        txtTrack1Path.Width = 448;
        txtTrack1Path.Height = 20;
        txtTrack1Path.IsReadOnly = true;
        txtTrack1Path.TabIndex = 5;
        txtTrack1Path.Place(44, 263);

        btnUploadTrack2.Name = "btnUploadTrack2";
        btnUploadTrack2.Text = "Select";
        btnUploadTrack2.Width = 59;
        btnUploadTrack2.Height = 23;
        btnUploadTrack2.TabIndex = 10;
        btnUploadTrack2.Place(498, 317);

        label3.Name = "label3";
        label3.Text = "Select \"Castlevania - Symphony of the Night (USA) (Track 2).bin\" file:";
        label3.Padding = new Thickness(2, 0);
        label3.FontFamily = Layout.Ui;
        label3.FontSize = 13;
        label3.FontWeight = FontWeight.Bold;
        label3.Foreground = Brushes.White;
        label3.TabIndex = 9;
        label3.Place(44, 301);

        txtTrack2Path.Name = "txtTrack2Path";
        txtTrack2Path.Width = 448;
        txtTrack2Path.Height = 20;
        txtTrack2Path.IsReadOnly = true;
        txtTrack2Path.TabIndex = 8;
        txtTrack2Path.Place(44, 320);

        btnUploadCue.Name = "btnUploadCue";
        btnUploadCue.Text = "Select";
        btnUploadCue.Width = 59;
        btnUploadCue.Height = 23;
        btnUploadCue.TabIndex = 13;
        btnUploadCue.Place(498, 377);

        label4.Name = "label4";
        label4.Text = "Select \"Castlevania - Symphony of the Night (USA).cue\" file:";
        label4.Padding = new Thickness(2, 0);
        label4.FontFamily = Layout.Ui;
        label4.FontSize = 13;
        label4.FontWeight = FontWeight.Bold;
        label4.Foreground = Brushes.White;
        label4.TabIndex = 12;
        label4.Place(44, 361);

        txtCuePath.Name = "txtCuePath";
        txtCuePath.Width = 448;
        txtCuePath.Height = 20;
        txtCuePath.IsReadOnly = true;
        txtCuePath.TabIndex = 11;
        txtCuePath.Place(44, 380);

        btnContinue.Name = "btnContinue";
        btnContinue.Text = "Confirm";
        btnContinue.Width = 134;
        btnContinue.Height = 35;
        btnContinue.IsEnabled = false;
        btnContinue.TabIndex = 14;
        btnContinue.Place(423, 428);

        btnExit.Name = "btnExit";
        btnExit.Text = "Exit Launcher";
        btnExit.Width = 104;
        btnExit.Height = 23;
        btnExit.TabIndex = 15;
        btnExit.Place(44, 440);

        cbImport.Name = "cbImport";
        cbImport.Text = "I want to use my own install\r\n of Bizhawk and LiveSplit";
        cbImport.FontFamily = Layout.Ui;
        cbImport.FontSize = 11;
        cbImport.FontWeight = FontWeight.Normal;
        cbImport.Foreground = Brushes.White;
        cbImport.TabIndex = 16;
        cbImport.Place(247, 431);

        grpEmulation.Name = "grpEmulation";
        grpEmulation.Caption = "Emulation Settings";
        grpEmulation.Width = 189;
        grpEmulation.Height = 145;
        grpEmulation.FontFamily = Layout.Ui;
        grpEmulation.FontSize = 11;
        grpEmulation.FontWeight = FontWeight.Bold;
        grpEmulation.Foreground = Brushes.White;
        grpEmulation.IsVisible = false;
        grpEmulation.TabIndex = 18;
        grpEmulation.Place(44, 40);

        lblCurrentCore.Name = "lblCurrentCore";
        lblCurrentCore.Text = "Core Installed: Classic Core";
        lblCurrentCore.Padding = new Thickness(2, 0);
        lblCurrentCore.FontFamily = Layout.Ui;
        lblCurrentCore.FontSize = 11;
        lblCurrentCore.FontWeight = FontWeight.Bold;
        lblCurrentCore.Foreground = Brushes.White;
        lblCurrentCore.TabIndex = 19;
        lblCurrentCore.Place(11, 18);

        btnChangeCore.Name = "btnChangeCore";
        btnChangeCore.Text = "Change to Fast Core";
        btnChangeCore.Width = 164;
        btnChangeCore.Height = 29;
        btnChangeCore.FontFamily = Layout.Ui;
        btnChangeCore.FontSize = 11;
        btnChangeCore.FontWeight = FontWeight.Normal;
        btnChangeCore.Foreground = Brushes.Black;
        btnChangeCore.TabIndex = 7;
        btnChangeCore.Place(14, 34);

        cbMapTracker.Name = "cbMapTracker";
        cbMapTracker.Text = "Open Area Rando Map Tracker on Play";
        cbMapTracker.TabIndex = 2;
        cbMapTracker.Place(8, 98);

        btnDeleteUserData.Name = "btnDeleteUserData";
        btnDeleteUserData.Text = "Delete User Data";
        btnDeleteUserData.Width = 145;
        btnDeleteUserData.Height = 22;
        btnDeleteUserData.FontFamily = Layout.Ui;
        btnDeleteUserData.FontSize = 11;
        btnDeleteUserData.FontWeight = FontWeight.Normal;
        btnDeleteUserData.Foreground = Brushes.Black;
        btnDeleteUserData.TabIndex = 24;
        btnDeleteUserData.Place(8, 44);

        btnReinstall.Name = "btnReinstall";
        btnReinstall.Text = "Reinstall all Tools";
        btnReinstall.Width = 145;
        btnReinstall.Height = 22;
        btnReinstall.FontFamily = Layout.Ui;
        btnReinstall.FontSize = 11;
        btnReinstall.FontWeight = FontWeight.Normal;
        btnReinstall.Foreground = Brushes.Black;
        btnReinstall.TabIndex = 25;
        btnReinstall.Place(8, 72);

        grpLauncherSettings.Name = "grpLauncherSettings";
        grpLauncherSettings.Caption = "Launcher Settings";
        grpLauncherSettings.Width = 318;
        grpLauncherSettings.Height = 145;
        grpLauncherSettings.FontFamily = Layout.Ui;
        grpLauncherSettings.FontSize = 11;
        grpLauncherSettings.FontWeight = FontWeight.Bold;
        grpLauncherSettings.Foreground = Brushes.White;
        grpLauncherSettings.IsVisible = false;
        grpLauncherSettings.TabIndex = 20;
        grpLauncherSettings.Place(239, 40);

        btnDeleteCustomPresets.Name = "btnDeleteCustomPresets";
        btnDeleteCustomPresets.Text = "Delete all Custom Presets";
        btnDeleteCustomPresets.Width = 145;
        btnDeleteCustomPresets.Height = 22;
        btnDeleteCustomPresets.FontFamily = Layout.Ui;
        btnDeleteCustomPresets.FontSize = 11;
        btnDeleteCustomPresets.FontWeight = FontWeight.Normal;
        btnDeleteCustomPresets.Foreground = Brushes.Black;
        btnDeleteCustomPresets.TabIndex = 23;
        btnDeleteCustomPresets.Place(167, 72);

        btnCustomPreset.Name = "btnCustomPreset";
        btnCustomPreset.Text = "Add Custom Preset";
        btnCustomPreset.Width = 145;
        btnCustomPreset.Height = 22;
        btnCustomPreset.FontFamily = Layout.Ui;
        btnCustomPreset.FontSize = 11;
        btnCustomPreset.FontWeight = FontWeight.Normal;
        btnCustomPreset.Foreground = Brushes.Black;
        btnCustomPreset.TabIndex = 22;
        btnCustomPreset.Place(167, 44);

        button1.Name = "button1";
        button1.Text = "Open ROM Folder";
        button1.Width = 145;
        button1.Height = 22;
        button1.FontFamily = Layout.Ui;
        button1.FontSize = 11;
        button1.FontWeight = FontWeight.Normal;
        button1.Foreground = Brushes.Black;
        button1.TabIndex = 21;
        button1.Place(167, 16);

        cbLiveSplit.Name = "cbLiveSplit";
        cbLiveSplit.Text = "Open LiveSplit on Play";
        cbLiveSplit.TabIndex = 0;
        cbLiveSplit.IsChecked = true;
        cbLiveSplit.Place(8, 21);

        cbOpenRandomizerTools.Name = "cbOpenRandomizerTools";
        cbOpenRandomizerTools.Text = "Open Randomizer Tools on Play";
        cbOpenRandomizerTools.TabIndex = 26;
        cbOpenRandomizerTools.Place(8, 119);

        Title = "Symphony of the Night Randomizer Launcher - Setup";
        Width = 595;
        Height = 481;

        Background = Artwork.Gradient(false);

        grpEmulation.Children.AddRange([btnChangeCore, lblCurrentCore]);
        grpLauncherSettings.Children.AddRange([cbLiveSplit, cbMapTracker, button1, btnCustomPreset, btnDeleteCustomPresets, btnDeleteUserData, btnReinstall, cbOpenRandomizerTools]);
        Children.AddRange([txtBiosPath, lblBios, btnUploadBios, lblDescription, label1, txtTrack1Path, label2, btnUploadTrack1, txtTrack2Path, label3, btnUploadTrack2, txtCuePath, label4, btnUploadCue, btnContinue, btnExit, cbImport, grpEmulation, grpLauncherSettings]);
        ToolTip.SetTip(btnChangeCore, "Changing to the Fast Core will improve performance and allow you to play the \r\nnewest presets, but will make it impossible to run other games with the emulator");
        ToolTip.SetTip(cbMapTracker, "Enables the Map Tracker used in Area Randomizer Seeds");
        ToolTip.SetTip(btnDeleteUserData, "Unlinks this Launcher installation from your Discord Account. \r\nThis means next time you open the Profile section, you will be\r\nprompted to select your Discord username again.");
        ToolTip.SetTip(btnReinstall, "Reinstalls all the tools: LiveSplit, RandoTools and BizHawk.\r\nWARNING: All custom configs and settings will be overridden.");
        ToolTip.SetTip(cbOpenRandomizerTools, "Enables the Map Tracker used in Area Randomizer Seeds");
        btnUploadBios.Click += btnUploadBios_Click;
        lblDescription.Tapped += lblDescription_Click;
        btnUploadTrack1.Click += btnUploadTrack1_Click;
        btnUploadTrack2.Click += btnUploadTrack2_Click;
        btnUploadCue.Click += btnUploadCue_Click;
        btnContinue.Click += btnContinue_Click;
        btnExit.Click += btnExit_Click;
        lblCurrentCore.Tapped += label5_Click;
        btnChangeCore.Click += btnChangeCore_Click;
        cbMapTracker.IsCheckedChanged += cbMapTracker_CheckedChanged;
        btnDeleteUserData.Click += button2_Click;
        btnReinstall.Click += btnReinstall_Click;
        btnDeleteCustomPresets.Click += btnDeleteCustomPresets_Click;
        btnCustomPreset.Click += btnCustomPreset_Click;
        button1.Click += button1_Click;
        cbLiveSplit.IsCheckedChanged += cbLiveSplit_CheckedChanged;
        cbOpenRandomizerTools.IsCheckedChanged += cbOpenRandomizerTools_CheckedChanged;
    }
}
