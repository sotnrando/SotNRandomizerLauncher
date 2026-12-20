namespace SotNRandomizerLauncher;

partial class frmUploadPlayerId
{
    private readonly Label label1 = new();
    private readonly Label label2 = new();
    private readonly TextBox txtDiscordUsername = new();
    private readonly Button btnSave = new();
    private readonly Button btnClose = new();

    private void InitializeComponent()
    {
        label1.Name = "label1";
        label1.Text = "Input your Discord Username:";
        label1.Padding = new Thickness(2, 0);
        label1.TabIndex = 0;
        label1.Place(77, 108);

        label2.Name = "label2";
        label2.Text = "If you're a racer in the Long Library Discord,\nand have at least 1 race played, you can add\nyour Racer Profile to the Launcher by connecting\nit with your Discord User ID. This data will be stored\nlocally and be used to get your data from the Race API\n\n";
        label2.Padding = new Thickness(2, 0);
        label2.TextAlignment = TextAlignment.Center;
        label2.TabIndex = 1;
        label2.Place(12, 9);

        txtDiscordUsername.Name = "txtDiscordUsername";
        txtDiscordUsername.Width = 170;
        txtDiscordUsername.Height = 23;
        txtDiscordUsername.TabIndex = 2;
        txtDiscordUsername.Place(80, 126);

        btnSave.Name = "btnSave";
        btnSave.Text = "Save";
        btnSave.Width = 88;
        btnSave.Height = 30;
        btnSave.TabIndex = 3;
        btnSave.Place(238, 221);

        btnClose.Name = "btnClose";
        btnClose.Text = "Close";
        btnClose.Width = 88;
        btnClose.Height = 30;
        btnClose.TabIndex = 4;
        btnClose.Place(12, 221);


        Title = "frmUploadPlayerId";
        Width = 338;
        Height = 263;
        WindowDecorations = WindowDecorations.None;

        FontFamily = Layout.Ui;
        FontSize = 12;
        FontWeight = FontWeight.Bold;

        Children.AddRange([label1, label2, txtDiscordUsername, btnSave, btnClose]);
        btnSave.Click += btnSave_Click;
        btnClose.Click += btnClose_Click;
    }
}
