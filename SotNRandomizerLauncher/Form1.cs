using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SotNRandomizerLauncher
{
    public partial class frmMain : Form
    {
        string ppfFile;
        string seedUrl;
        string launcherVersion = "v0.6.4";
        bool isOfflineMode = false;
        Process liveSplitProcess = null;
        List<string> replayFiles;
        bool isInitialized = false;
        public frmMain()
        {
            InitializeComponent();
            string lastSeed = LauncherClient.GetConfigValue("LastSeed");
            lblVersion.Text = launcherVersion;
            if (lastSeed != null)
            {
                lblPlayLastSeed.Text = $"Play Last Seed: \n{lastSeed}";
                btnPlay.Enabled = true;
            }
            else
            {
                lblPlayLastSeed.Hide();
                btnPlay.Enabled = false;
            }            
            bool importedUser = LauncherClient.GetConfigValue("ImportedUser") != null;
            if (importedUser)
            {
                ImportedVisuals();
            }
            else
            {
                NormalVisuals();                           
            }
            if (!LauncherClient.IsInitialSetup())
            {
                isOfflineMode = !LauncherClient.HasInternetConnection();
                if(isOfflineMode) lblOfflineMode.Show();
                try
                {
                    UpdateHandler.UpdateLauncher();
                    if (this.isOfflineMode) return;
                    if (!importedUser) CheckForUpdates();                               
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error reaching latest version: {ex.Message}. Check your internet connection.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }                
            }
            LoadSeasonalVisuals();
            LoadEvents();
            LoadDefaultVariables();
        }

        void LoadDefaultVariables()
        {
            string randoToolsEnabled = LauncherClient.GetConfigValue("OpenRandoToolsEnabled");
            if (randoToolsEnabled == null) LauncherClient.SetAppConfig("OpenRandoToolsEnabled", "Yes");
        }

        void LoadSeasonalVisuals()
        {
            if(DateTime.Now.Month == 6)
            {
                Random random = new Random();
                int prideImageNumber = random.Next(10) + 1;
                object resource = Properties.Resources.ResourceManager.GetObject($"pride-flag-{prideImageNumber.ToString()}");
                if(resource is Image image)
                {
                    btnPlay.BackgroundImage = image;
                    btnPlay.BackgroundImageLayout = ImageLayout.Stretch;
                }
            }
        }

        void CheckForLauncherUpdates()
        {
            VersionData versionData = LauncherClient.GetLatestVersion("LuciaRolon/SotNRandomizerLauncher", true);
            if (versionData.version == "") return;
            if (versionData.version != launcherVersion)
            {
                DialogResult result = MessageBox.Show("A new Launcher version is available for download. Want to download the latest update?", "Launcher Version Available", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    OpenAutoUpdater();
                }
            }
            else
            {
                toolTip.SetToolTip(lblVersion, versionData.changelog);
            }
        }

        public static void OpenAutoUpdater()
        {
            string currentAppDirectory = AppDomain.CurrentDomain.BaseDirectory;
            string launcherPath = Path.Combine(currentAppDirectory, "LauncherUpdater.exe");
            Process.Start(launcherPath);
            Application.Exit();
        }

        void LoadEvents()
        {
            try
            {
                Dictionary<string, string> eventDict = LauncherClient.LoadCurrentEvent();
                lblNextEvent.Text = $"Next Event: {eventDict["EventTitle"]}";
                lblEventSubtext.Text = eventDict["EventSubtitle"];

                Dictionary<string, string> seedDict = LauncherClient.LoadSeedOfTheWeek();
                lblWeekSeed.Text = seedDict["PresetName"];
                seedUrl = seedDict["SeedURL"];
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error obtaining current events: {ex.Message}. Check your internet connection.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        void CheckForUpdates()
        {            
            if (LauncherClient.GetLatestVersion("TASEmulators/BizHawk") != LauncherClient.GetConfigValue("BizHawkVersion"))
            {
                pbBizhawk.Image = Properties.Resources.x_update;
                btnUpdateBizhawk.Enabled = true;
                btnUpdateBizhawk.Text = "Update";                
            }
            if (LauncherClient.GetLatestVersion("LiveSplit/LiveSplit") != LauncherClient.GetConfigValue("LiveSplitVersion"))
            {
                pbLiveSplit.Image = Properties.Resources.x_update;
                btnUpdateLiveSplit.Enabled = true;
                btnUpdateLiveSplit.Text = "Update";
            }            
            if (LauncherClient.GetLatestVersion("crazy4blades/SotnRandoTools") != LauncherClient.GetConfigValue("RandoToolsVersion"))
            {
                pbRandoTools.Image = Properties.Resources.x_update;
                btnUpdateRandoTools.Enabled = true;
                btnUpdateRandoTools.Text = "Update";
            }                     
        }
        

        void NormalVisuals()
        {
            lblBizhawk.Text = $"BizHawk v{LauncherClient.GetConfigValue("BizHawkVersion")}";
            lblLivesplit.Text = $"LiveSplit v{LauncherClient.GetConfigValue("LiveSplitVersion")}";
            lblRandoTools.Text = $"SotN Rando Tools v{LauncherClient.GetConfigValue("RandoToolsVersion")}";
        }

        void ImportedVisuals()
        {
            pbRandoTools.Image = Properties.Resources.min_icon;
            pbBizhawk.Image = Properties.Resources.min_icon;
            pbLiveSplit.Image = Properties.Resources.min_icon;
            lblRandoTools.Text = "SotN Rando Tools";
            lblBizhawk.Text = "BizHawk";
            lblLivesplit.Text = "LiveSplit";
            btnUpdateBizhawk.Text = "Updates disabled.";
            btnUpdateLiveSplit.Text = "Updates disabled.";
            btnUpdateRandoTools.Text = "Updates disabled.";
        }

        public void UpdateRandomizeStatus(int progress, string status)
        {
            this.Invoke(new Action(() =>
            {
                pgbRandomizing.Value = progress;
                lblStatus.Text = status;
            }));            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            frmConfigure configForm = new frmConfigure();
            configForm.ShowDialog();
        }
    

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnPpfFile_Click(object sender, EventArgs e)
        {
            string ppfFileChosen = LauncherClient.RequestFile("Select your Randomizer Seed file (.ppf)", "ppf");            
            if(ppfFileChosen == "") return;
            LauncherClient.SetAppConfig("LastPPFFilePath", ppfFileChosen);
            SetPPF(ppfFileChosen);            
        }

        void SetPPF(string ppfFile)
        {
            _ = SetPPFAsync(ppfFile);
        }

        async Task SetPPFAsync(string ppfFile)
        {
            if (LauncherClient.GetConfigValue("AreaRandoEnabled") == "Yes")
            {
                DialogResult result = MessageBox.Show("The Area Randomizer is enabled. This will open the AR tool after patching the game. Proceed?", "Area Randomizer Enabled", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.No) return;
            }
            string ppfFileName = Path.GetFileName(ppfFile).Split('.')[0];
            this.ppfFile = ppfFile;
            lblSelectedSeed.Text = $"Seed Selected: {ppfFileName}";
            await RandomizeGame();            
        }

        async Task RandomizeGame(bool updateLastSeed = true)
        {
            try
            {
                btnPlay.Enabled = false;
                lblPlayLastSeed.Hide();
                lblStatus.Text = "Randomizing Game...";
                await LauncherClient.AsyncRandomizeGame(ppfFile, this);
                string ppfFileName = Path.GetFileName(ppfFile).Split('.')[0];
                if(updateLastSeed) LauncherClient.SetAppConfig("LastSeed", ppfFileName);
                btnPlay.Enabled = true;
                btnPlay.BackColor = Color.PaleGreen;
                if (LauncherClient.GetConfigValue("AreaRandoEnabled") == "Yes") {
                    OpenAreaRandoTool();
                    LauncherClient.SetAppConfig("LastAreaRandoSeed", ppfFileName);
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error randomizing: {ex.Message}", "Error during Randomization", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }

        void OpenAreaRandoTool()
        {
            string appPath = LauncherClient.GetConfigValue("AreaRandoPath");
            Process process = new Process();
            process.StartInfo.FileName = Path.Combine(appPath, "SOTN_AR.exe");
            process.StartInfo.CreateNoWindow = true;
            process.StartInfo.WorkingDirectory = appPath;
            process.Start(); // Start the Area Rando Tool process
        }

        void OpenMapTrackerTool()
        {
            string appPath = LauncherClient.GetConfigValue("MapTrackerPath");
            Process process = new Process();
            process.StartInfo.FileName = Path.Combine(appPath, "SOTN_AR_MAPPER.exe");
            process.StartInfo.CreateNoWindow = true;
            process.StartInfo.WorkingDirectory = appPath;
            process.Start(); // Start the Area Rando Map Tracker process
        }

        private void LaunchBizhawk()
        {            
            string appPath = LauncherClient.GetConfigValue("BizHawkPath");
            GetReplaysInBizhawk(true);  // This will store all the current replays in a list to later check if a new replay was found.
            Process process = new Process();
            process.StartInfo.FileName = Path.Combine(appPath, "EmuHawk.exe");
            process.StartInfo.CreateNoWindow = true;
            process.StartInfo.WorkingDirectory = appPath;   
            process.Exited += new EventHandler(BizHawk_Exited);
            process.EnableRaisingEvents = true;
            if (LauncherClient.GetConfigValue("OpenRandoToolsEnabled") == "Yes") process.StartInfo.Arguments = "--open-ext-tool-dll=SotnRandoTools";
            process.Start(); // Start the BizHawk process
        }

        private List<string> GetReplaysInBizhawk(bool setReplays)
        {
            string bizHawkPath = LauncherClient.GetConfigValue("BizHawkPath");
            string replaysFolder = Path.Combine(bizHawkPath, "ExternalTools", "SotnRandoTools", "Replays");
            string[] replays = Directory.GetFiles(replaysFolder);
            List<string> foundReplays = new List<string>();
            foreach(string file in replays)
            {
                foundReplays.Add(file);
            }
            if (setReplays) this.replayFiles = foundReplays;
            return foundReplays;
        }

        private void CheckForNewReplays()
        {
            List<string> replays = GetReplaysInBizhawk(false);
            foreach(string replay in replays)
            {
                if (!this.replayFiles.Contains(replay))
                {
                    DialogResult result = MessageBox.Show("We found a new replay after your run! Would you like to save it?", "New Replay Detected", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (result == DialogResult.Yes)
                    {
                        string seed = (ppfFile != null) ? Path.GetFileNameWithoutExtension(ppfFile) : LauncherClient.GetConfigValue("LastSeed");
                        int randomNumber = new Random().Next(0, 99);
                        string suggestedName = $"REPLAY-{seed}-{randomNumber}.sotnr";
                        string storePath = LauncherClient.InitiateStoreFile("Indicate where we'll store your replay file.", suggestedName, "sotnr");
                        File.Copy(replay, storePath);
                    }
                }
            }
        }

        private void BizHawk_Exited(object sender, EventArgs e)
        {
            if (InvokeRequired)
            {
                Invoke((Action)(() =>
                {
                    CheckForNewReplays();
                }));
            }
            else
            {
                CheckForNewReplays();
            }                      
        }

        private async Task LaunchLiveSplitWithWait()
        {
            // Wait before running LiveSplit to prevent overlapping issues with BizHawk
            await Task.Delay(10000);
            if (LauncherClient.GetConfigValue("OpenLiveSplit") != "No") LaunchLiveSplit();
            btnPlay.Enabled = true;
        }

        private void LaunchLiveSplit()
        {
            if (liveSplitProcess != null && !liveSplitProcess.HasExited) return;  // This will prevent multiple LiveSplits from running.
            string liveSplitPath = Path.Combine(LauncherClient.GetConfigValue("LiveSplitPath"), "LiveSplit.exe");
            liveSplitProcess = Process.Start(liveSplitPath); // Start the LiveSplit process
        }

        private void PlayRandomizer()
        {
            if (ppfFile != null && Path.GetFileNameWithoutExtension(ppfFile).Length > 3 && LauncherClient.GetConfigValue("MapTrackerEnabled") != "Yes")
            {
                string ppfFileName = Path.GetFileNameWithoutExtension(ppfFile);
                if (ppfFileName.Substring(ppfFileName.Length - 3) == "-AR")
                {
                    DialogResult result = MessageBox.Show("This seems to be an Area Randomizer seed. Would you like to open the Map Tracker?", "Area Randomizer Detected", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (result == DialogResult.Yes) OpenMapTrackerTool();
                }
            }
            bool importedUser = LauncherClient.GetConfigValue("ImportedUser") != null;
            if (!importedUser)
            {
                LauncherClient.SetBizHawkLastRom(true);
            }
        }

        private void PlayVanilla()
        {            
            bool importedUser = LauncherClient.GetConfigValue("ImportedUser") != null;
            if (!importedUser)
            {
                LauncherClient.SetBizHawkLastRom(false);
            }
        }

        private async Task PlayMaria()
        {
            string currentAppDirectory = AppDomain.CurrentDomain.BaseDirectory;
            string mariaPpfPath = Path.Combine(currentAppDirectory, "baseFiles", "saturn-maria.ppf");
            await SetPPFAsync(mariaPpfPath);
            LauncherClient.SetBizHawkLastRom(true);
        }

        private async void btnPlay_Click(object sender, EventArgs e)
        {
            if (rbRandomizerMode.Checked) PlayRandomizer();
            if (rbVanillaMode.Checked) PlayVanilla();
            if (rbMariaMode.Checked) await PlayMaria();

            btnPlay.Enabled = false;
            LaunchBizhawk();         
            await LaunchLiveSplitWithWait();
            if (LauncherClient.GetConfigValue("MapTrackerEnabled") == "Yes") OpenMapTrackerTool();

        }

        private void btnLaunchLiveSplit_Click(object sender, EventArgs e)
        {
            LaunchLiveSplit();
        }

        private async void btnUpdateLiveSplit_Click(object sender, EventArgs e)
        {
            try
            {
                await LauncherClient.UpdateLiveSplit();
                pbLiveSplit.Image = Properties.Resources.v_update;
                btnUpdateLiveSplit.Enabled = false;
                btnUpdateLiveSplit.Text = "Up to Date";
                lblLivesplit.Text = $"LiveSplit v{LauncherClient.GetConfigValue("LiveSplitVersion")}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error reaching updating LiveSplit: {ex.Message}. Check your internet connection.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }            
        }

        private void btnLaunchBizhawk_Click(object sender, EventArgs e)
        {
            LaunchBizhawk();
        }

        private async void btnUpdateRandoTools_Click(object sender, EventArgs e)
        {
            try
            {
                await LauncherClient.UpdateRandoTools();
                LauncherClient.RunPresetUpdates();
                pbRandoTools.Image = Properties.Resources.v_update;
                btnUpdateRandoTools.Enabled = false;
                btnUpdateRandoTools.Text = "Up to Date";
                lblRandoTools.Text = $"SotN Rando Tools v{LauncherClient.GetConfigValue("RandoToolsVersion")}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error reaching updating RandoTools: {ex.Message}. Check your internet connection.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }            
        }

        private void frmMain_Activated(object sender, EventArgs e)
        {
            bool initialSetup = LauncherClient.IsInitialSetup();
            if (initialSetup)
            {
                frmConfigure configForm = new frmConfigure();
                configForm.ShowDialog();
                ActivateAfterDelay(500);
            }
            if (!this.isOfflineMode && !this.isInitialized)
            {
                LauncherClient.CheckForPresetUpdates();
            }

            string core = LauncherClient.GetConfigValue("CoreInstalled");
            core = core != null ? core : "FastCore";
            lblCore.ForeColor = core == "FastCore" ? Color.White : Color.IndianRed;
            lblCore.Text = $"Core: {core}";

            if (LauncherClient.GetConfigValue("ImportedUser") != null)
            {
                ImportedVisuals();                
            }
            else
            {
                NormalVisuals();
            }
            isInitialized = true;
        }

        void ShowSurvey()
        {
            if(LauncherClient.GetConfigValue("SurveySeen") == null)
            {
                DialogResult result = MessageBox.Show("We're looking for your opinion on SotN Randomizer! It would help the community a lot if you take 5 minutes to complete a quick survey. Would you like to open it? It will open in your browser.", "Feedback Survey", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                if(result == DialogResult.Yes)
                {
                    Process.Start("https://forms.gle/cNHSaUwwtQEEjLDWA");
                }
                LauncherClient.SetAppConfig("SurveySeen", "Yes");
            }            
        }

        void ActivateAfterDelay(int miliseconds)
        {
            // Use a timer to ensure the focus operation happens after the dialog closes completely
            System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();
            timer.Interval = miliseconds; // 100 milliseconds delay
            timer.Tick += (s, args) =>
            {
                timer.Stop();
                this.Activate();
            };
            timer.Start();
        }

        private void btnTutorials_Click(object sender, EventArgs e)
        {
            frmTutorials frmTutorials = new frmTutorials();
            frmTutorials.ShowDialog();
        }

        private void lblSelectedSeed_Click(object sender, EventArgs e)
        {

        }

        private async void btnUpdateBizhawk_Click(object sender, EventArgs e)
        {
            try
            {
                bool major210Update = !LauncherClient.GetConfigValue("BizHawkVersion").Contains("2.10");
                if (major210Update)
                {
                    DialogResult result = MessageBox.Show("Updating from 2.9 to a newer version will update your configuration file for the emulator. This might cause some unexpected behavior, such as missing configs or the game not running. If you have any issues, we recommend reinstalling the Launcher or changing the configuration manually. If you had any valuable configuration set up, the old config file will be stored inside the Launcher's folder. A Rando Tools update will also be forced. Proceed?", "Major BizHawk Update Warning", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                    if (result == DialogResult.Cancel) return;
                }
                await LauncherClient.UpdateBizHawk();
                pbBizhawk.Image = Properties.Resources.v_update;
                btnUpdateBizhawk.Enabled = false;
                btnUpdateBizhawk.Text = "Up to Date";
                lblBizhawk.Text = $"Bizhawk v{LauncherClient.GetConfigValue("BizHawkVersion")}";
                if (major210Update) btnUpdateRandoTools.PerformClick();
            }
            catch(Exception ex)
            {
                MessageBox.Show($"Error reaching updating BizHawk: {ex.Message}. Check your internet connection.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if(seedUrl != "" && seedUrl != null) Process.Start(seedUrl);
        }

        private void frmMain_DragEnter(object sender, DragEventArgs e)
        {
            btnPpfFile.Text = "Drop your PPF file here!";
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                // Allow copying of the data
                e.Effect = DragDropEffects.Copy;
            }
        }

        private void frmMain_DragDrop(object sender, DragEventArgs e)
        {
            // Get the array of file paths from the dropped data
            string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
            // Check if any files were dropped
            if (files != null && files.Length > 0)
            {
                // Get the first file path (assuming only one file is dropped)
                if (Path.GetExtension(files[0]) != ".ppf")
                {
                    MessageBox.Show("The selected file is not a Randomizer Seed File (.ppf). Please, choose the correct file.", "Wrong File", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                string filePath = files[0];
                SetPPF(filePath);
            }
            btnPpfFile.Text = "Select your Randomizer\r\nPreset file (.ppf)";
        }

        private void frmMain_DragLeave(object sender, EventArgs e)
        {
            btnPpfFile.Text = "Select your Randomizer\r\nPreset file (.ppf)";
        }

        private void btnPpfFile_DragDrop(object sender, DragEventArgs e)
        {
            
        }

        private void btnShow_MouseHover(object sender, EventArgs e)
        {
            
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            
        }

        private async void btnRandomizer_Click(object sender, EventArgs e)
        {            
            bool randomizerInstalled = await CheckForRandomizerUpdates();
            if (!randomizerInstalled)
            {
                if (this.isOfflineMode)
                {
                    MessageBox.Show("The Randomizer is not installed and you're in Offline Mode. Please, restart the Launcher and download the Randomizer when you have connection and try again.", "Randomizer not Installed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                return;
            }
            frmRandomizer randoForm = new frmRandomizer(isOfflineMode);
            randoForm.ShowDialog();
        }

        async Task<bool> CheckForRandomizerUpdates()
        {
            bool randomizerInstalled = LauncherClient.GetConfigValue("RandomizerVersion") != null;
            if (this.isOfflineMode) return randomizerInstalled;
            try
            {                
                bool updateRequired = false;
                if (!randomizerInstalled)
                {
                    DialogResult result = MessageBox.Show("Before we need to install the Randomizer. Do you wish to download it?", "Download Randomizer", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (result == DialogResult.No) return false;
                    updateRequired = true;
                }else if(LauncherClient.GetLatestVersion("LuciaRolon/CompiledRandomizer") != LauncherClient.GetConfigValue("RandomizerVersion"))
                {
                    DialogResult result = MessageBox.Show("There is an update available for the Randomizer. Download it?", "Update Randomizer", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (result == DialogResult.No) return true;
                    updateRequired = true;
                }
                if(updateRequired) await LauncherClient.DownloadRandomizer();
                return true;
            }
            catch (Exception ex)
            {
                string error = (randomizerInstalled) ? "updating" : "installing";
                MessageBox.Show($"Error {error} the Randomizer: {ex.Message}. Check your internet connection.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return randomizerInstalled;
        }

        async Task<bool> CheckForPresetGeneratorUpdates()
        {
            bool presetGeneratorInstalled = LauncherClient.GetConfigValue("PresetGeneratorVersion") != null;
            if (this.isOfflineMode) return presetGeneratorInstalled;
            try
            {
                bool updateRequired = false;
                if (!presetGeneratorInstalled)
                {
                    DialogResult result = MessageBox.Show("Before we need to install the Preset Generator. Do you wish to download it?", "Download Preset Generator", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (result == DialogResult.No) return false;
                    updateRequired = true;
                }
                else if (LauncherClient.GetLatestVersion("ndsmith201/SOTNPresetGenerator") != LauncherClient.GetConfigValue("PresetGeneratorVersion"))
                {
                    DialogResult result = MessageBox.Show("There is an update available for the Randomizer. Download it?", "Update Randomizer", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (result == DialogResult.No) return true;
                    updateRequired = true;
                }
                if (updateRequired) await LauncherClient.DownloadPresetGenerator();
                return true;
            }
            catch (Exception ex)
            {
                string error = (presetGeneratorInstalled) ? "updating" : "installing";
                MessageBox.Show($"Error {error} the Preset Generator: {ex.Message}. Check your internet connection.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return presetGeneratorInstalled;
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            if (this.isOfflineMode) return;
            CheckForLauncherUpdates();
        }

        private void lblVersion_Click(object sender, EventArgs e)
        {

        }

        private void lblSurvey_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Process.Start("https://forms.gle/cNHSaUwwtQEEjLDWA");
            MessageBox.Show("Survey opened in your browser. Thank you for taking the time!", "Survey Opened", MessageBoxButtons.OK, MessageBoxIcon.Information);            
        }

        private void btnReplays_Click(object sender, EventArgs e)
        {
            
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            
        }

        private void btnPlaceholder_Click(object sender, EventArgs e)
        {
            Process.Start("https://taliczealot.github.io/#/apps/replays");
        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void button1_Click_2(object sender, EventArgs e)
        {
            if (!this.isOfflineMode)
            {
                frmProfile frmProfile = new frmProfile();
                frmProfile.Show();
            }
        }

        private async void pbRandoTools_DoubleClick(object sender, EventArgs e)
        {
            await LauncherClient.UpdateRandoTools();
            LauncherClient.RunPresetUpdates();
        }

        private async void pbLiveSplit_DoubleClick(object sender, EventArgs e)
        {
            await LauncherClient.UpdateLiveSplit();
        }

        private async void pbBizhawk_Click(object sender, EventArgs e)
        {
            await LauncherClient.UpdateBizHawk();
        }

        private void label1_Click_2(object sender, EventArgs e)
        {
            if (!this.isOfflineMode) Process.Start("https://i.imgur.com/OcwegLW.png");
        }

        private void btnReloadSkin_Click(object sender, EventArgs e)
        {
            string ppfFileChosen = LauncherClient.GetConfigValue("LastPPFFilePath");
            if (ppfFileChosen == null) return;
            SetPPF(ppfFileChosen);
        }

        private void button2_Click(object sender, EventArgs e)
        {            
            frmSkinSelection frmSkinSelection = new frmSkinSelection();
            frmSkinSelection.Show();
        }

        private void button1_Click_3(object sender, EventArgs e)
        {
            Process.Start("https://github.com/MottZilla/SotN_Integrated_Rando");
        }

        private async void btnPresetGenerator_Click(object sender, EventArgs e)
        {
            bool presetGeneratorInstalled = await CheckForPresetGeneratorUpdates();
            if (!presetGeneratorInstalled)
            {
                if (this.isOfflineMode)
                {
                    MessageBox.Show("The Preset Generator is not installed and you're in Offline Mode. Please, restart the Launcher and download the Preset Generator when you have connection and try again.", "Preset Generator not Installed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                return;
            }
            string presetGeneratorPath = Path.Combine(LauncherClient.GetConfigValue("PresetGeneratorPath"), "SOTNPresetGenerator.exe");
            if (File.Exists(presetGeneratorPath))
            {
                Process.Start(presetGeneratorPath);
            }
            else
            {
                MessageBox.Show("The Preset Generator executable was not found. Please, check your installation.", "Preset Generator Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void rbVanillaMode_CheckedChanged(object sender, EventArgs e)
        {
            btnPlay.Enabled = true;
            lblPlayLastSeed.Visible = false;
            grpSeed.Enabled = false;
        }

        private void rbRandomizerMode_CheckedChanged(object sender, EventArgs e)
        {            
            grpSeed.Enabled = true;
            string lastSeed = LauncherClient.GetConfigValue("LastSeed");
            if(lastSeed != null)
            {
                lblPlayLastSeed.Visible = true;
                btnPlay.Enabled = true;
            }
            else
            {
                btnPlay.Enabled = false;
            }
        }

        private void rbMariaMode_CheckedChanged(object sender, EventArgs e)
        {
            btnPlay.Enabled = true;
            lblPlayLastSeed.Visible = false;
            grpSeed.Enabled = false;
        }
    }
}
