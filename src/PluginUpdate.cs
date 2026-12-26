using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace Moonleaf
{
    // The EXE carries its own matched plugin. Never install adjacent scripts
    // from an unpacked directory or infer an install target from a log file.
    static class PluginUpdate
    {
        static readonly string[] Files = { "MoonleafLetter.exe", "__init__.py", "plugin.yaml" };
        static readonly string[] LegacySources = {
            "c2466d91b7efa977371a8f64d8151c507fb9aebf5c1f71c221ecdd2ba7f8b746", // 3.1.1
            "cb255898f0614aea7c0a7fd818e00dcb48a3d438a64233c2159426466bf27299", // 3.2.0
            "6e7bb8454a146a5ef875b2e5c572021f79f6e2065e7ee5db6ec2f4c9286f998d"  // 3.3.0
        };

        static byte[] Resource(string name)
        {
            using (var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(name))
            using (var data = new MemoryStream()) {
                if (stream == null) throw new IOException("Build the app with Build.ps1 first.");
                stream.CopyTo(data);
                return data.ToArray();
            }
        }

        static string Hash(byte[] data)
        {
            using (var sha = SHA256.Create())
                return BitConverter.ToString(sha.ComputeHash(data)).Replace("-","").ToLowerInvariant();
        }

        static string Sources(byte[] script, byte[] manifest)
        {
            string text = Encoding.UTF8.GetString(script) + Encoding.UTF8.GetString(manifest);
            return Hash(Encoding.UTF8.GetBytes(text.Replace("\r\n","\n")));
        }

        static string VersionOf(byte[] manifest)
        {
            return Regex.Match(Encoding.UTF8.GetString(manifest), "(?m)^version: \"([0-9.]+)\"\\r?$").Groups[1].Value;
        }

        static void CheckPath(string path)
        {
            if ((File.GetAttributes(path) & FileAttributes.ReparsePoint) != 0)
                throw new IOException("Linked files require a manual update.");
        }

        internal static string Inspect(string home, out bool update)
        {
            update = false;
            string folder = Path.Combine(home, "plugins", "moonleaf-cues");
            if (!Directory.Exists(folder)) return "Letter plugin not installed";
            try {
                CheckPath(home);
                CheckPath(Path.GetDirectoryName(folder));
                CheckPath(folder);
                var installed = new byte[Files.Length][];
                for (int i=0; i<Files.Length; i++) {
                    string path = Path.Combine(folder, Files[i]);
                    if (i == 0 && !File.Exists(path)) continue;
                    CheckPath(path);
                    if (new FileInfo(path).Length > 8000000) return "Custom plugin · check manually";
                    installed[i] = File.ReadAllBytes(path);
                }
                var yaml = Resource(Files[2]);
                string current = VersionOf(installed[2]), target = VersionOf(yaml);
                string helper = installed[0] == null ? "missing" : FileVersionInfo.GetVersionInfo(Path.Combine(folder, Files[0])).ProductVersion;
                string label = "Plugin " + current + "  ·  Helper " + helper;
                string sources = Sources(installed[1], installed[2]);
                bool same = sources == Sources(Resource(Files[1]), yaml);
                if (same && installed[0] != null && Hash(installed[0]) == Hash(Resource(Files[0])))
                    return label + "  ·  Matched";
                Version version;
                var app = Assembly.GetExecutingAssembly().GetName().Version;
                var ownVersion = new Version(app.Major, app.Minor, app.Build);
                if ((!same && !Array.Exists(LegacySources, x=>x == sources)) ||
                    (installed[0] != null && (!Version.TryParse(helper, out version) || version > ownVersion ||
                    FileVersionInfo.GetVersionInfo(Path.Combine(folder, Files[0])).FileDescription != "Hermes Familiar letter helper")))
                    return label + "  ·  Check manually";
                update = true;
                return label + "  ·  Update to " + target;
            } catch (IOException) { return "Letter plugin · check files manually"; }
              catch (UnauthorizedAccessException) { return "Letter plugin · access denied"; }
              catch (System.ComponentModel.Win32Exception) { return "Letter helper · check manually"; }
        }

        internal static string Install(string home)
        {
            bool update;
            Inspect(home, out update);
            if (!update) throw new IOException("No recognized older plugin found.");
            var helpers = Process.GetProcessesByName("MoonleafLetter");
            foreach (var helper in helpers) helper.Dispose();
            if (helpers.Length != 0)
                throw new IOException("Finish open letters before updating.");
            string folder = Path.Combine(home, "plugins", "moonleaf-cues");
            string root = Path.Combine(home, "backups");
            Directory.CreateDirectory(root);
            CheckPath(root);
            string backup = Path.Combine(root, "moonleaf-cues-" + DateTime.Now.ToString("yyyyMMdd-HHmmss-fff"));
            if (Directory.Exists(backup)) throw new IOException("Backup already exists.");
            Directory.CreateDirectory(backup);
            int changed = 0;
            try {
                foreach (var name in Files) {
                    string dest = Path.Combine(folder, name), temp = Path.Combine(backup, name + ".new");
                    var data = Resource(name);
                    File.WriteAllBytes(temp, data);
                    if (File.Exists(dest)) File.Replace(temp, dest, Path.Combine(backup, name));
                    else File.Move(temp, dest);
                    changed++;
                    if (Hash(File.ReadAllBytes(dest)) != Hash(data)) throw new IOException("Verification failed.");
                }
            } catch {
                while (changed > 0) {
                    string name = Files[--changed], old = Path.Combine(backup, name), dest = Path.Combine(folder, name);
                    if (File.Exists(old)) File.Replace(old, dest, null);
                    else File.Move(dest, old + ".new");
                }
                throw;
            }
            return backup;
        }
    }
}
