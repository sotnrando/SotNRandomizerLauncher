using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SotNRandomizerLauncher
{
    public partial class frmImport : LauncherWindow
    {
        frmConfigure frmConfigure;
        public frmImport(frmConfigure configure)
        {
            InitializeComponent();
            this.frmConfigure = configure;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            LauncherClient.SetAppConfig("BizHawkPath", txtBizHawkPath.Text);
            LauncherClient.SetAppConfig("LiveSplitPath", txtLiveSplitPath.Text);
            LauncherClient.SetAppConfig("ImportedUser", "true");
            frmConfigure.importConfirmed = true;
            this.Close();
        }

        string GetAppFolder(string appName)
        {
            string selectedFolderPath = Dialogs.Folder($"Select your {appName} root folder.");
            if (!string.IsNullOrEmpty(selectedFolderPath))
            {
                // Check if a specific file exists within the selected folder
                string expectedExe = (appName == "BizHawk") ? Platform.EmulatorName : "LiveSplit.exe";
                string filePathToCheck = Path.Combine(selectedFolderPath, expectedExe);

                if (!File.Exists(filePathToCheck))
                {
                    MessageBox.Show($"{expectedExe} not found within the given folder. Please, select the root folder for {appName}.", "Wrong Folder", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return null;
                }
                return selectedFolderPath;
            }
            return null;
        }

        private void btnUploadBios_Click(object sender, EventArgs e)
        {
            txtLiveSplitPath.Text = GetAppFolder("LiveSplit");
            CheckFields();
        }

        private void btnUploadBizHawk_Click(object sender, EventArgs e)
        {
            txtBizHawkPath.Text = GetAppFolder("BizHawk");
            CheckFields();
        }

        private void btnCancelImport_Click(object sender, EventArgs e)
        {
            frmConfigure.importConfirmed = false;
            this.Close();
        }

        void CheckFields()
        {
            if (!string.IsNullOrEmpty(txtBizHawkPath.Text) && !string.IsNullOrEmpty(txtLiveSplitPath.Text))
            {
                btnContinue.IsEnabled = true;
            }
            else btnContinue.IsEnabled = false;
        }
    }
}
