using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace SotNRandomizerLauncher
{
    internal static class UpdateHandler
    {
        public static int GetCurrentVersion()
        {
            return 12; // Must be updated with every release
        }

        private static int GetInstalledVersion()
        {
            string ver = LauncherClient.GetConfigValue("LauncherVersion");
            int version = 0;
            if (ver != null)
            {
                version = int.Parse(ver);
            }
            return version;
        }

        private static void SetInstalledVersion(int version)
        {
            LauncherClient.SetAppConfig("LauncherVersion", version.ToString());
        }
        public static void UpdateLauncher()
        {
            int installedVersion = GetInstalledVersion();
            int latestVersion = GetCurrentVersion();
            int installedTo = 0;
            if (installedVersion == latestVersion) return;

            for(int i = installedVersion + 1; i <= latestVersion; i++)
            {
                RunUpdateForVersion(i);
                installedTo = i;
            }
            SetInstalledVersion(installedTo);
        }

        static void RunUpdateForVersion(int version)
        {
            switch (version)
            {
                case 5:
                    Version5();
                    break;
                case 6:
                    Version6();
                    break;
                case 7:
                    Version7();
                    break;
                case 8:
                    Version8();
                    break;
                case 9:
                    Version9();
                    break;
                case 10:
                    Version10();
                    break;
                case 11:
                    Version11();
                    break;
                case 12:
                    UpdateBundledSplitter();
                    break;
            }
        }

        static void Version6()
        {
            // Sets up the files for the Fast Core
            string bizHawkDirectory = LauncherClient.GetConfigValue("BizHawkPath");
            string currentAppDirectory = AppDomain.CurrentDomain.BaseDirectory;
            LauncherClient.StoreCores(currentAppDirectory, bizHawkDirectory);
            LauncherClient.SwapCores(false, false);
            MessageBox.Show("This update has reset your core back to Classic Core. If you want to use the Fast Core, swap it again in the Settings.", "Update Warning", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        static void Version5()
        {
            LauncherClient.SetAppConfig("RandoToolsVersion", "1.6.9");
        }

        static void Version7()
        {
            LauncherClient.InstallAreaRando();
            string bizHawkDirectory = LauncherClient.GetConfigValue("BizHawkPath");
            string currentAppDirectory = AppDomain.CurrentDomain.BaseDirectory;
            LauncherClient.StoreCompatCore(currentAppDirectory, bizHawkDirectory);
        }

        static void Version8()
        {
            LauncherClient.InstallAreaRando();
        }

        static void Version9()
        {
            LauncherClient.InstallMapTracker();
        }

        static void Version10()
        {
            string bizPath = LauncherClient.GetConfigValue("BizHawkPath");
            string filePath = Path.Combine(bizPath, "ExternalTools", "SotnRandoTools", "Presets", "april-fools.json");
            try
            {
                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                }
            }
            catch (Exception)
            {

            }
        }

        static void UpdateBundledSplitter()
        {
            if (LauncherClient.GetConfigValue("ImportedUser") != null) return;
            string folder = LauncherClient.GetConfigValue("BizHawkPath");
            if (string.IsNullOrEmpty(folder)) return;
            const string script = "PSX-Autosplitter.lua";
            string target = Path.Combine(folder, script);
            if (!File.Exists(target)) return;
            // Preserve user edits, including custom splits. Only upgrade the old stock script.
            string text = File.ReadAllText(target).ReplaceLineEndings("\n");
            var digest = System.Security.Cryptography.SHA256.HashData(Encoding.UTF8.GetBytes(text));
            if (Convert.ToHexStringLower(digest) == "54010010f82ec6c80b6f23ba96f0200f34bae96d15c03a0650dcaea03bfa5b73")
                File.Copy(Path.Combine(AppContext.BaseDirectory, "baseFiles", script), target, true);
        }

        static void Version11()
        {
            LauncherClient.SetAppConfig("LastAlucardPalette", "0");
            LauncherClient.SetAppConfig("LastAlucardLiner", "0");
            LauncherClient.SetAppConfig("LastWolfPalette", "0");
            LauncherClient.SetAppConfig("LastWolfLiner", "0");
            MessageBox.Show("New skins have been released! Your skins have been reset back to Default. Choose your skin in the Skin Selector!", "Skin Reset", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
