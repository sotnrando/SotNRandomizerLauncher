using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.IO.Compression;
using System.Runtime.CompilerServices;
using System.Net.NetworkInformation;
using Newtonsoft.Json.Linq;
using System.Collections.Specialized;
using System.Text.RegularExpressions;
using System.Web;
using Newtonsoft.Json;

namespace SotNRandomizerLauncher
{
    public struct BingoData
    {

        public string bingoUrl;
        public string password;

        public BingoData(string bingoUrl, string password)
        {
            this.bingoUrl = bingoUrl;
            this.password = password;
        }
    }

    internal struct VersionData
    {

        public string version;
        public string changelog;

        public VersionData(string version, string changelog)
        {
            this.version = version;
            this.changelog = changelog;
        }
    }

    static class LauncherClient
    {
        public static string GetAPIUrl()
        {

            return "http://35.208.162.255:8080"; //"http://35.208.162.255:8080"
        }

        public static bool HasInternetConnection()
        {
            try { return !string.IsNullOrEmpty(Releases.Version(Releases.Generator)); }
            catch (Exception) { return false; }
        }

        public static void RequestAndStoreFile(string fileRequested, string fileExtension, string folder)
        {
            try
            {
                // Get the file name from the selected file path
                string selectedFilePath = RequestFile(fileRequested, fileExtension);
                string fileName = Path.GetFileName(selectedFilePath);

                // Get the current application directory
                string currentAppDirectory = AppDomain.CurrentDomain.BaseDirectory;
                Directory.CreateDirectory(Path.Combine(currentAppDirectory, "files", folder));
                // Combine the current app directory with the selected file name to get the destination path
                string destinationPath = Path.Combine(currentAppDirectory, "files", folder, fileName);

                // Copy the selected file to the destination path
                File.Copy(selectedFilePath, destinationPath, true);

                Console.WriteLine($"File copied to: {destinationPath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error copying file: {ex.Message}");
            }
        }

        public static string RequestFile(string fileRequested, string fileExtension)
        {
            // Create an instance of OpenFileDialog
            return Pick(fileRequested, fileExtension, null);
        }

        public static string InitiateStoreFile(string fileRequested, string suggestedFileName, string fileExtension)
        {
            return Pick(fileRequested, fileExtension, suggestedFileName);
        }

        private static string Pick(string title, string ext, string suggestion)
        {
            string path = Dialogs.Wait(Dialogs.FileAsync(title, ext, suggestion, GetConfigValue("LastPathBrowsed")));
            if (!string.IsNullOrEmpty(path)) SetLastBrowsed(path);
            return path ?? "";
        }

        public static bool InstallAreaRando()
        {
            string currentAppDirectory = AppDomain.CurrentDomain.BaseDirectory;
            // Extract the Area Rando Tool
            string areaRandoPath = Path.Combine(currentAppDirectory, "apps", "AreaRando");
            ExtractZipWithOverwrite(Path.Combine(currentAppDirectory, "baseFiles", "AreaRando.zip"), areaRandoPath);
            LauncherClient.SetAppConfig("AreaRandoPath", areaRandoPath);
            return true;
        }

        public static void InstallMapTracker()
        {
            // Extract the Map Tracker Tool
            string currentAppDirectory = AppDomain.CurrentDomain.BaseDirectory;
            string mapTrackerPath = Path.Combine(currentAppDirectory, "apps", "AreaRandoMapTracker");
            ExtractZipWithOverwrite(Path.Combine(currentAppDirectory, "baseFiles", "AreaRandoTracker.zip"), mapTrackerPath);
            LauncherClient.SetAppConfig("MapTrackerPath", mapTrackerPath);
        }

        public static async Task AsyncRandomizeGame(string ppfFile, frmMain frmMain)
        {
            await Task.Run(() => RandomizeGame(ppfFile, frmMain));
        }

        public static bool RandomizeGame(string ppfFile, frmMain frmMain)
        {
            frmMain.UpdateRandomizeStatus(10, "Creating directory...");
            string currentAppDirectory = AppDomain.CurrentDomain.BaseDirectory;
            string randomPath = Path.Combine(currentAppDirectory, "files", "randomized");
            Directory.CreateDirectory(randomPath);


            // First we need to copy the vanilla files, starting from Track 2 & CUE since they're static
            frmMain.UpdateRandomizeStatus(20, "Copying vanilla files to directory...");
            string track2Path = GetConfigValue("Track2Path");
            string cuePath = GetConfigValue("CuePath");
            string track2FileName = Path.GetFileName(track2Path);
            string cueFileName = Path.GetFileName(cuePath);
            File.Copy(track2Path, Path.Combine(randomPath, track2FileName), true);
            DiscPatch.CopyCue(cuePath, Path.Combine(randomPath, cueFileName), GetConfigValue("Track1Path"), track2Path);

            // Then we copy the vanilla track 1 and start randomization
            string track1Path = GetConfigValue("Track1Path");
            string track1FileName = Path.GetFileName(track1Path);
            frmMain.UpdateRandomizeStatus(40, "Applying PPF...");
            PatchBinCopy(ppfFile, Path.Combine(randomPath, track1FileName), true);
            frmMain.UpdateRandomizeStatus(100, "Game randomized.");
            return true;
        }

