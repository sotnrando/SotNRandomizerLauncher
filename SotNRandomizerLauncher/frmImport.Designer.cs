namespace SotNRandomizerLauncher;

partial class frmImport
{
    private readonly Button btnUploadBizHawk = new();
    private readonly Label label2 = new();
    private readonly TextBox txtBizHawkPath = new();
    private readonly Label lblDescription = new();
    private readonly Button btnUploadLiveSplit = new();
    private readonly Label lblBios = new();
    private readonly TextBox txtLiveSplitPath = new();
    private readonly Button btnCancelImport = new();
    private readonly Button btnContinue = new();

    private void InitializeComponent()
    {
        btnUploadBizHawk.Name = "btnUploadBizHawk";
        btnUploadBizHawk.Text = "Select";
        btnUploadBizHawk.Width = 59;
        btnUploadBizHawk.Height = 23;
        btnUploadBizHawk.Foreground = Brushes.Black;
        btnUploadBizHawk.TabIndex = 14;
        btnUploadBizHawk.Place(479, 224);

        label2.Name = "label2";
        label2.Text = "Select your BizHawk folder:";
        label2.Padding = new Thickness(2, 0);
        label2.FontFamily = Layout.Ui;
        label2.FontSize = 13;
        label2.FontWeight = FontWeight.Bold;
        label2.Foreground = Brushes.White;
        label2.TabIndex = 13;
        label2.Place(25, 205);

        txtBizHawkPath.Name = "txtBizHawkPath";
        txtBizHawkPath.Width = 448;
        txtBizHawkPath.Height = 22;
        txtBizHawkPath.IsReadOnly = true;
        txtBizHawkPath.TabIndex = 12;
        txtBizHawkPath.Place(25, 224);

        lblDescription.Name = "lblDescription";
        lblDescription.Text = "You're importing your BizHawk and LiveSplit apps. \nThis is a method only recommended for experienced users who want to keep their settings intact.\nImporting will permanently connect the Launcher to your current installation. The launcher will not modify the settings of either app in any way, and the automatic updates feature will be disabled.\nYou will have to select the Randomized ROM from the Launcher folder in order to use it in the emulator. If you want to proceed, select the folders of LiveSplit and BizHawk below.";
        lblDescription.Width = 516;
        lblDescription.Height = 127;
        lblDescription.FontFamily = Layout.Ui;
        lblDescription.FontSize = 12;
        lblDescription.FontWeight = FontWeight.Bold;
        lblDescription.Foreground = Brushes.White;
        lblDescription.TabIndex = 11;
        lblDescription.Place(22, 9);

        btnUploadLiveSplit.Name = "btnUploadLiveSplit";
        btnUploadLiveSplit.Text = "Select";
        btnUploadLiveSplit.Width = 59;
        btnUploadLiveSplit.Height = 23;
        btnUploadLiveSplit.Foreground = Brushes.Black;
        btnUploadLiveSplit.TabIndex = 10;
        btnUploadLiveSplit.Place(479, 168);

        lblBios.Name = "lblBios";
        lblBios.Text = "Select your LiveSplit folder:";
        lblBios.Padding = new Thickness(2, 0);
        lblBios.FontFamily = Layout.Ui;
        lblBios.FontSize = 13;
        lblBios.FontWeight = FontWeight.Bold;
        lblBios.Foreground = Brushes.White;
        lblBios.TabIndex = 9;
        lblBios.Place(25, 149);

        txtLiveSplitPath.Name = "txtLiveSplitPath";
        txtLiveSplitPath.Width = 448;
        txtLiveSplitPath.Height = 22;
        txtLiveSplitPath.IsReadOnly = true;
        txtLiveSplitPath.TabIndex = 8;
        txtLiveSplitPath.Place(25, 168);

        btnCancelImport.Name = "btnCancelImport";
        btnCancelImport.Text = "Cancel Import";
        btnCancelImport.Width = 134;
        btnCancelImport.Height = 35;
        btnCancelImport.Foreground = Brushes.Black;
        btnCancelImport.TabIndex = 15;
        btnCancelImport.Place(25, 273);

        btnContinue.Name = "btnContinue";
        btnContinue.Text = "Continue";
        btnContinue.Width = 134;
        btnContinue.Height = 35;
        btnContinue.Foreground = Brushes.Black;
        btnContinue.IsEnabled = false;
        btnContinue.TabIndex = 16;
        btnContinue.Place(404, 273);

        Title = "Import Apps";
        Width = 562;
        Height = 330;

        FontFamily = Layout.Ui;
        FontSize = 11;
        FontWeight = FontWeight.Normal;
        Background = Artwork.Gradient(true);
        Foreground = Brushes.White;

        Children.AddRange([txtLiveSplitPath, lblBios, btnUploadLiveSplit, lblDescription, txtBizHawkPath, label2, btnUploadBizHawk, btnCancelImport, btnContinue]);
        btnUploadBizHawk.Click += btnUploadBizHawk_Click;
        btnUploadLiveSplit.Click += btnUploadBios_Click;
        btnCancelImport.Click += btnCancelImport_Click;
        btnContinue.Click += button1_Click;
    }
}
