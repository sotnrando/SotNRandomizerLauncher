using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace SotNRandomizerLauncher
{
    internal static class RaceAccount
    {
        private static readonly string Folder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SotNRandomizerLauncher");
        private static readonly string LastServer = Path.Combine(Folder, "server.txt");
        private static readonly string Login = Path.Combine(Folder, "racer.dat");

        public static string HostedOrigin(string address)
        {
            Uri uri;
            if (!Uri.TryCreate(address, UriKind.Absolute, out uri) || uri.Scheme != "https" ||
                uri.IsLoopback || uri.UserInfo != "" || uri.AbsolutePath != "/" || uri.Query != "" || uri.Fragment != "")
                return null;
            return uri.GetLeftPart(UriPartial.Authority);
        }

        public static string DefaultServer()
        {
            var bundled = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "baseFiles", "matchmaking-server.txt");
            foreach (var file in new[] { bundled, LastServer })
            {
                if (!File.Exists(file)) continue;
                try
                {
                    var origin = HostedOrigin(File.ReadAllText(file).Trim());
                    if (origin != null) return origin;
                }
                catch (IOException) { }
                catch (UnauthorizedAccessException) { }
            }
            return null;
        }

        // A changed server or Windows user must never receive the saved ID.
        public static string Restore(string address)
        {
            string origin = HostedOrigin(address);
            if (origin == null) return null;
            if (!OperatingSystem.IsWindows()) return Platform.ReadSecret(origin);
            if (!File.Exists(Login)) return null;
            try
            {
                byte[] clear = ProtectedData.Unprotect(File.ReadAllBytes(Login),
                    Encoding.UTF8.GetBytes(origin), DataProtectionScope.CurrentUser);
                return Encoding.UTF8.GetString(clear);
            }
            catch (CryptographicException) { return null; }
            catch (IOException) { return null; }
            catch (UnauthorizedAccessException) { return null; }
        }

        public static void Save(string address, string id)
        {
            var origin = HostedOrigin(address);
            if (origin == null) return;
            Directory.CreateDirectory(Folder);
            File.WriteAllText(LastServer, origin);
            if (!OperatingSystem.IsWindows())
            {
                Platform.SaveSecret(origin, id);
                return;
            }
            if (string.IsNullOrEmpty(id))
            {
                File.Delete(Login);
                return;
            }
            var encrypted = ProtectedData.Protect(Encoding.UTF8.GetBytes(id),
                Encoding.UTF8.GetBytes(origin), DataProtectionScope.CurrentUser);
            File.WriteAllBytes(Login, encrypted);
        }
    }
}