        public static void PatchBinCopy(string ppfFile, string baseBinPath, bool skin = false)
        {
            string temp = baseBinPath + "." + Guid.NewGuid().ToString("N");
            try
            {
                File.Copy(GetConfigValue("Track1Path"), temp);
                File.SetAttributes(temp, FileAttributes.Normal);
                DiscPatch.Apply(temp, ppfFile, skin);
                File.Move(temp, baseBinPath, true);
            }
            finally { File.Delete(temp); }
        }

        private static async Task WithProgress(Action<frmDownload> install)
        {
            var view = new frmDownload();
            view.Show(Dialogs.Owner);
            try { await Task.Run(() => install(view)); }
            finally { if (!view.IsDisposed) view.Close(); }
        }

        public static Task DownloadLiveSplit() => WithProgress(view =>
            Install(view, "LiveSplit", Releases.Timer, "LiveSplit", ApplyLiveSplitSettings));
        public static Task UpdateLiveSplit() => WithProgress(view => Install(view, "LiveSplit", Releases.Timer, "LiveSplit"));
        public static Task DownloadBizHawk() => WithProgress(view =>
        {
            Install(view, "BizHawk", Releases.Emulator, "BizHawk", ApplyBizHawkSettings);
            UpdateBizhawkConfig();
        });
        public static Task UpdateBizHawk() => WithProgress(view =>
        {
            Install(view, "BizHawk", Releases.Emulator, "BizHawk");
            UpdateBizhawkConfig();
            if (GetConfigValue("CoreInstalled") == "FastCore") SwapCores(true, false);
        });
        public static Task DownloadRandoTools() => WithProgress(view =>
            Install(view, "RandoTools", Releases.Tools, "SotnRandoTools", ApplyRandoToolsSettings));
        public static Task UpdateRandoTools() => WithProgress(view =>
            Install(view, "RandoTools", Releases.Tools, "Update", ApplyRandoToolsSettings));
        public static Task DownloadRandomizer() => WithProgress(view =>
            Install(view, "Randomizer", Releases.Generator, "Randomizer"));
        public static Task DownloadPresets() => WithProgress(view =>
            Install(view, "Presets", Releases.Generator, "Presets", ApplyPresets));

        public static void DeleteManagedApp(string name)
        {
            if (GetConfigValue("ImportedUser") != null || name is not ("LiveSplit" or "RandoTools" or "BizHawk"))
                throw new InvalidOperationException("Only launcher-managed installations can be removed.");
            var directory = Path.Combine(AppContext.BaseDirectory, "apps", name);
            if (Directory.Exists(directory)) Directory.Delete(directory, true);
            DeleteAppConfig(name + "Path");
            DeleteAppConfig(name + "Version");
            if (name == "BizHawk") DeleteAppConfig("BizHawkConfigVersion");
        }

        internal static void UpdateBizhawkConfig()
        {
            if (GetConfigValue("BizHawkVersion").Contains("2.10") && LauncherClient.GetConfigValue("BizHawkConfigVersion") != "2.10")
            {
                string currentAppDirectory = AppDomain.CurrentDomain.BaseDirectory;
                if (!Directory.Exists(Path.Combine(currentAppDirectory, "backup"))) Directory.CreateDirectory(Path.Combine(currentAppDirectory, "backup"));
                string bizHawkDirectory = GetConfigValue("BizHawkPath");
                string configPath = Path.Combine(bizHawkDirectory, "config.ini");
                File.Copy(configPath, Path.Combine(currentAppDirectory, "backup", "old-config.ini"), true);
                string json = File.ReadAllText(configPath);
                JObject jsonObj = JObject.Parse(json);
                jsonObj["CommonToolSettings"]["BizHawk.Client.EmuHawk.LuaConsole"] = new JObject();
                jsonObj["CustomToolSettings"]["BizHawk.Client.EmuHawk.LuaConsole"] = new JObject();
                jsonObj["LastWrittenFrom"] = "2.10";
                jsonObj["LastWrittenFromDetailed"] = "Version 2.10";
                jsonObj["FirstBoot"] = false;
                File.WriteAllText(configPath, jsonObj.ToString(Formatting.Indented));
                UpdateCores("2.10");
                LauncherClient.SetAppConfig("BizHawkConfigVersion", "2.10");
                SwapCores(true, false);
            }
        }

