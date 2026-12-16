// language: C#, file: Tweaks.cs, target: Windows 10/11 (.NET Framework 4.8, csc)
// Tweak framework: registry values with backup+restore, flat-JSON FFlag merge, custom action state.
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Web.Script.Serialization;
using Microsoft.Win32;

namespace Pulse
{
    public sealed class TweakDef
    {
        public string Id, Section, Name, Desc, Tag;
        public bool NeedsAdmin;
        public Func<bool> Check;
        public Action Apply;
        public Action Revert;
    }

    public static class Ff
    {
        private static JavaScriptSerializer ser = new JavaScriptSerializer();

        public static Dictionary<string, object> Parse(string json)
        {
            if (string.IsNullOrEmpty(json)) return new Dictionary<string, object>();
            try
            {
                Dictionary<string, object> p = ser.Deserialize<Dictionary<string, object>>(json);
                return p ?? new Dictionary<string, object>();
            }
            catch { return new Dictionary<string, object>(); }
        }

        public static string Serialize(Dictionary<string, object> d) { return ser.Serialize(d); }

        public static bool NumEquals(Dictionary<string, object> d, string key, double v)
        {
            if (!d.ContainsKey(key)) return false;
            try { return Math.Abs(Convert.ToDouble(d[key]) - v) < 0.001; } catch { return false; }
        }

        public static string CurrentText() { return RobloxLocator.TryReadFFlags(RobloxLocator.Selected); }
        public static Dictionary<string, object> Current() { return Parse(CurrentText()); }

        public static string Merge(Dictionary<string, object> updates)
        {
            Dictionary<string, object> d = Current();
            foreach (KeyValuePair<string, object> kv in updates) d[kv.Key] = kv.Value;
            string json = Serialize(d);
            return RobloxLocator.WriteFFlags(RobloxLocator.Selected, json);
        }
    }

    public static class TweakStore
    {
        public static readonly Dictionary<string, string> Backup = new Dictionary<string, string>();
        public static readonly HashSet<string> CustomOn = new HashSet<string>();
        private static bool loaded;

        public static void EnsureLoaded()
        {
            if (loaded) return;
            loaded = true;
            try
            {
                if (File.Exists(AppPaths.TweakBackup))
                {
                    foreach (string ln in File.ReadAllLines(AppPaths.TweakBackup))
                    {
                        int i = ln.IndexOf('|');
                        if (i > 0) Backup[ln.Substring(0, i)] = ln.Substring(i + 1);
                    }
                }
            }
            catch { }
            try
            {
                string p = Path.Combine(AppPaths.Root, "tweak_custom.txt");
                if (File.Exists(p)) foreach (string s in File.ReadAllLines(p)) if (s.Trim().Length > 0) CustomOn.Add(s.Trim());
            }
            catch { }
        }

        public static void Save()
        {
            try
            {
                AppPaths.Ensure();
                List<string> lines = new List<string>();
                foreach (KeyValuePair<string, string> kv in Backup) lines.Add(kv.Key + "|" + kv.Value);
                File.WriteAllLines(AppPaths.TweakBackup, lines.ToArray(), Encoding.UTF8);
                File.WriteAllLines(Path.Combine(AppPaths.Root, "tweak_custom.txt"), new List<string>(CustomOn).ToArray(), Encoding.UTF8);
            }
            catch { }
        }

        public static void SaveCustom()
        {
            try
            {
                AppPaths.Ensure();
                File.WriteAllLines(Path.Combine(AppPaths.Root, "tweak_custom.txt"), new List<string>(CustomOn).ToArray(), Encoding.UTF8);
            }
            catch { }
        }

        // record current registry value before the first overwrite (format: hive|sub|name|exists|kind|value)
        public static void BackupValue(string id, string hive, string sub, string name)
        {
            EnsureLoaded();
            if (Backup.ContainsKey(id)) return;
            string record;
            try
            {
                using (RegistryKey k = Reg.Open(hive, sub, false))
                {
                    if (k == null) record = hive + "|" + sub + "|" + name + "|0|0|";
                    else
                    {
                        object v = k.GetValue(name);
                        if (v == null) record = hive + "|" + sub + "|" + name + "|0|0|";
                        else
                        {
                            RegistryValueKind kind = k.GetValueKind(name);
                            int kd = kind == RegistryValueKind.DWord ? 1 : 0;
                            record = hive + "|" + sub + "|" + name + "|1|" + kd + "|" + Convert.ToString(v, System.Globalization.CultureInfo.InvariantCulture);
                        }
                    }
                }
            }
            catch { record = hive + "|" + sub + "|" + name + "|0|0|"; }
            Backup[id] = record;
            Save();
        }

        public static bool RestoreValue(string id, string hive, string sub, string name, object fallback, RegistryValueKind kind)
        {
            EnsureLoaded();
            bool restored = false;
            string rec;
            if (Backup.TryGetValue(id, out rec))
            {
                string[] p = rec.Split(new char[] { '|' }, 6);
                if (p.Length == 6)
                {
                    bool existed = p[3] == "1";
                    if (existed)
                    {
                        if (p[4] == "1")
                        {
                            int v;
                            int.TryParse(p[5], out v);
                            Reg.Write(p[0], p[1], p[2], v, RegistryValueKind.DWord);
                        }
                        else Reg.Write(p[0], p[1], p[2], p[5], RegistryValueKind.String);
                    }
                    else Reg.Delete(p[0], p[1], p[2]);
                    restored = true;
                }
                Backup.Remove(id);
                Save();
            }
            if (!restored) Reg.Write(hive, sub, name, fallback, kind);
            return restored;
        }

        public static int RestoreAll()
        {
            EnsureLoaded();
            int n = 0;
            List<string> ids = new List<string>(Backup.Keys);
            foreach (string id in ids)
            {
                string rec = Backup[id];
                string[] p = rec.Split(new char[] { '|' }, 6);
                if (p.Length < 6) continue;
                try
                {
                    if (p[3] == "1")
                    {
                        if (p[4] == "1")
                        {
                            int v; int.TryParse(p[5], out v);
                            Reg.Write(p[0], p[1], p[2], v, RegistryValueKind.DWord);
                        }
                        else Reg.Write(p[0], p[1], p[2], p[5], RegistryValueKind.String);
                    }
                    else Reg.Delete(p[0], p[1], p[2]);
                    n++;
                }
                catch { }
            }
            Backup.Clear();
            Save();
            return n;
        }
    }
}
