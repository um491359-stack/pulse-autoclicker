// language: C#, file: Rbx.cs, target: Windows 10/11 (.NET Framework 4.8, csc)
// Roblox integration helpers: window bounds/focus, FFlags locations across players, safe flag R/W.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Web.Script.Serialization;

namespace Pulse
{
    public static class RbxWindow
    {
        public static readonly string[] ProcessNames = new string[]
        {
            "RobloxPlayerBeta", "RobloxPlayerLauncher", "Froststrap", "Bloxstrap", "BloxstrapRPC", "Voidstrap"
        };

        public static bool ClientRunning()
        {
            for (int i = 0; i < 2; i++)
            {
                try
                {
                    Process[] ps = Process.GetProcessesByName(ProcessNames[i]);
                    if (ps.Length > 0) return true;
                }
                catch { }
            }
            return false;
        }

        public static Process FindClient()
        {
            try
            {
                Process[] ps = Process.GetProcessesByName("RobloxPlayerBeta");
                Process best = null;
                for (int i = 0; i < ps.Length; i++)
                {
                    try
                    {
                        if (ps[i].MainWindowHandle != IntPtr.Zero) { if (best == null || ps[i].WorkingSet64 > best.WorkingSet64) best = ps[i]; }
                    }
                    catch { }
                }
                return best;
            }
            catch { return null; }
        }

        public static bool IsForeground()
        {
            return Native.IsRobloxForeground();
        }

        public static bool FocusClient()
        {
            try
            {
                Process p = FindClient();
                if (p == null || p.MainWindowHandle == IntPtr.Zero) return false;
                Native.ShowWindow(p.MainWindowHandle, 9); // SW_RESTORE
                Native.SetForegroundWindow(p.MainWindowHandle);
                return true;
            }
            catch { return false; }
        }

        public static bool MaximizeClient()
        {
            try
            {
                Process p = FindClient();
                if (p == null || p.MainWindowHandle == IntPtr.Zero) return false;
                Native.ShowWindow(p.MainWindowHandle, 3); // SW_MAXIMIZE
                Native.SetForegroundWindow(p.MainWindowHandle);
                return true;
            }
            catch { return false; }
        }

        public static RectangleInfo ClientBounds()
        {
            RectangleInfo r = new RectangleInfo();
            try
            {
                Process p = FindClient();
                if (p != null && p.MainWindowHandle != IntPtr.Zero)
                {
                    Native.RECT rc;
                    if (Native.GetWindowRect(p.MainWindowHandle, out rc))
                    {
                        r.X = rc.Left; r.Y = rc.Top; r.W = rc.Right - rc.Left; r.H = rc.Bottom - rc.Top;
                        r.Found = r.W > 0 && r.H > 0;
                    }
                }
            }
            catch { }
            return r;
        }

        public struct RectangleInfo { public int X, Y, W, H; public bool Found; }
    }

    public static class RbxPaths
    {
        public static string LocalRoot()
        {
            return Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        }

        public static readonly string[] Brands = new string[] { "Roblox", "Froststrap", "Bloxstrap", "Voidstrap" };

        public static List<string> AllFlagFiles()
        {
            List<string> res = new List<string>();
            foreach (string brand in Brands)
            {
                string root = Path.Combine(LocalRoot(), brand);
                if (!Directory.Exists(root)) continue;
                string rootCs = Path.Combine(root, "ClientSettings", "ClientAppSettings.json");
                if (File.Exists(rootCs) && !res.Contains(rootCs)) res.Add(rootCs);
                string versions = Path.Combine(root, "Versions");
                if (!Directory.Exists(versions)) continue;
                try
                {
                    string[] dirs = Directory.GetDirectories(versions, "version-*");
                    Array.Sort(dirs, StringComparer.OrdinalIgnoreCase);
                    for (int i = dirs.Length - 1; i >= 0; i--)
                    {
                        string cs = Path.Combine(dirs[i], "ClientSettings", "ClientAppSettings.json");
                        if (!res.Contains(cs)) res.Add(cs);
                    }
                }
                catch { }
            }
            return res;
        }

        public static string ActiveFlagFile()
        {
            List<string> all = AllFlagFiles();
            if (all.Count == 0) return null;
            for (int i = 0; i < all.Count; i++)
            {
                if (all[i].IndexOf("\\Versions\\", StringComparison.OrdinalIgnoreCase) >= 0) return all[i];
            }
            return all[0];
        }

