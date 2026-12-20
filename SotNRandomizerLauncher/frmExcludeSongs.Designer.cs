namespace SotNRandomizerLauncher;

partial class frmExcludeSongs
{
    private readonly ListBox lstSongsAvailable = new();
    private readonly Label label1 = new();
    private readonly ListBox lstSongsExcluded = new();
    private readonly Button btnExclude = new();
    private readonly Label label2 = new();
    private readonly Label label3 = new();
    private readonly Button btnInclude = new();
    private readonly Button btnConfirm = new();

    private void InitializeComponent()
    {
        lstSongsAvailable.Name = "lstSongsAvailable";
        lstSongsAvailable.Width = 171;
        lstSongsAvailable.Height = 139;
        lstSongsAvailable.FontFamily = Layout.Ui;
        lstSongsAvailable.FontSize = 12;
        lstSongsAvailable.FontWeight = FontWeight.Normal;
        lstSongsAvailable.TabIndex = 0;
        lstSongsAvailable.Place(43, 53);
        lstSongsAvailable.Items.AddRange(["Lost Painting", "Curse Zone", "Requiem For The Gods", "Rainbow Cemetary", "Wood Carving Partita", "Crystal Teardrops", "Marble Gallery", "Draculas Castle", "The Tragic Prince", "Tower of Mist", "Door of Holy Spirits", "Dance of Pales", "Abandoned Pit", "Heavenly Doorway", "Festival of Servants", "Wandering Ghosts", "The Door to the Abyss", "Dance of Gold", "Enchanted Banquet", "Death Ballad", "Final Toccata", "Nocturne"]);

        label1.Name = "label1";
        label1.Text = "Songs available during Randomization";
        label1.Width = 135;
        label1.Height = 34;
        label1.Foreground = Brushes.White;
        label1.TextAlignment = TextAlignment.Center;
        label1.VerticalContentAlignment = VerticalAlignment.Center;
        label1.TabIndex = 1;
        label1.Place(56, 16);

        lstSongsExcluded.Name = "lstSongsExcluded";
        lstSongsExcluded.Width = 171;
        lstSongsExcluded.Height = 139;
        lstSongsExcluded.FontFamily = Layout.Ui;
        lstSongsExcluded.FontSize = 12;
        lstSongsExcluded.FontWeight = FontWeight.Normal;
        lstSongsExcluded.TabIndex = 2;
        lstSongsExcluded.Place(276, 53);

        btnExclude.Name = "btnExclude";
        btnExclude.Text = "->";
        btnExclude.Width = 33;
        btnExclude.Height = 30;
        btnExclude.FontFamily = Layout.Ui;
        btnExclude.FontSize = 12;
        btnExclude.FontWeight = FontWeight.Black;
        btnExclude.TabIndex = 3;
        btnExclude.Place(227, 75);

        label2.Name = "label2";
        label2.Text = "Songs excluded from Randomization";
        label2.Width = 135;
        label2.Height = 34;
        label2.Foreground = Brushes.White;
        label2.TextAlignment = TextAlignment.Center;
        label2.VerticalContentAlignment = VerticalAlignment.Center;
        label2.TabIndex = 4;
        label2.Place(296, 16);

        label3.Name = "label3";
        label3.Text = "Your choices are saved between Randomizations!";
        label3.Padding = new Thickness(2, 0);
        label3.FontFamily = Layout.Ui;
        label3.FontSize = 11;
        label3.FontWeight = FontWeight.Normal;
        label3.Foreground = Brushes.White;
        label3.TabIndex = 5;
        label3.Place(124, 195);

        btnInclude.Name = "btnInclude";
        btnInclude.Text = "<-";
        btnInclude.Width = 33;
        btnInclude.Height = 30;
        btnInclude.FontFamily = Layout.Ui;
        btnInclude.FontSize = 12;
        btnInclude.FontWeight = FontWeight.Black;
        btnInclude.TabIndex = 6;
        btnInclude.Place(227, 130);

        btnConfirm.Name = "btnConfirm";
        btnConfirm.Text = "Confirm";
        btnConfirm.Width = 131;
        btnConfirm.Height = 30;
        btnConfirm.FontFamily = Layout.Ui;
        btnConfirm.FontSize = 12;
        btnConfirm.FontWeight = FontWeight.Normal;
        btnConfirm.TabIndex = 7;
        btnConfirm.Place(181, 213);


        Title = "Choose Songs to Exclude from Randomization";
        Width = 481;
        Height = 251;
        FontFamily = Layout.Ui;
        FontSize = 12;
        FontWeight = FontWeight.Bold;
        Background = Artwork.Gradient(true);

        Children.AddRange([lstSongsAvailable, label1, lstSongsExcluded, btnExclude, label2, label3, btnInclude, btnConfirm]);
        btnExclude.Click += btnExclude_Click;
        btnInclude.Click += btnInclude_Click;
        btnConfirm.Click += btnConfirm_Click;
        this.Activated += frmExcludeSongs_Activated;
    }
}
