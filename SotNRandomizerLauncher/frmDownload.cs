using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SotNRandomizerLauncher
{
    public partial class frmDownload : LauncherWindow
    {
        public frmDownload()
        {
            InitializeComponent();
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        public void UpdateDownload(int percent, string status)
        {
            Dispatcher.UIThread.Invoke(() =>
            {
                if (IsDisposed) return;
                pgbDownloadProgress.Value = percent;
                lblPercent.Text = $"{percent}%";
                lblStatus.Text = status;
                if(percent == 100)
                {
                    this.Close();
                }
            });
        }
    }
}