        public static void SetBizHawkLastRom()
        {
            string currentAppDirectory = AppDomain.CurrentDomain.BaseDirectory;
            string cuePath = GetConfigValue("CuePath");
            string randomPath = Path.Combine(currentAppDirectory, "files", "randomized", Path.GetFileName(cuePath));


            string bizHawkDirectory = GetConfigValue("BizHawkPath");
            string configPath = Path.Combine(bizHawkDirectory, "config.ini");
            string json = File.ReadAllText(configPath);
            JObject jsonObj = JObject.Parse(json);
            jsonObj["RecentRoms"]["recentlist"] = new JArray { randomPath };
            jsonObj["RecentRoms"]["AutoLoad"] = true;
            string recent = (string)jsonObj["RecentLua"]?["recentlist"]?.First;
            if (Path.GetFileName(recent) == "PSX-Autosplitter.lua")
                jsonObj["RecentLua"]["AutoLoad"] = false; // Passed explicitly when LiveSplit is enabled.
            File.WriteAllText(configPath, jsonObj.ToString(Formatting.Indented));
        }

        private static void UpdateCores(string version)
        {
            string currentAppDirectory = AppDomain.CurrentDomain.BaseDirectory;
            string bizHawkDirectory = GetConfigValue("BizHawkPath");
            string nymashockCorePath = Path.Combine(bizHawkDirectory, "dll", $"{version}.classic-core.zst");
            string nymafastCorePath = Path.Combine(bizHawkDirectory, "dll", $"{version}.fast-core.zst");
            File.Copy(Path.Combine(currentAppDirectory, "baseFiles", $"{version}.classic-core.zst"), nymashockCorePath, true);
            File.Copy(Path.Combine(currentAppDirectory, "baseFiles", $"{version}.fast-core.zst"), nymafastCorePath, true);
            SetAppConfig("CoreInstalled", "ClassicCore");
        }


