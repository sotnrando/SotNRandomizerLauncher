namespace SotNRandomizerLauncher;

partial class frmDownload
{
    private readonly ProgressBar pgbDownloadProgress = new();
    private readonly Label lblStatus = new();
    private readonly Label lblPercent = new();

    private void InitializeComponent()
    {
        pgbDownloadProgress.Name = "pgbDownloadProgress";
        pgbDownloadProgress.Background = Brushes.Gainsboro;
        pgbDownloadProgress.Foreground = Brushes.LimeGreen;
        pgbDownloadProgress.Width = 407;
        pgbDownloadProgress.Height = 38;
        pgbDownloadProgress.TabIndex = 0;
        pgbDownloadProgress.Place(44, 54);

        lblStatus.Name = "lblStatus";
        lblStatus.Text = "Starting Download...";
        lblStatus.Padding = new Thickness(2, 0);
        lblStatus.FontFamily = Layout.Ui;
        lblStatus.FontSize = 13.3333;
        lblStatus.FontWeight = FontWeight.SemiBold;
        lblStatus.Foreground = Brushes.White;
        lblStatus.TabIndex = 1;
        lblStatus.Place(40, 32);

        lblPercent.Name = "lblPercent";
        lblPercent.Text = "0%";
        lblPercent.Padding = new Thickness(2, 0);
        lblPercent.FontFamily = Layout.Ui;
        lblPercent.FontSize = 11;
        lblPercent.FontWeight = FontWeight.Normal;
        lblPercent.Foreground = Brushes.White;
        lblPercent.TabIndex = 4;
        lblPercent.Place(421, 95);

        Title = "Downloading App";
        Width = 497;
        Height = 142;
        Background = Artwork.Gradient(true);

        Children.AddRange([pgbDownloadProgress, lblStatus, lblPercent]);
    }
}
