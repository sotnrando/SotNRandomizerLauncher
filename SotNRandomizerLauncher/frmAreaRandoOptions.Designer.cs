namespace SotNRandomizerLauncher;

partial class frmAreaRandoOptions
{
    private readonly CheckBox cbRandomStartingPoint = new();
    private readonly Label label1 = new();
    private readonly Label label2 = new();
    private readonly Label label3 = new();
    private readonly ComboBox cbRelic = new();
    private readonly CheckBox cb2Castle = new();
    private readonly CheckBox cbBlockCaverns = new();
    private readonly CheckBox cbDisableFlash = new();
    private readonly Button btnConfirm = new();

    private void InitializeComponent()
    {
        cbRandomStartingPoint.Name = "cbRandomStartingPoint";
        cbRandomStartingPoint.Text = "Random Starting Point";
        cbRandomStartingPoint.FontFamily = Layout.Ui;
        cbRandomStartingPoint.FontSize = 12;
        cbRandomStartingPoint.FontWeight = FontWeight.Bold;
        cbRandomStartingPoint.TabIndex = 0;
        cbRandomStartingPoint.Place(58, 103);

        label1.Name = "label1";
        label1.Text = "Starting Relic:";
        label1.Padding = new Thickness(2, 0);
        label1.FontFamily = Layout.Ui;
        label1.FontSize = 12;
        label1.FontWeight = FontWeight.Bold;
        label1.TabIndex = 1;
        label1.Place(55, 76);

        label2.Name = "label2";
        label2.Text = "Area Randomizer - Advanced Options";
        label2.Padding = new Thickness(2, 0);
        label2.FontFamily = Layout.Ui;
        label2.FontSize = 12;
        label2.FontWeight = FontWeight.Bold;
        label2.TabIndex = 3;
        label2.Place(96, 9);

        label3.Name = "label3";
        label3.Text = "The options set by default are the recommended ones, which are used in Tournaments and Ranked Races, but feel free to choose any from the list!";
        label3.Width = 394;
        label3.Height = 32;
        label3.TextAlignment = TextAlignment.Center;
        label3.VerticalContentAlignment = VerticalAlignment.Center;
        label3.TabIndex = 4;
        label3.Place(12, 26);

        cbRelic.Name = "cbRelic";
        cbRelic.Width = 226;
        cbRelic.Height = 23;
        cbRelic.Background = Brushes.Black;
        cbRelic.Foreground = Brushes.White;
        cbRelic.TabIndex = 6;
        cbRelic.Place(146, 72);
        cbRelic.Items.AddRange(["Leap Stone", "Gravity Boots", "Soul of Bat", "Spirit Orb", "Faerie Scroll"]);

        cb2Castle.Name = "cb2Castle";
        cb2Castle.Text = "Include 2nd Castle";
        cb2Castle.FontFamily = Layout.Ui;
        cb2Castle.FontSize = 12;
        cb2Castle.FontWeight = FontWeight.Bold;
        cb2Castle.IsEnabled = false;
        cb2Castle.TabIndex = 7;
        cb2Castle.Place(216, 103);

        cbBlockCaverns.Name = "cbBlockCaverns";
        cbBlockCaverns.Text = "Block Caverns on First visit";
        cbBlockCaverns.FontFamily = Layout.Ui;
        cbBlockCaverns.FontSize = 12;
        cbBlockCaverns.FontWeight = FontWeight.Bold;
        cbBlockCaverns.TabIndex = 8;
        cbBlockCaverns.Place(58, 128);

        cbDisableFlash.Name = "cbDisableFlash";
        cbDisableFlash.Text = "Disable Flash Effects";
        cbDisableFlash.FontFamily = Layout.Ui;
        cbDisableFlash.FontSize = 12;
        cbDisableFlash.FontWeight = FontWeight.Bold;
        cbDisableFlash.TabIndex = 9;
        cbDisableFlash.Place(58, 153);

        btnConfirm.Name = "btnConfirm";
        btnConfirm.Text = "Confirm";
        btnConfirm.Width = 244;
        btnConfirm.Height = 31;
        btnConfirm.Foreground = Brushes.Black;
        btnConfirm.TabIndex = 10;
        btnConfirm.Place(86, 191);


        Title = "Area Randomizer Options";
        Width = 413;
        Height = 242;
        FontFamily = Layout.Ui;
        FontSize = 12;
        FontWeight = FontWeight.Normal;
        Background = Artwork.Gradient(true);
        Foreground = Brushes.WhiteSmoke;

        Children.AddRange([cbRandomStartingPoint, label1, label2, label3, cbRelic, cb2Castle, cbBlockCaverns, cbDisableFlash, btnConfirm]);
        ToolTip.SetTip(cbRandomStartingPoint, "Randomizes where you first spawn.");
        ToolTip.SetTip(cb2Castle, "Includes the 2nd Castle for Starting Point Randomization");
        ToolTip.SetTip(cbBlockCaverns, "Block going to the caverns in Area Randomizer mode on the 1st trip through the Entrance.");
        ToolTip.SetTip(cbDisableFlash, "Removes screen flashing effects.");
        cbRandomStartingPoint.IsCheckedChanged += cbRandomStartingPoint_CheckedChanged;
        label2.Tapped += label2_Click;
        btnConfirm.Click += btnConfirm_Click;
    }
}
