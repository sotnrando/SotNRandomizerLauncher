namespace SotNRandomizerLauncher;

partial class frmSkinSelection
{
    private readonly PictureBox pbSkinPreview = new();
    private readonly Button btnAlPaletteLeft = new();
    private readonly Button btnAlLinerLeft = new();
    private readonly Button btnAlLinerRight = new();
    private readonly Button btnAlPaletteRight = new();
    private readonly Label lblPalette = new();
    private readonly Label lblAlPalette = new();
    private readonly Label lblAlLiner = new();
    private readonly Label lblWlfLiner = new();
    private readonly Label lblWlfPalette = new();
    private readonly Label label5 = new();
    private readonly Button btnWlfLinerRight = new();
    private readonly Button btnWlfPaletteRight = new();
    private readonly Button btnWlfLinerLeft = new();
    private readonly Button btnWlfPaletteLeft = new();
    private readonly PictureBox pbWolfPreview = new();
    private readonly Button button1 = new();
    private readonly CheckBox cbAlRandomPalette = new();
    private readonly CheckBox cbAlRandomLiner = new();
    private readonly CheckBox cbWlfRandomPalette = new();
    private readonly CheckBox cbWlfRandomLiner = new();

    private void InitializeComponent()
    {
        pbSkinPreview.Name = "pbSkinPreview";
        pbSkinPreview.Width = 64;
        pbSkinPreview.Height = 128;
        pbSkinPreview.TabIndex = 15;
        pbSkinPreview.Stretch = Stretch.Fill;
        pbSkinPreview.Place(130, 33);

        btnAlPaletteLeft.Name = "btnAlPaletteLeft";
        btnAlPaletteLeft.Text = "<";
        btnAlPaletteLeft.Width = 34;
        btnAlPaletteLeft.Height = 23;
        btnAlPaletteLeft.TabIndex = 16;
        btnAlPaletteLeft.Place(73, 65);

        btnAlLinerLeft.Name = "btnAlLinerLeft";
        btnAlLinerLeft.Text = "<";
        btnAlLinerLeft.Width = 34;
        btnAlLinerLeft.Height = 23;
        btnAlLinerLeft.TabIndex = 17;
        btnAlLinerLeft.Place(73, 94);

        btnAlLinerRight.Name = "btnAlLinerRight";
        btnAlLinerRight.Text = ">";
        btnAlLinerRight.Width = 34;
        btnAlLinerRight.Height = 23;
        btnAlLinerRight.TabIndex = 19;
        btnAlLinerRight.Place(219, 94);

        btnAlPaletteRight.Name = "btnAlPaletteRight";
        btnAlPaletteRight.Text = ">";
        btnAlPaletteRight.Width = 34;
        btnAlPaletteRight.Height = 23;
        btnAlPaletteRight.TabIndex = 18;
        btnAlPaletteRight.Place(219, 65);

        lblPalette.Name = "lblPalette";
        lblPalette.Text = "Alucard";
        lblPalette.Width = 100;
        lblPalette.Height = 22;
        lblPalette.FontFamily = Layout.Ui;
        lblPalette.FontSize = 13;
        lblPalette.FontWeight = FontWeight.Bold;
        lblPalette.Foreground = Brushes.White;
        lblPalette.TextAlignment = TextAlignment.Center;
        lblPalette.VerticalContentAlignment = VerticalAlignment.Center;
        lblPalette.TabIndex = 20;
        lblPalette.Place(113, 8);

        lblAlPalette.Name = "lblAlPalette";
        lblAlPalette.Text = "Palette: Default";
        lblAlPalette.Width = 180;
        lblAlPalette.Height = 20;
        lblAlPalette.FontFamily = Layout.Ui;
        lblAlPalette.FontSize = 12;
        lblAlPalette.FontWeight = FontWeight.Bold;
        lblAlPalette.Foreground = Brushes.White;
        lblAlPalette.VerticalContentAlignment = VerticalAlignment.Center;
        lblAlPalette.TabIndex = 21;
        lblAlPalette.Place(99, 164);

        lblAlLiner.Name = "lblAlLiner";
        lblAlLiner.Text = "Liner: Default";
        lblAlLiner.Width = 180;
        lblAlLiner.Height = 20;
        lblAlLiner.FontFamily = Layout.Ui;
        lblAlLiner.FontSize = 12;
        lblAlLiner.FontWeight = FontWeight.Bold;
        lblAlLiner.Foreground = Brushes.White;
        lblAlLiner.VerticalContentAlignment = VerticalAlignment.Center;
        lblAlLiner.TabIndex = 22;
        lblAlLiner.Place(99, 184);

        lblWlfLiner.Name = "lblWlfLiner";
        lblWlfLiner.Text = "Liner: Default";
        lblWlfLiner.Width = 180;
        lblWlfLiner.Height = 20;
        lblWlfLiner.FontFamily = Layout.Ui;
        lblWlfLiner.FontSize = 12;
        lblWlfLiner.FontWeight = FontWeight.Bold;
        lblWlfLiner.Foreground = Brushes.White;
        lblWlfLiner.VerticalContentAlignment = VerticalAlignment.Center;
        lblWlfLiner.TabIndex = 30;
        lblWlfLiner.Place(99, 375);

        lblWlfPalette.Name = "lblWlfPalette";
        lblWlfPalette.Text = "Palette: Default";
        lblWlfPalette.Width = 180;
        lblWlfPalette.Height = 20;
        lblWlfPalette.FontFamily = Layout.Ui;
        lblWlfPalette.FontSize = 12;
        lblWlfPalette.FontWeight = FontWeight.Bold;
        lblWlfPalette.Foreground = Brushes.White;
        lblWlfPalette.VerticalContentAlignment = VerticalAlignment.Center;
        lblWlfPalette.TabIndex = 29;
        lblWlfPalette.Place(99, 355);

        label5.Name = "label5";
        label5.Text = "Wolf";
        label5.Width = 100;
        label5.Height = 22;
        label5.FontFamily = Layout.Ui;
        label5.FontSize = 13;
        label5.FontWeight = FontWeight.Bold;
        label5.Foreground = Brushes.White;
        label5.TextAlignment = TextAlignment.Center;
        label5.VerticalContentAlignment = VerticalAlignment.Center;
        label5.TabIndex = 28;
        label5.Place(113, 206);

        btnWlfLinerRight.Name = "btnWlfLinerRight";
        btnWlfLinerRight.Text = ">";
        btnWlfLinerRight.Width = 34;
        btnWlfLinerRight.Height = 23;
        btnWlfLinerRight.TabIndex = 27;
        btnWlfLinerRight.Place(219, 292);

        btnWlfPaletteRight.Name = "btnWlfPaletteRight";
        btnWlfPaletteRight.Text = ">";
        btnWlfPaletteRight.Width = 34;
        btnWlfPaletteRight.Height = 23;
        btnWlfPaletteRight.TabIndex = 26;
        btnWlfPaletteRight.Place(219, 263);

        btnWlfLinerLeft.Name = "btnWlfLinerLeft";
        btnWlfLinerLeft.Text = "<";
        btnWlfLinerLeft.Width = 34;
        btnWlfLinerLeft.Height = 23;
        btnWlfLinerLeft.TabIndex = 25;
        btnWlfLinerLeft.Place(73, 292);

        btnWlfPaletteLeft.Name = "btnWlfPaletteLeft";
        btnWlfPaletteLeft.Text = "<";
        btnWlfPaletteLeft.Width = 34;
        btnWlfPaletteLeft.Height = 23;
        btnWlfPaletteLeft.TabIndex = 24;
        btnWlfPaletteLeft.Place(73, 263);

        pbWolfPreview.Name = "pbWolfPreview";
        pbWolfPreview.Width = 100;
        pbWolfPreview.Height = 120;
        pbWolfPreview.TabIndex = 23;
        pbWolfPreview.Stretch = Stretch.Fill;
        pbWolfPreview.Place(113, 232);

        button1.Name = "button1";
        button1.Text = "Save Selection";
        button1.Width = 143;
        button1.Height = 31;
        button1.TabIndex = 31;
        button1.Place(93, 407);

        cbAlRandomPalette.Name = "cbAlRandomPalette";
        cbAlRandomPalette.Text = "Random";
        cbAlRandomPalette.FontSize = 11;
        cbAlRandomPalette.FontWeight = FontWeight.Normal;
        cbAlRandomPalette.FontFamily = Layout.Sans;
        cbAlRandomPalette.Foreground = Brushes.White;
        cbAlRandomPalette.RightCheck = true;
        cbAlRandomPalette.TabIndex = 32;
        cbAlRandomPalette.Place(27, 167);

        cbAlRandomLiner.Name = "cbAlRandomLiner";
        cbAlRandomLiner.Text = "Random";
        cbAlRandomLiner.FontSize = 11;
        cbAlRandomLiner.FontWeight = FontWeight.Normal;
        cbAlRandomLiner.FontFamily = Layout.Sans;
        cbAlRandomLiner.Foreground = Brushes.White;
        cbAlRandomLiner.RightCheck = true;
        cbAlRandomLiner.TabIndex = 33;
        cbAlRandomLiner.Place(27, 187);

        cbWlfRandomPalette.Name = "cbWlfRandomPalette";
        cbWlfRandomPalette.Text = "Random";
        cbWlfRandomPalette.FontSize = 11;
        cbWlfRandomPalette.FontWeight = FontWeight.Normal;
        cbWlfRandomPalette.FontFamily = Layout.Sans;
        cbWlfRandomPalette.Foreground = Brushes.White;
        cbWlfRandomPalette.RightCheck = true;
        cbWlfRandomPalette.TabIndex = 34;
        cbWlfRandomPalette.Place(27, 358);

        cbWlfRandomLiner.Name = "cbWlfRandomLiner";
        cbWlfRandomLiner.Text = "Random";
        cbWlfRandomLiner.FontSize = 11;
        cbWlfRandomLiner.FontWeight = FontWeight.Normal;
        cbWlfRandomLiner.FontFamily = Layout.Sans;
        cbWlfRandomLiner.Foreground = Brushes.White;
        cbWlfRandomLiner.RightCheck = true;
        cbWlfRandomLiner.TabIndex = 35;
        cbWlfRandomLiner.Place(27, 378);

        Title = "Choose Skin";
        Width = 327;
        Height = 450;
        Background = Artwork.Gradient(true);

        Children.AddRange([pbSkinPreview, btnAlPaletteLeft, btnAlLinerLeft, btnAlPaletteRight, btnAlLinerRight, lblPalette, lblAlPalette, lblAlLiner, pbWolfPreview, btnWlfPaletteLeft, btnWlfLinerLeft, btnWlfPaletteRight, btnWlfLinerRight, label5, lblWlfPalette, lblWlfLiner, button1, cbAlRandomPalette, cbAlRandomLiner, cbWlfRandomPalette, cbWlfRandomLiner]);
        btnAlPaletteLeft.Click += btnAlPaletteLeft_Click;
        btnAlLinerLeft.Click += btnAlLinerLeft_Click;
        btnAlLinerRight.Click += btnAlLinerRight_Click;
        btnAlPaletteRight.Click += btnAlPaletteRight_Click;
        lblPalette.Tapped += lblPalette_Click;
        btnWlfLinerRight.Click += btnWlfLinerRight_Click;
        btnWlfPaletteRight.Click += btnWlfPaletteRight_Click;
        btnWlfLinerLeft.Click += btnWlfLinerLeft_Click;
        btnWlfPaletteLeft.Click += btnWlfPaletteLeft_Click;
        button1.Click += button1_Click;
        cbAlRandomPalette.IsCheckedChanged += cbAlRandomPalette_CheckedChanged;
        cbAlRandomLiner.IsCheckedChanged += cbAlRandomLiner_CheckedChanged;
        cbWlfRandomPalette.IsCheckedChanged += cbWlfRandomPalette_CheckedChanged;
        cbWlfRandomLiner.IsCheckedChanged += cbWlfRandomLiner_CheckedChanged;
        this.Opened += frmSkinSelection_Load;
    }
}
