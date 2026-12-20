using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace SotNRandomizerLauncher
{
    public partial class frmMain : LauncherWindow
    {
        string ppfFile;
        string seedUrl;
        string launcherVersion = "v0.6.2";
        bool isOfflineMode = false;
        Process liveSplitProcess = null;
        List<string> replayFiles;
        bool isInitialized = false;
        private readonly OnlineRaces matchmaking;
        private bool homeInitialized;
        private bool showingRaces;

        public frmMain() : this(false, false) { }

        public frmMain(bool online, bool demo)
        {
            InitializeComponent();
            var matchButton = new Button
            {
                Text = "Matchmaking", Width = button1.Width, Height = button1.Height,
                Foreground = button1.Foreground, FontSize = button1.FontSize, FontWeight = button1.FontWeight
            };
            matchButton.Place(14, 109);
            matchButton.Click += (s, e) => ShowMatchmaking();
            grpOptions.Children.Add(matchButton);
            var alerts = new RaceAlerts(this);
            matchmaking = new OnlineRaces(demo, alerts) { IsVisible = false };
            matchmaking.HomeRequested += (s, e) => ShowHome();
            Children.Add(matchmaking);
            var pageHeight = Height;
            var positions = Children.ToDictionary(c => c, c => double.IsNaN(Canvas.GetTop(c)) ? 0 : Canvas.GetTop(c));
            Children.Add(alerts);
            alerts.OnChange(IsVisibleProperty, (_, _) =>
            {
                double offset = alerts.IsVisible ? alerts.Height : 0;
                foreach (var pair in positions) Canvas.SetTop(pair.Key, pair.Value + offset);
                Height = pageHeight + offset;
            });
            DragDrop.SetAllowDrop(this, true);
            AddHandler(DragDrop.DragOverEvent, frmMain_DragEnter);
            AddHandler(DragDrop.DropEvent, frmMain_DragDrop);
            AddHandler(DragDrop.DragLeaveEvent, frmMain_DragLeave);
            alerts.JoinRequested += async search =>
            {
                ShowMatchmaking();
                await matchmaking.Join(search);
            };
            Opened += async (s, e) => await matchmaking.Start();
            Closing += (s, e) =>
            {
                if (showingRaces && !matchmaking.CanLeave()) e.Cancel = true;
            };
            if (online || (LauncherClient.IsInitialSetup() && LauncherClient.GetConfigValue("BizHawkPath") != null
                && LauncherClient.GetConfigValue("CuePath") != null))
                ShowMatchmaking();
            else Opened += (_, _) => Dispatcher.UIThread.Post(ShowHome);
        }

        private void ShowHome()
        {
            if (showingRaces && !matchmaking.CanLeave()) return;
            showingRaces = false;
            matchmaking.Hide();
            DragDrop.SetAllowDrop(this, true);
            btnConfigure.Focus();
            if (!homeInitialized)
            {
                InitializeHome();
                frmMain_Activated(this, EventArgs.Empty);
            }
        }

        private void ShowMatchmaking()
        {
            showingRaces = true;
            DragDrop.SetAllowDrop(this, false);
            matchmaking.Show();
            matchmaking.ZIndex = 1;
            matchmaking.Focus();
        }

        private void InitializeHome()
        {
            homeInitialized = true;
            string lastSeed = LauncherClient.GetConfigValue("LastSeed");
            lblVersion.Text = launcherVersion;
            if (lastSeed != null)
            {
                lblPlayLastSeed.Text = $"Play Last Seed: \n{lastSeed}";
                btnPlay.IsEnabled = true;
            }
            else
            {
                lblPlayLastSeed.Hide();
                btnPlay.IsEnabled = false;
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
            LoadSeasonalVisuals();
            LoadDefaultVariables();
            if (!LauncherClient.IsInitialSetup()) UpdateHandler.UpdateLauncher();
        }

        private async Task CheckServices()
        {
            isOfflineMode = !await Task.Run(LauncherClient.HasInternetConnection);
            if (IsDisposed) return;
            lblOfflineMode.IsVisible = isOfflineMode;
            if (isOfflineMode) return;
            _ = LoadEvents();
            try
            {
                var latest = await Task.Run(LauncherClient.GetLauncherVersion);
                if (IsDisposed) return;
                if (!showingRaces) CheckForLauncherUpdates(latest);
                if (LauncherClient.GetConfigValue("ImportedUser") == null)
                {
                    await Task.WhenAll(new[] { Releases.Emulator, Releases.Timer, Releases.Tools }
                        .Select(project => Task.Run(() => Releases.Get(project))));
                    if (!IsDisposed) CheckForUpdates();
                }
                if (!IsDisposed) LauncherClient.CheckForPresetUpdates();
            }
            catch (Exception ex) { if (!IsDisposed) ToolTip.SetTip(lblVersion, ex.Message); }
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
                var ext = prideImageNumber < 9 ? "jpg" : "png";
                btnPlay.Background = new ImageBrush(Artwork.Get($"pride-flag-{prideImageNumber}.{ext}")) { Stretch = Stretch.Fill };
            }
        }

        void CheckForLauncherUpdates(VersionData versionData)
        {
            if (versionData.version == "") return;
            if (Version.TryParse(versionData.version.TrimStart('v'), out var next) && next > Version.Parse(launcherVersion.TrimStart('v')))
            {
                DialogResult result = MessageBox.Show("A new Launcher version is available for download. Want to download the latest update?", "Launcher Version Available", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    OpenAutoUpdater();
                }
            }
            else
            {
                ToolTip.SetTip(lblVersion, versionData.changelog);
            }
        }

        private async void OpenAutoUpdater()
        {
            try { await SelfUpdate.Start(); }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Launcher update failed"); }
        }

        async Task LoadEvents()
        {
            try
            {
                var current = await Task.Run(LauncherClient.LoadCurrentEvent);
                if (current != null)
                {
                    lblNextEvent.Text = $"Next Event: {current["EventTitle"]}";
                    lblEventSubtext.Text = current["EventSubtitle"];
                }
                var weekly = await Task.Run(LauncherClient.LoadSeedOfTheWeek);
                if (weekly != null)
                {
                    lblWeekSeed.Text = weekly["PresetName"];
                    seedUrl = weekly["SeedURL"];
                }
            }
            catch (Exception ex) { ToolTip.SetTip(grpNews, ex.Message); }
        }

        void CheckForUpdates()
        {
            if (Version.TryParse(LauncherClient.GetConfigValue("BizHawkVersion")?.TrimStart('v'), out var installed)
                && installed < Version.Parse(LauncherClient.GetLatestVersion(Releases.Emulator)))
            {
                pbBizhawk.Image = Artwork.Get("x_update.png");
                btnUpdateBizhawk.IsEnabled = true;
                btnUpdateBizhawk.Text = "Update";
            }
            if (LauncherClient.GetLatestVersion(Releases.Timer) != LauncherClient.GetConfigValue("LiveSplitVersion"))
            {
                pbLiveSplit.Image = Artwork.Get("x_update.png");
                btnUpdateLiveSplit.IsEnabled = true;
                btnUpdateLiveSplit.Text = "Update";
            }
            if (LauncherClient.GetLatestVersion(Releases.Tools) != LauncherClient.GetConfigValue("RandoToolsVersion"))
            {
                pbRandoTools.Image = Artwork.Get("x_update.png");
                btnUpdateRandoTools.IsEnabled = true;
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
            pbRandoTools.Image = Artwork.Get("min_icon.png");
            pbBizhawk.Image = Artwork.Get("min_icon.png");
            pbLiveSplit.Image = Artwork.Get("min_icon.png");
            lblRandoTools.Text = "SotN Rando Tools";
            lblBizhawk.Text = "BizHawk";
            lblLivesplit.Text = "LiveSplit";
            btnUpdateBizhawk.Text = "Updates disabled.";
            btnUpdateLiveSplit.Text = "Updates disabled.";
            btnUpdateRandoTools.Text = "Updates disabled.";
        }

        public void UpdateRandomizeStatus(int progress, string status)
        {
            Dispatcher.UIThread.Invoke(new Action(() =>
            {
                pgbRandomizing.Value = progress;
                lblStatus.Text = status;
            }));
        }

        private void button1_Click(object sender, EventArgs e)
        {
            frmConfigure configForm = new frmConfigure();
            configForm.ShowModal();
            frmMain_Activated(this, EventArgs.Empty);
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
            if (LauncherClient.GetConfigValue("AreaRandoEnabled") == "Yes")
            {
                DialogResult result = MessageBox.Show("The Area Randomizer is enabled. This will open the AR tool after patching the game. Proceed?", "Area Randomizer Enabled", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.No) return;
            }
            string ppfFileName = Path.GetFileName(ppfFile).Split('.')[0];
            this.ppfFile = ppfFile;
            lblSelectedSeed.Text = $"Seed Selected: {ppfFileName}";
            RandomizeGame();
        }

        private void btnRandomize_Click(object sender, EventArgs e)
        {
            RandomizeGame();
        }

        async void RandomizeGame()
        {
            try
            {
                btnPlay.IsEnabled = false;
                lblPlayLastSeed.Hide();
                lblStatus.Text = "Randomizing Game...";
                await LauncherClient.AsyncRandomizeGame(ppfFile, this);
                string ppfFileName = Path.GetFileName(ppfFile).Split('.')[0];
                LauncherClient.SetAppConfig("LastSeed", ppfFileName);
                btnPlay.IsEnabled = true;
                btnPlay.Background = Brushes.PaleGreen;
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

        void OpenAreaRandoTool() => Process.Start(Platform.WindowsTool(LauncherClient.GetConfigValue("AreaRandoPath"), "SOTN_AR.exe"))?.Dispose();
        void OpenMapTrackerTool() => Process.Start(Platform.WindowsTool(LauncherClient.GetConfigValue("MapTrackerPath"), "SOTN_AR_MAPPER.exe"))?.Dispose();

        private async Task LaunchBizhawk(bool imported)
        {
            string directory = LauncherClient.GetConfigValue("BizHawkPath");
            var args = new List<string>();
            if (LauncherClient.GetConfigValue("OpenRandoToolsEnabled") == "Yes")
                args.Add("--open-ext-tool-dll=SotnRandoTools");
            bool split = LauncherClient.GetConfigValue("OpenLiveSplit") != "No";
            if (!imported)
            {
                // Explicit absolute paths also work after EmuHawkMono.sh changes directory.
                if (split)
                    args.Add("--lua=" + Path.Combine(directory, "PSX-Autosplitter.lua"));
                args.Add(Path.Combine(AppContext.BaseDirectory, "files", "randomized", Path.GetFileName(LauncherClient.GetConfigValue("CuePath"))));
            }
            var info = Platform.Emulator(directory, args.ToArray());
            AutoSplitter relay = null;
            if (OperatingSystem.IsLinux() && split && !imported)
            {
                try
                {
                    LaunchLiveSplit();
                    relay = new AutoSplitter(info);
                }
                catch (Exception error)
                {
                    info.ArgumentList.Remove("--lua=" + Path.Combine(directory, "PSX-Autosplitter.lua"));
                    MessageBox.Show(error.Message, "LiveSplit unavailable");
                }
            }
            GetReplaysInBizhawk(true);
            Process emulator;
            try { emulator = Process.Start(info); }
            catch { relay?.Dispose(); throw; }
            _ = MonitorEmulator(emulator, relay);
            if (split && (OperatingSystem.IsWindows() || imported))
            {
                await Task.Delay(10000);
                if (!IsDisposed) LaunchLiveSplit();
            }
        }

        private async Task MonitorEmulator(Process emulator, AutoSplitter relay)
        {
            using (emulator)
            {
                if (relay != null)
                {
                    try { await relay.Forward(emulator); }
                    catch (Exception error) { if (!IsDisposed) MessageBox.Show(error.Message, "Autosplitter"); }
                    finally { relay.Dispose(); }
                }
                await emulator.WaitForExitAsync();
                if (IsDisposed) return;
                if (emulator.ExitCode != 0)
                    MessageBox.Show($"BizHawk exited with code {emulator.ExitCode}. Check the installed dependencies and emulator log.", "BizHawk");
                try { CheckForNewReplays(); }
                catch (IOException error) { MessageBox.Show(error.Message, "Save replay"); }
            }
        }

        private List<string> GetReplaysInBizhawk(bool setReplays)
        {
            string bizHawkPath = LauncherClient.GetConfigValue("BizHawkPath");
            string replaysFolder = Path.Combine(bizHawkPath, "ExternalTools", "SotnRandoTools", "Replays");
            string[] replays = Directory.Exists(replaysFolder) ? Directory.GetFiles(replaysFolder) : [];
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
                        if (!string.IsNullOrEmpty(storePath)) File.Copy(replay, storePath, true);
                    }
                }
            }
        }

        private void LaunchLiveSplit()
        {
            if (liveSplitProcess != null && !liveSplitProcess.HasExited) return;  // This will prevent multiple LiveSplits from running.
            liveSplitProcess?.Dispose();
            liveSplitProcess = Process.Start(Platform.WindowsTool(LauncherClient.GetConfigValue("LiveSplitPath"), "LiveSplit.exe"));
        }

        private async void btnPlay_Click(object sender, EventArgs e)
        {
            btnPlay.IsEnabled = false;
            try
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
                if (!importedUser) LauncherClient.SetBizHawkLastRom();
                await LaunchBizhawk(importedUser);
                if (LauncherClient.GetConfigValue("MapTrackerEnabled") == "Yes") OpenMapTrackerTool();
            }
            catch (Exception error) { MessageBox.Show(error.Message, "Launch failed"); }
            finally { btnPlay.IsEnabled = true; }
        }

        private async void btnUpdateLiveSplit_Click(object sender, EventArgs e)
        {
            try
            {
                await LauncherClient.UpdateLiveSplit();
                pbLiveSplit.Image = Artwork.Get("v_update.png");
                btnUpdateLiveSplit.IsEnabled = false;
                btnUpdateLiveSplit.Text = "Up to Date";
                lblLivesplit.Text = $"LiveSplit v{LauncherClient.GetConfigValue("LiveSplitVersion")}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error reaching updating LiveSplit: {ex.Message}. Check your internet connection.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnUpdateRandoTools_Click(object sender, EventArgs e)
        {
            try
            {
                await LauncherClient.UpdateRandoTools();
                LauncherClient.RunPresetUpdates();
                pbRandoTools.Image = Artwork.Get("v_update.png");
                btnUpdateRandoTools.IsEnabled = false;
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
            if (showingRaces) return;
            bool initialSetup = LauncherClient.IsInitialSetup();
            if (initialSetup)
            {
                frmConfigure configForm = new frmConfigure();
                configForm.ShowModal();
                if (LauncherClient.IsInitialSetup()) { Close(); return; }
            }
            if (!isInitialized) _ = CheckServices();

            string core = LauncherClient.GetConfigValue("CoreInstalled");
            core = core != null ? core : "FastCore";
            lblCore.Foreground = core == "FastCore" ? Brushes.White : Brushes.IndianRed;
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
                    Platform.OpenUrl("https://forms.gle/cNHSaUwwtQEEjLDWA");
                }
                LauncherClient.SetAppConfig("SurveySeen", "Yes");
            }
        }

        private void btnTutorials_Click(object sender, EventArgs e)
        {
            frmTutorials frmTutorials = new frmTutorials();
            frmTutorials.ShowModal();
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
                pbBizhawk.Image = Artwork.Get("v_update.png");
                btnUpdateBizhawk.IsEnabled = false;
                btnUpdateBizhawk.Text = "Up to Date";
                lblBizhawk.Text = $"Bizhawk v{LauncherClient.GetConfigValue("BizHawkVersion")}";
                if (major210Update) btnUpdateRandoTools.PerformClick();
            }
            catch(Exception ex)
            {
                MessageBox.Show($"Error reaching updating BizHawk: {ex.Message}. Check your internet connection.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void linkLabel1_LinkClicked(object sender, EventArgs e)
        {
            if(seedUrl != "" && seedUrl != null) Platform.OpenUrl(seedUrl);
        }

        private void frmMain_DragEnter(object sender, DragEventArgs e)
        {
            var path = e.DataTransfer.TryGetFile()?.TryGetLocalPath();
            bool valid = !showingRaces && string.Equals(Path.GetExtension(path), ".ppf", StringComparison.OrdinalIgnoreCase);
            e.DragEffects = valid ? DragDropEffects.Copy : DragDropEffects.None;
            if (valid) btnPpfFile.Text = "Drop your PPF file here!";
        }

        private void frmMain_DragDrop(object sender, DragEventArgs e)
        {
            frmMain_DragLeave(sender, e);
            var path = e.DataTransfer.TryGetFile()?.TryGetLocalPath();
            if (showingRaces || !string.Equals(Path.GetExtension(path), ".ppf", StringComparison.OrdinalIgnoreCase)) return;
            LauncherClient.SetAppConfig("LastPPFFilePath", path);
            SetPPF(path);
        }

        private void frmMain_DragLeave(object sender, EventArgs e)
        {
            btnPpfFile.Text = "Select your Randomizer\r\nSeed file (.ppf)";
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
            try { new frmRandomizer(isOfflineMode).ShowModal(); }
            catch (Exception error) { MessageBox.Show(error.Message, "Could not open Randomizer"); }
        }

        async Task<bool> CheckForRandomizerUpdates()
        {
            var directory = LauncherClient.GetConfigValue("RandomizerPath");
            bool randomizerInstalled = directory != null && File.Exists(Path.Combine(directory, "Randomizer", Platform.GeneratorName));
            if (this.isOfflineMode) return randomizerInstalled;
            try
            {
                bool updateRequired = false;
                if (!randomizerInstalled)
                {
                    DialogResult result = MessageBox.Show("Before we need to install the Randomizer. Do you wish to download it?", "Download Randomizer", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (result == DialogResult.No) return false;
                    updateRequired = true;
                }else if(LauncherClient.GetLatestVersion(Releases.Generator) != LauncherClient.GetConfigValue("RandomizerVersion"))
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
                MessageBox.Show($"Error {error} the Randomizer: {GetExceptionMessage(ex)}. Check your internet connection.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return randomizerInstalled;
        }

        private static string GetExceptionMessage(Exception ex)
        {
            StringBuilder message = new StringBuilder(ex.Message);
            Exception inner = ex.InnerException;
            while (inner != null)
            {
                if (!string.IsNullOrWhiteSpace(inner.Message) && !message.ToString().Contains(inner.Message))
                {
                    message.Append(" (").Append(inner.Message).Append(")");
                }
                inner = inner.InnerException;
            }
            return message.ToString();
        }

        private void lblVersion_Click(object sender, EventArgs e)
        {

        }

        private void lblSurvey_LinkClicked(object sender, EventArgs e)
        {
            Platform.OpenUrl("https://forms.gle/cNHSaUwwtQEEjLDWA");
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
            Platform.OpenUrl("https://taliczealot.github.io/#/apps/replays");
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
            if (LauncherClient.GetConfigValue("ImportedUser") != null) return;
            try { await LauncherClient.UpdateRandoTools(); }
            catch (Exception error) { MessageBox.Show(error.Message, "Update failed"); return; }
            LauncherClient.RunPresetUpdates();
        }

        private async void pbLiveSplit_DoubleClick(object sender, EventArgs e)
        {
            if (LauncherClient.GetConfigValue("ImportedUser") != null) return;
            try { await LauncherClient.UpdateLiveSplit(); }
            catch (Exception error) { MessageBox.Show(error.Message, "Update failed"); return; }
        }

        private async void pbBizhawk_Click(object sender, EventArgs e)
        {
            if (LauncherClient.GetConfigValue("ImportedUser") != null) return;
            try { await LauncherClient.UpdateBizHawk(); }
            catch (Exception error) { MessageBox.Show(error.Message, "Update failed"); return; }
        }

        private void label1_Click_2(object sender, EventArgs e)
        {
            if (!this.isOfflineMode) Platform.OpenUrl("https://i.imgur.com/OcwegLW.png");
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
    }
}
