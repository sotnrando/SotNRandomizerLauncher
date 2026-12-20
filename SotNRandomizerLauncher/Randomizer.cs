using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace SotNRandomizerLauncher
{
    internal static class Randomizer
    {
        public static async Task<bool> StartRandomization(
                Action<int> progressBarUpdate,
                Action<string> updateSeed,
                Action<string> updateEquipment,
                RandomizerOptions options,
                CancellationToken randomizerCancellation,
                Action<bool> finishRandomize,
                Action<int> updateBatch,
                int batchSeedNumber
            )
        {
            string suggestedFileName = "";
            if (string.IsNullOrWhiteSpace(options.Seed) || options.Seed == "(Optional)")
            {
                options.Seed = GenerateSeedName();
            }
            suggestedFileName = $"{options.Preset}-{options.Seed}";
            if (options.AreaRando) suggestedFileName += "-AR";


            options.PpfFilePath = LauncherClient.InitiateStoreFile("Seed Preset File", suggestedFileName, "ppf");
            if (options.PpfFilePath == "") return false;
            if (batchSeedNumber == 1)
            {
                await Task.Run(() => RandomizeSeedAsync(progressBarUpdate, updateSeed, updateEquipment, options, randomizerCancellation, finishRandomize, false));
            }
            else
            {
                await Task.Run(() => BatchRandomization(progressBarUpdate, updateSeed, updateEquipment, options, randomizerCancellation, finishRandomize, updateBatch, batchSeedNumber));
            }
            return true;
        }

        public static async Task BatchRandomization(
                Action<int> progressBarUpdate,
                Action<string> updateSeed,
                Action<string> updateEquipment,
                RandomizerOptions options,
                CancellationToken randomizerCancellation,
                Action<bool> finishRandomize,
                Action<int> updateBatch,
                int batchSeedNumber
           )
        {
            for( int i = 0; i < batchSeedNumber; i++)
            {
                options.Seed = GenerateSeedName();
                options.PpfFilePath = Path.Combine(Path.GetDirectoryName(options.PpfFilePath), $"{options.Preset}-{options.Seed}.ppf");
                await Task.Run(() => RandomizeSeedAsync(progressBarUpdate, updateSeed, updateEquipment, options, randomizerCancellation, finishRandomize, true));
                updateBatch(i+1);
                if (randomizerCancellation.IsCancellationRequested)
                {
                    return;
                }
            }
            finishRandomize(true);
            MessageBox.Show($"{batchSeedNumber} Seeds generated successfully!", "Randomization Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static string GenerateSeedName()
        {
            List<string> adjectives;
            List<string> nouns;

            int month = DateTime.Now.Month;

            switch (month)
            {
                case 10:
                    adjectives = Constants.adjectivesHalloween;
                    nouns = Constants.nounsHalloween;
                    break;
                case 12:
                    adjectives = Constants.adjectivesHolidays;
                    nouns = Constants.nounsNormal;
                    break;
                default:
                    adjectives = Constants.adjectivesNormal;
                    nouns = Constants.nounsNormal;
                    break;

            }


            Random random = new Random();
            string adjective = adjectives[random.Next(adjectives.Count)];
            string noun = nouns[random.Next(nouns.Count)];
            int number = random.Next(1000);

            if (number % 100 == 69)
            {
                return adjective + noun + "69Nice";
            }

            return adjective + noun + number.ToString();
        }

        public static async Task RandomizeSeedAsync(
            Action<int> progressBarUpdate,
            Action<string> updateSeed,
            Action<string> updateEquipment,
            RandomizerOptions options,
            CancellationToken randomizerCancellation,
            Action<bool> finishRandomize,
            bool hideMessage
        )
        {
            progressBarUpdate(10);
            string folder = Path.Combine(LauncherClient.GetConfigValue("RandomizerPath"), "Randomizer");
            var startInfo = Platform.Generator(folder, options.GenerateArguments());
            startInfo.RedirectStandardOutput = true;
            startInfo.RedirectStandardError = true;

            progressBarUpdate(30);
            // Create a cancellation token source to signal the progress update loop to stop
            // This will make the progress bar slowly raise until it finishes generating
            using var cts = new CancellationTokenSource();
            _ = UpdateProgressBar(progressBarUpdate, 30, 80, cts.Token);
            using var process = Process.Start(startInfo);
            var outputTask = process.StandardOutput.ReadToEndAsync();
            var errorTask = process.StandardError.ReadToEndAsync();
            try
            {
                await process.WaitForExitAsync(randomizerCancellation);
            }
            catch (OperationCanceledException)
            {
                if (!process.HasExited) process.Kill(true);
                throw;
            }
            finally { cts.Cancel(); }
            var output = await outputTask;
            var error = await errorTask;
            if (process.ExitCode != 0 || !File.Exists(options.PpfFilePath))
                throw new InvalidOperationException(string.IsNullOrWhiteSpace(error) ? "Randomizer did not produce a PPF." : error);
            progressBarUpdate(80);
            randomizerCancellation.ThrowIfCancellationRequested();
            if (options.AreaRando) RunAreaRandomization(options);
            updateSeed($"Seed: {options.Seed}");
            if (options.ShowEquipment)
            {
                string[] outputLines = output.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None);
                string equipment = "";
                bool foundStartingEquipment = false;
                for (int i = 0; i < outputLines.Length; i++)
                {
                    // This reads the CLI from the point where it starts listing the equipment
                    if (outputLines[i].ToLower().Contains("starting equipment".ToLower()))
                    {
                        foundStartingEquipment = true;
                    }

                    if (foundStartingEquipment)
                    {
                        equipment += $"{outputLines[i]}\n";
                    }
                }
                updateEquipment(equipment);
            }
            else
            {
                updateEquipment("Starting Equipment: Equipment hidden.");
            }

            if (!hideMessage)
            {
                MessageBox.Show("Seed generated successfully!", "Randomization Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                finishRandomize(true);
            }
            progressBarUpdate(100);
        }

        static void DeleteIfExists(string path)
        {
            if (File.Exists(path)) File.Delete(path);
        }

        static void RunAreaRandomization(RandomizerOptions options)
        {
            string areaRandoPath = LauncherClient.GetConfigValue("AreaRandoPath");
            string psxOrg = Path.Combine(areaRandoPath, "SotN_PSX.org");
            string areaRandoSeedFile = Path.Combine(areaRandoPath, "arearando.PPF");
            string newBinPath = Path.Combine(areaRandoPath, "arearando.bin");
            try
            {
                // First, we need a copy of the track 1 bin patched with the generated PPF
                LauncherClient.PatchBinCopy(options.PpfFilePath, newBinPath);
                // Similarly to BH Tool, we need a SotN_PSX.org file for PPF generation in the AreaRando folder
                File.Copy(LauncherClient.GetConfigValue("Track1Path"), psxOrg, true);
                // After the game is patched, we can use the patched version to apply Area Randomization to it.
                var arguments = options.AreaRandoOptions.GenerateArguments(Platform.WindowsPath(newBinPath));
                var startInfo = Platform.WindowsTool(areaRandoPath, "SOTN_AR.exe", arguments);
                using (Process process = new Process { StartInfo = startInfo })
                {
                    process.Start();
                    process.WaitForExit();
                }
                // Now that the PPF is generated, copy it to the target path
                File.Copy(areaRandoSeedFile, options.PpfFilePath, true);
            }
            finally
            {
                // Cleanup the temporary files
                DeleteIfExists(psxOrg);
                DeleteIfExists(areaRandoSeedFile);
                DeleteIfExists(newBinPath);
            }
        }

        private static async Task UpdateProgressBar(Action<int> progressBarUpdate, int startValue, int endValue, CancellationToken cancellationToken)
        {
            int currentValue = startValue;
            int increment = 1;  // Increment value for each step
            int delay = 2000;   // Delay in milliseconds (2 seconds)

            while (currentValue < endValue && !cancellationToken.IsCancellationRequested)
            {
                await Task.Delay(delay, cancellationToken);
                currentValue += increment;
                progressBarUpdate(currentValue);
            }
        }


    }
}