        public static void SwapCores(bool toFastCore, bool showMessage)
        {
            try
            {
                string directory = Path.Combine(GetConfigValue("BizHawkPath"), "dll");
                string variant = toFastCore ? "fast" : "classic";
                string source = Path.Combine(directory, "2.10." + variant + "-core.zst");
                if (!File.Exists(source)) UpdateCores("2.10");
                File.Copy(source, Path.Combine(directory, "shock.wbx.zst"), true);
                SetAppConfig("CoreInstalled", toFastCore ? "FastCore" : "ClassicCore");
                if(showMessage) MessageBox.Show("Core changed succesfully!", "Core Swap", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }catch(Exception ex)
            {
                if (!showMessage) throw;
                MessageBox.Show($"Error swapping core: {ex.Message}", "Core Swap Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }


        #region ConfigOperations
        private static bool ApplyLiveSplitSettings(string targetDirectory)
        {
            // Apply base files and settings
            string currentAppDirectory = AppDomain.CurrentDomain.BaseDirectory;
            string lssTargetPath = Path.Combine(targetDirectory, "Castlevania Symphony of the Night.lss");
            string lslTargetPath = Path.Combine(targetDirectory, "LiveSplitLayout.lsl");
            string cfgTargetPath = Path.Combine(targetDirectory, "settings.cfg");
            File.Copy(Path.Combine(currentAppDirectory, "baseFiles", "Castlevania Symphony of the Night.lss"), lssTargetPath, true);
            File.Copy(Path.Combine(currentAppDirectory, "baseFiles", "LiveSplitLayout.lsl"), lslTargetPath, true);
            File.Copy(Path.Combine(currentAppDirectory, "baseFiles", "settings.cfg"), cfgTargetPath, true);
            var doc = System.Xml.Linq.XDocument.Load(cfgTargetPath);
            doc.Descendants("SplitsFile").First().Value = OperatingSystem.IsWindows() ? lssTargetPath : Path.GetFileName(lssTargetPath);
            doc.Descendants("LayoutPath").First().Value = OperatingSystem.IsWindows() ? lslTargetPath : Path.GetFileName(lslTargetPath);
            doc.Save(cfgTargetPath);
            return true;
        }

        public static void StoreCores(string currentAppDirectory, string targetDirectory)
        {
            UpdateCores("2.10");
            SetAppConfig("BizHawkConfigVersion", "2.10");
            string nymashockCorePath = Path.Combine(targetDirectory, "dll", "nymashock.wbx.zst");
            string nymafastCorePath = Path.Combine(targetDirectory, "dll", "nymafast.wbx");
            File.Copy(Path.Combine(currentAppDirectory, "baseFiles", "nymashock.wbx.zst"), nymashockCorePath, true);
            File.Copy(Path.Combine(currentAppDirectory, "baseFiles", "nymafast.wbx"), nymafastCorePath, true);
            SetAppConfig("CoreInstalled", "ClassicCore");
        }

        public static void StoreCompatCore(string currentAppDirectory, string targetDirectory)
        {
            string nymafastCorePath = Path.Combine(targetDirectory, "dll", "nymafast-comp.wbx");
            File.Copy(Path.Combine(currentAppDirectory, "baseFiles", "nymafast-comp.wbx"), nymafastCorePath, true);
        }

        internal static bool ApplyBizHawkSettings(string targetDirectory)
        {
            // Apply base files and settings
            string currentAppDirectory = AppDomain.CurrentDomain.BaseDirectory;
            // Store SaveRAM
            string saveRamPath = Path.Combine(targetDirectory, "PSX", "SaveRAM");
            Directory.CreateDirectory(saveRamPath);
            string saveRamFilePath = Path.Combine(saveRamPath, "Castlevania - Symphony of the Night (USA).SaveRAM");
            // Apply Config
            string cfgTargetPath = Path.Combine(targetDirectory, "config.ini");
            string autosplitterTargetPath = Path.Combine(targetDirectory, "PSX-Autosplitter.lua");
            File.Copy(Path.Combine(currentAppDirectory, "baseFiles", "Castlevania - Symphony of the Night (USA).SaveRAM"), saveRamFilePath, true);
            File.Copy(Path.Combine(currentAppDirectory, "baseFiles", "config.ini"), cfgTargetPath, true);
            File.Copy(Path.Combine(currentAppDirectory, "baseFiles", "PSX-Autosplitter.lua"), autosplitterTargetPath, true);
            string cuePath = GetConfigValue("CuePath");
            string randomPath = Path.Combine(currentAppDirectory, "files", "randomized", Path.GetFileName(cuePath));

            var config = JObject.Parse(File.ReadAllText(cfgTargetPath));
            config["RecentRoms"]["recentlist"] = new JArray(randomPath);
            config["RecentLua"]["recentlist"] = new JArray(autosplitterTargetPath);
            if (config["PathEntries"] != null) config["PathEntries"]["LastRomPath"] = Path.GetDirectoryName(randomPath);
            if (OperatingSystem.IsLinux())
            {
                // Allow Mono to choose the supported display, sound and input backends.
                config.Remove("DispMethod");
                config.Remove("SoundOutputMethod");
                config.Remove("HostInputMethod");
                config["RecentLua"]["AutoLoad"] = false;
            }
            File.WriteAllText(cfgTargetPath, config.ToString());
            // Install BIOS
            string biosPath = GetConfigValue("BiosPath");
            if(!Directory.Exists(Path.Combine(targetDirectory, "Firmware"))){
                Directory.CreateDirectory(Path.Combine(targetDirectory, "Firmware"));
            }
            File.Copy(biosPath, Path.Combine(targetDirectory, "Firmware", Path.GetFileName(biosPath)), true);

            return true;
        }

        private static bool ApplyRandoToolsSettings(string targetDirectory)
        {
            string emulator = GetConfigValue("BizHawkPath");
            string tools = Path.Combine(emulator, "ExternalTools");
            var full = Path.Combine(targetDirectory, "ExternalTools");
            CopyDirectory(Directory.Exists(full) ? full : targetDirectory, tools);
            if (OperatingSystem.IsLinux()) InstallMonoDependencies(emulator);
            return true;
        }

        internal static void InstallMonoDependencies(string emulator)
        {
            string tools = Path.Combine(emulator, "ExternalTools");
            string libraries = Path.Combine(tools, "SotnRandoTools", "dll");
            if (!Directory.Exists(libraries)) return;
            CopyDirectory(libraries, tools);
            CopyDirectory(libraries, Path.Combine(emulator, "dll"));
        }

        private static bool ApplyPresets(string targetDirectory)
        {
            string bizHawkDirectory = GetConfigValue("BizHawkPath");
            string presetsPath = Path.Combine(bizHawkDirectory, "ExternalTools", "SotnRandoTools", "Presets");
            CopyDirectory(targetDirectory, presetsPath);
            return true;
        }
        #endregion

        public static void CheckForPresetUpdates()
        {
            // Checks for the latest preset updates, with the option for imported users to ignore the update until next release.
            string latestPresetsVersion = LauncherClient.GetLatestVersion(Releases.Generator);
            bool importedUser = LauncherClient.GetConfigValue("ImportedUser") != null;
            if (importedUser && LauncherClient.GetConfigValue("PresetsIgnoredVersion") == latestPresetsVersion) return;

            if (latestPresetsVersion != LauncherClient.GetConfigValue("PresetsVersion"))
            {
                if (importedUser)
                {
                    DialogResult resultPres = MessageBox.Show("There's an update available for RandoTools presets. Do you want to install them? Press No to ignore until next release.", "Imported User Update Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                    if (resultPres == DialogResult.No)
                    {
                        LauncherClient.SetAppConfig("PresetsIgnoredVersion", latestPresetsVersion);
                        return;
                    }
                }
                RunPresetUpdates();
            }
        }

        public async static void RunPresetUpdates()
        {
            try { await LauncherClient.DownloadPresets(); }
            catch (Exception e) { MessageBox.Show(e.Message, "Preset update failed"); }
        }

        public static async Task CreateBingosyncRoom(Action<BingoData> bingoNotifier, string password = null)
        {
            using (HttpClientHandler handler = new HttpClientHandler())
            {
                handler.CookieContainer = new System.Net.CookieContainer();
                using (HttpClient client = new HttpClient(handler))
                {
                    // Step 1: Set up headers
                    client.DefaultRequestHeaders.Add("Accept", "text/html,application/xhtml+xml,application/xml;q=0.9,image/avif,image/webp,image/png,image/svg+xml,*/*;q=0.8");
                    client.DefaultRequestHeaders.Add("Accept-Language", "es-AR,es;q=0.8,en-US;q=0.5,en;q=0.3");
                    client.DefaultRequestHeaders.Add("Referer", "https://bingosync.com/");
                    client.DefaultRequestHeaders.Add("Origin", "https://bingosync.com");
                    client.DefaultRequestHeaders.Add("Connection", "keep-alive");
                    client.DefaultRequestHeaders.Add("Upgrade-Insecure-Requests", "1");
                    client.DefaultRequestHeaders.Add("Sec-Fetch-Dest", "document");
                    client.DefaultRequestHeaders.Add("Sec-Fetch-Mode", "navigate");
                    client.DefaultRequestHeaders.Add("Sec-Fetch-Site", "same-origin");
                    client.DefaultRequestHeaders.Add("Sec-Fetch-User", "?1");

                    // Step 2: Load the homepage to get the CSRF token
                    string homepageUrl = "https://bingosync.com/";
                    HttpResponseMessage response = await client.GetAsync(homepageUrl);
                    response.EnsureSuccessStatusCode();

                    string responseBody = await response.Content.ReadAsStringAsync();

                    // Extract the CSRF token using a regex
                    string csrfToken = Regex.Match(responseBody, @"<input type=""hidden"" name=""csrfmiddlewaretoken"" value=""(.*?)"">").Groups[1].Value;

                    // Step 3: Prepare the form data
                    Random random = new Random();
                    int randomNumber = random.Next(1000, 10000);
                    int randomPassword = random.Next(100000, 1000000);
                    if(password == null)
                    {
                        password = randomPassword.ToString();
                    }
                    var formData = new NameValueCollection
                    {
                        { "csrfmiddlewaretoken", csrfToken },
                        { "room_name", $"SotNRando-{randomNumber}" },
                        { "passphrase", password },
                        { "nickname", "LauncherClient" },
                        { "game_type", "18" },
                        { "custom_json", BingoObjectives() },
                        { "lockout_mode", "1" },
                        { "variant_type", "172" },
                        { "seed", "" },
                        { "hide_card", "on" }
                    };

                    // Convert the form data to a URL-encoded string
                    string postData = string.Join("&", Array.ConvertAll(formData.AllKeys, key =>
                        $"{HttpUtility.UrlEncode(key)}={HttpUtility.UrlEncode(formData[key])}"));

                    // Step 4: Send the POST request
                    var content = new StringContent(postData, System.Text.Encoding.UTF8, "application/x-www-form-urlencoded");
                    response = await client.PostAsync(homepageUrl, content);

                    if (response.IsSuccessStatusCode)
                    {
                        bingoNotifier(new BingoData(response.RequestMessage.RequestUri.ToString(), password));  // Notifies frmRandomizer of the Bingo Information
                    }
                    else
                    {
                        MessageBox.Show($"Failed to create room. Status code: {response.StatusCode}", "Error Creating Bingo Room", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private static string BingoObjectives()
        {
            return @"[{""name"": ""Collect all familiars""},
                    {""name"": ""Defeat Olrox with Sword Familiar Summoned""},
                    {""name"": ""Complete the Clock Tower Puzzle in both castles""},
                    {""name"": ""Do 40 or more damage with spirit orb on (Excluding Crits)""},
                    {""name"": ""Collect Spirit Orb, Faerie Scroll and Merman Statue""},
                    {""name"": ""Take Damage from the Confession Booth""},
                    {""name"": ""Collect holy symbol and Force of Echo""},
                    {""name"": ""Press the Shortcut Switch between Castle Entrance And Marble Gallery""},
                    {""name"": ""Press the Shortcut Switch between Castle Entrance And Caverns""},
                    {""name"": ""Defeat galamoth""},
                    {""name"": ""Defeat Hippogryph without having Soul of Bat or Gravity Boots""},
                    {""name"": ""Defeat Scylla with Holy Symbol Active""},
                    {""name"": ""Defeat granfaloon""},
                    {""name"": ""Defeat Medusa with only subweapons""},
                    {""name"": ""Defeat Scylla Without items, Spells, subweapons, or equipment""},
                    {""name"": ""Defeat Beezlebub Without Transforming""},
                    {""name"": ""Defeat Doppleganger 40 without subweapons""},
                    {""name"": ""Pickup silver ring while wearing spikebreaker""},
                    {""name"": ""Pickup spikebreaker while having Echo of Bat""},
                    {""name"": ""Use Gravity Boots on the Librarian""},
                    {""name"": ""Have fairy familiar uses a non healing item""},
                    {""name"": ""complete the spell menu""},
                    {""name"": ""visit the Jewel sword room""},
                    {""name"": ""visit the Beryl Circlet room""},
                    {""name"": ""Pickup skill of wolf, power of wolf, and soul of wolf""},
                    {""name"": ""Pickup Soul of bat, Fire of Bat, Echo, and Force of Echo""},
                    {""name"": ""Defeat creature using only spells""},
                    {""name"": ""All Castle 1 warps""},
                    {""name"": ""All castle 2 warps""},
                    {""name"": ""Collect Cube of Zoe after Defeating doppleganager 10""},
                    {""name"": ""Kill a dodo bird""},
                    {""name"": ""Look Through the telescope""},
                    {""name"": ""Kill Richter (You can save beforehand and reset after killing him)""},
                    {""name"": ""Defeat slogra and giabon at castle entrance""},
                    {""name"": ""Collect All Vlad Relics""},
                    {""name"": ""Kill a Guardian with Faerie Scroll active""},
                    {""name"": ""Kill 3 Azaghals with Faerie Scroll active""},
                    {""name"": ""Kill at least one Lion, Scarecrow, and Tin Man""},
                    {""name"": ""Kill at least one (Red) Venus Weed and Blue Venus Weed""},
                    {""name"": ""Defeat Fake Heroes (Sypha, Grant, and Trevor without spells)""},
                    {""name"": ""Have the Ghost Familiar Kill a Ghost""},
                    {""name"": ""Have the Devil Familiar kill an Imp""},
                    {""name"": ""Have the Bat Familiar kill an bat""},
                    {""name"": ""Kill at least 1 Ctulhu in both castles""},
                    {""name"": ""Kill grave keeper Using Fists and Kicks Only""},
                    {""name"": ""Kill a Frozen Half with Faerie Scroll active""},
                    {""name"": ""Kill at least 1 Blade, Hammer, and Gurkha with Faerie Scroll active""},
                    {""name"": ""Kill at least 1 fire demon""},
                    {""name"": ""Kill all 3 types of Spectral Sword (lvl 13, lvl 15, and lvl 36) with Faerie Scroll active""},
                    {""name"": ""Kill at least 5 Cloaked Knights with Faerie Scroll active""},
                    {""name"": ""Pickup Soul of Wolf after collecting Form of Mist""},
                    {""name"": ""kill spike ball with Faerie Scroll active""},
                    {""name"": ""visit cave life apple location (reverse demon switch breakable wall)""},
                    {""name"": ""visit reverse spike breaker room""},
                    {""name"": ""visit both sub weapon vats room""},
                    {""name"": ""Open Both Demon Switches""},
                    {""name"": ""Kill at least 1 Skull Lord in both castles with Faerie Scroll active""},
                    {""name"": ""Kill at least 1 Valhalla Knight in both castles""},
                    {""name"": ""Kill at least 1 Paranthropus in both castles""},
                    {""name"": ""Pickup Soul of Bat with Bat Card Active""},
                    {""name"": ""Visit the Infinite Peanuts Room (Reverse Succubus)""},
                    {""name"": ""See the ~Magically Sealed~ message in 4 locations""},
                    {""name"": ""See the ~Mist could pass~ message in 4 locations""},
                    {""name"": ""Visit the Alucard Shield Location""},
                    {""name"": ""Explore behind both rotating bookshelves""},
                    {""name"": ""Kill Karasuman in 2nd castle Without Defeating the Karasuman Boss""},
                    {""name"": ""Kill 5 (green) slimes""},
                    {""name"": ""Kill a Sword Lord, Hunting Girl, and Azaghal""},
                    {""name"": ""Talk to Librarian for the first time while in Bat Form""},
                    {""name"": ""Collect Holy Glasses From Maria""},
                    {""name"": ""Collect Gold Ring without Collecting Soul of Bat""},
                    {""name"": ""Have Sword Familiar Kill a Floating Sword Enemy (spectral sword, Vandal Sword, Hunting Girl, Azaghal)""},
                    {""name"": ""visit osafune room in reverse castle""}]";
        }


        #region DownloadWorkers


        private static void Install(frmDownload progress, string app, string project, string prefix,
            Func<string, bool> configure = null)
        {
            progress.UpdateDownload(0, $"Fetching latest {app} version...");
            var url = Releases.Asset(project, prefix);
            string apps = Path.Combine(AppContext.BaseDirectory, "apps");
            Directory.CreateDirectory(apps);
            string target = Path.Combine(apps, app);
            string archive = Path.Combine(apps, Guid.NewGuid().ToString("N") + (url?.EndsWith(".tar.gz") == true ? ".tar.gz" : ".zip"));
            string stage = archive + ".unpacked";
            try
            {
                progress.UpdateDownload(5, $"Downloading {app}...");
                DownloadFile(url, archive);
                progress.UpdateDownload(60, $"Installing {app}...");
                Releases.Extract(archive, stage, app);
                if (app == "Randomizer" && !File.Exists(Path.Combine(stage, "Randomizer", Platform.GeneratorName)))
                    throw new InvalidDataException("The release is missing the randomizer for this platform.");
                if (app == "BizHawk" && !File.Exists(Path.Combine(stage, Platform.EmulatorName)))
                    throw new InvalidDataException("The release is missing BizHawk for this platform.");
                if (app is "RandoTools" or "Presets" or "Randomizer" && Directory.Exists(target))
                    Directory.Delete(target, true);
                if (Directory.Exists(target)) CopyDirectory(stage, target);
                else Directory.Move(stage, target);
                progress.UpdateDownload(80, "Applying base Settings...");
                configure?.Invoke(target);
                SetAppConfig(new Dictionary<string, string>
                {
                    [app + "Path"] = target, [app + "Version"] = Releases.Version(project)
                });
                progress.UpdateDownload(100, "Download Complete!");
            }
            finally
            {
                File.Delete(archive);
                if (Directory.Exists(stage)) Directory.Delete(stage, true);
            }
        }

        internal static void DownloadFile(string downloadUrl, string destinationPath)
        {
            if (string.IsNullOrWhiteSpace(downloadUrl))
            {
                throw new InvalidOperationException("The latest release does not contain a valid download URL.");
            }

            using (HttpClient client = new HttpClient { Timeout = TimeSpan.FromSeconds(6) })
            {
                // Release assets can be large; avoid the default 100 second HttpClient timeout.
                client.Timeout = TimeSpan.FromMinutes(10);
                client.DefaultRequestHeaders.UserAgent.ParseAdd("SotNRandomizerLauncher");
                using (HttpResponseMessage response = client.GetAsync(downloadUrl, HttpCompletionOption.ResponseHeadersRead).GetAwaiter().GetResult())
                {
                    response.EnsureSuccessStatusCode();
                    using (Stream contentStream = response.Content.ReadAsStreamAsync().GetAwaiter().GetResult())
                    using (FileStream fileStream = new FileStream(destinationPath, FileMode.Create, FileAccess.Write, FileShare.None))
                    {
                        contentStream.CopyTo(fileStream);
                    }
                }
            }
        }

        public static dynamic CallDataAPI(string path)
        {
            try
            {
                using var client = new HttpClient { Timeout = TimeSpan.FromSeconds(6) };
                return JsonConvert.DeserializeObject(client.GetStringAsync($"{GetAPIUrl()}/{path}").GetAwaiter().GetResult());
            }
            catch (Exception error) when (error is HttpRequestException or TaskCanceledException or JsonException)
            {
                return null;
            }
        }

        public static string GetLatestVersion(string project) => Releases.Version(project);

        public static VersionData GetLauncherVersion()
        {
            if (Releases.Asset(Releases.Launcher, Releases.LauncherAsset) == null) return new VersionData("", "");
            return new VersionData(Releases.Version(Releases.Launcher), (string)Releases.Get(Releases.Launcher)["body"]);
        }
        #endregion

        #region UtilityMethods
        public static void ExtractZipWithOverwrite(string archive, string target) => Releases.ExtractZip(archive, target);

        static void CopyDirectory(string sourceDir, string targetDir)
        {
            // Create the target directory if it doesn't exist
            if (!Directory.Exists(targetDir))
            {
                Directory.CreateDirectory(targetDir);
            }
            // Get the subdirectories of the source directory
            string[] subDirectories = Directory.GetDirectories(sourceDir);

            // Copy files in the source directory
            foreach (string file in Directory.GetFiles(sourceDir))
            {
                string fileName = Path.GetFileName(file);
                string destFile = Path.Combine(targetDir, fileName);
                File.Copy(file, destFile, true); // Set overwrite to true to overwrite existing files
            }

            // Recursively copy subdirectories
            foreach (string subDir in subDirectories)
            {
                string subDirName = Path.GetFileName(subDir);
                string targetSubDir = Path.Combine(targetDir, subDirName);
                CopyDirectory(subDir, targetSubDir);
            }
        }

        public static bool IsInitialSetup()
        {
            return GetConfigValue("InitialSetupCheck") == null;
        }

        public async static Task InitialSetupDone()
        {
            // Install the Preset Files
            DialogResult resultPres = DialogResult.Yes;
            if (LauncherClient.GetConfigValue("ImportedUser") != null)
            {
                resultPres = MessageBox.Show("This installation includes a few optional updates to RandoTools presets. Do you want to install them?", "Imported User Update Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            }
            if (resultPres == DialogResult.Yes) await DownloadPresets();

            LauncherClient.SetAppConfig("InitialSetupCheck", "Done");
            LauncherClient.SetAppConfig("LauncherVersion", UpdateHandler.GetCurrentVersion().ToString());
            MessageBox.Show("Setup Successful! You can now use the Randomizer Launcher.", "Setup Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult result = MessageBox.Show("It seems this is the first time you're using the Launcher. Do you want to check our Tutorials?", "Welcome to SotN Randomizer!", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
            if(result == DialogResult.Yes)
            {
                frmTutorials frmTutorials = new frmTutorials();
                frmTutorials.ShowModal();
            }
        }

        public static void DeleteAppConfig(string key) => SetAppConfig(key, null);
        public static void SetAppConfig(string key, string value) => SetAppConfig(new() { [key] = value });
        public static void SetAppConfig(Dictionary<string, string> values) => Settings.Write(values);
        public static string GetConfigValue(string key) => Settings.Read(key);

        public static Dictionary<string, string> LoadCurrentEvent()
        {
            string apiUrl = $"{GetAPIUrl()}/events/current";

            using (HttpClient client = new HttpClient { Timeout = TimeSpan.FromSeconds(6) })
            {
                HttpResponseMessage response = client.GetAsync(apiUrl).Result;
                if (response.IsSuccessStatusCode)
                {
                    string jsonString = response.Content.ReadAsStringAsync().Result;
                    dynamic result = Newtonsoft.Json.JsonConvert.DeserializeObject(jsonString);
                    string eventTitle = result.event_title;
                    string eventSubtitle = result.event_subtitle;
                    Dictionary<string, string> resultDict = new Dictionary<string, string>
                    {
                        { "EventTitle", eventTitle },
                        { "EventSubtitle", eventSubtitle }
                    };
                    return resultDict;
                }
            }
            return null;
        }

        public static Dictionary<string, string> LoadSeedOfTheWeek()
        {
            string apiUrl = $"{GetAPIUrl()}/events/week_seed";

            using (HttpClient client = new HttpClient { Timeout = TimeSpan.FromSeconds(6) })
            {
                HttpResponseMessage response = client.GetAsync(apiUrl).Result;
                if (response.IsSuccessStatusCode)
                {
                    string jsonString = response.Content.ReadAsStringAsync().Result;
                    dynamic result = Newtonsoft.Json.JsonConvert.DeserializeObject(jsonString);
                    string presetName = result.preset_name;
                    string seedUrl = result.seed_link;
                    Dictionary<string, string> resultDict = new Dictionary<string, string>
                    {
                        { "PresetName", presetName },
                        { "SeedURL", seedUrl }
                    };
                    return resultDict;
                }
            }
            return null;
        }

        private static void SetLastBrowsed(string path)
        {
            try
            {
                string pathBrowsed = Path.GetDirectoryName(path);
                SetAppConfig("LastPathBrowsed", pathBrowsed);
            }catch(Exception)
            {
                return;
            }
        }
        #endregion
    }
}