        // Every ClientSettings file a Roblox-family install could load, existing or not.
        public static List<string> AllTargets()
        {
            List<string> res = new List<string>();
            foreach (string brand in Brands)
            {
                string root = Path.Combine(LocalRoot(), brand);
                if (!Directory.Exists(root)) continue;
                string rootJson = Path.Combine(root, "ClientSettings", "ClientAppSettings.json");
                if (!res.Contains(rootJson)) res.Add(rootJson);
                string versions = Path.Combine(root, "Versions");
                if (!Directory.Exists(versions)) continue;
                try
                {
                    string[] dirs = Directory.GetDirectories(versions, "version-*");
                    Array.Sort(dirs, StringComparer.OrdinalIgnoreCase);
                    if (dirs.Length > 0)
                    {
                        string cs = Path.Combine(dirs[dirs.Length - 1], "ClientSettings", "ClientAppSettings.json");
                        if (!res.Contains(cs)) res.Add(cs);
                    }
                }
                catch { }
            }
            return res;
        }

        // Always returns a writeable target, even before the first flag is applied.
        public static string TargetFile()
        {
            string a = ActiveFlagFile();
            if (a != null) return a;
            foreach (string brand in Brands)
            {
                string root = Path.Combine(LocalRoot(), brand);
                if (!Directory.Exists(root)) continue;
                string versions = Path.Combine(root, "Versions");
                if (Directory.Exists(versions))
                {
                    try
                    {
                        string[] dirs = Directory.GetDirectories(versions, "version-*");
                        Array.Sort(dirs, StringComparer.OrdinalIgnoreCase);
                        if (dirs.Length > 0) return Path.Combine(dirs[dirs.Length - 1], "ClientSettings", "ClientAppSettings.json");
                    }
                    catch { }
                }
            }
            return Path.Combine(LocalRoot(), "Roblox", "ClientSettings", "ClientAppSettings.json");
        }

        public static string BackupDir()
        {
            string b = Path.Combine(AppPaths.Root, "fflags_backup");
            Directory.CreateDirectory(b);
            return b;
        }

        public static string BackupPath(string file)
        {
            string key = file.Replace(':', '_').Replace('\\', '_').Replace('/', '_');
            if (key.Length > 180) key = key.Substring(key.Length - 180);
            return Path.Combine(BackupDir(), key + ".json");
        }

        public static string ReadAllFlags()
        {
            string file = ActiveFlagFile();
            if (file == null) return "";
            try { return File.ReadAllText(file, Encoding.UTF8); } catch { return ""; }
        }

        public static bool IsActiveFile(string path)
        {
            if (path == null) return false;
            string a = ActiveFlagFile();
            return a != null && string.Equals(a, path, StringComparison.OrdinalIgnoreCase);
        }
    }

    public static class RbxFlags
    {
        private static readonly JavaScriptSerializer js = new JavaScriptSerializer();
        private static readonly object sync = new object();

        public static Dictionary<string, object> ParseObject(string json, out string error)
        {
            error = "";
            if (string.IsNullOrEmpty(json)) return new Dictionary<string, object>();
            try
            {
                Dictionary<string, object> d = js.Deserialize<Dictionary<string, object>>(json);
                return d ?? new Dictionary<string, object>();
            }
            catch (Exception ex) { error = ex.Message; return null; }
        }

        public static string ApplyJson(string file, string json, out string error)
        {
            error = "";
            if (string.IsNullOrEmpty(file)) { error = "No Roblox ClientSettings file found"; return ""; }
            Dictionary<string, object> parsed = ParseObject(json, out error);
            if (parsed == null) { if (error.Length == 0) error = "Invalid JSON"; return ""; }
            lock (sync)
            {
                try
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(file));
                    string back = RbxPaths.BackupPath(file);
                    if (File.Exists(file) && !File.Exists(back)) File.Copy(file, back, true);
                    string clean = js.Serialize(parsed);
                    File.WriteAllText(file, clean, new UTF8Encoding(false));
                    return file;
                }
                catch (Exception ex) { error = ex.Message; return ""; }
            }
        }

        public static string ApplyToAllRobloxFiles(string json, out int written, out string error)
        {
            error = ""; written = 0;
            Dictionary<string, object> parsed = ParseObject(json, out error);
            if (parsed == null) { if (error.Length == 0) error = "Invalid JSON"; return ""; }
            List<string> files = RbxPaths.AllTargets();
            if (files.Count == 0) { error = "Roblox not found on this PC"; return ""; }
            string last = "";
            foreach (string f in files)
            {
                try
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(f));
                    string back = RbxPaths.BackupPath(f);
                    if (File.Exists(f) && !File.Exists(back)) File.Copy(f, back, true);
                    File.WriteAllText(f, js.Serialize(parsed), new UTF8Encoding(false));
                    last = f; written++;
                }
                catch (Exception ex) { error = ex.Message; }
            }
            return last;
        }

        public static string RestoreAll(out int restored)
        {
            restored = 0;
            List<string> files = RbxPaths.AllFlagFiles();
            foreach (string f in files)
            {
                try
                {
                    string back = RbxPaths.BackupPath(f);
                    if (File.Exists(back))
                    {
                        File.Copy(back, f, true);
                        restored++;
                    }
                }
                catch { }
            }
            return restored > 0 ? "Restored " + restored + " ClientSettings file(s) from backup" : "No backup files to restore";
        }
    }
}
