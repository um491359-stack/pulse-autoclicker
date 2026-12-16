// language: C#, file: Macros.cs, target: Windows 10/11 (.NET Framework 4.8, csc)
// Macro file store + kit mash engine (Auto Kit page).
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading;

namespace Pulse
{
    public static class MacroStore
    {
        public static List<string> ListNames()
        {
            List<string> names = new List<string>();
            try
            {
                AppPaths.Ensure();
                foreach (string f in Directory.GetFiles(AppPaths.Macros, "*.macro"))
                    names.Add(Path.GetFileNameWithoutExtension(f));
            }
            catch { }
            names.Sort(StringComparer.OrdinalIgnoreCase);
            return names;
        }

        public static string PathFor(string name) { return Path.Combine(AppPaths.Macros, name + ".macro"); }

        public static void Save(string name, MacroEvent[] events)
        {
            try
            {
                AppPaths.Ensure();
                List<string> lines = new List<string>();
                for (int i = 0; i < events.Length; i++)
                    lines.Add(events[i].DelayMs + "|" + events[i].Kind + "|" + events[i].Code);
                File.WriteAllLines(PathFor(name), lines.ToArray(), Encoding.UTF8);
            }
            catch { }
        }

        public static MacroEvent[] Load(string name)
        {
            try
            {
                string p = PathFor(name);
                if (!File.Exists(p)) return new MacroEvent[0];
                string[] lines = File.ReadAllLines(p);
                List<MacroEvent> ev = new List<MacroEvent>();
                for (int i = 0; i < lines.Length; i++)
                {
                    string[] s = lines[i].Trim().Split('|');
                    if (s.Length < 3) continue;
                    MacroEvent e = new MacroEvent();
                    e.DelayMs = int.Parse(s[0]);
                    e.Kind = int.Parse(s[1]);
                    e.Code = int.Parse(s[2]);
                    ev.Add(e);
                }
                return ev.ToArray();
            }
            catch { return new MacroEvent[0]; }
        }

        public static void Delete(string name)
        {
            try { File.Delete(PathFor(name)); } catch { }
        }
    }

    public sealed class KitDef
    {
        public string Id, Name, Role;
        public int[] Keys;
        public int DelayMs = 140;
        public bool Enabled;
        public volatile bool On;
    }

    public static class KitEngine
    {
        public static List<KitDef> Kits = BuildDefaults();
        private static Thread thread;
        private static volatile bool stop;

        private static List<KitDef> BuildDefaults()
        {
            List<KitDef> l = new List<KitDef>();
            l.Add(K("crossbow", "Auto Crossbow", "Fighter", new int[] { 0x31, 0x32, 0x33, 0x34, 0x35 }));
            l.Add(K("hannah", "Hannah", "Fighter", new int[] { 0x31, 0x32, 0x33 }));
            l.Add(K("reaper", "Grim Reaper", "Fighter", new int[] { 0x31, 0x32, 0x33, 0x34 }));
            l.Add(K("beatrix", "Beekeeper Beatrix", "Support", new int[] { 0x31, 0x32, 0x33, 0x34, 0x35, 0x36 }));
            l.Add(K("detector", "Metal Detector", "Economy", new int[] { 0x31, 0x32, 0x33, 0x34 }));
            l.Add(K("stella", "Star Collector Stella", "Support", new int[] { 0x31, 0x32, 0x33, 0x34, 0x35 }));
            l.Add(K("void", "Void Knight", "Fighter", new int[] { 0x31, 0x32, 0x33, 0x34, 0x35, 0x36 }));
            l.Add(K("fisher", "Fisher", "Support", new int[] { 0x31, 0x32, 0x33 }));
            l.Add(K("whim", "Whim", "Movement", new int[] { 0x31, 0x32, 0x33, 0x34 }));
            l.Add(K("ginger", "Gingerbread Man", "Economy", new int[] { 0x31, 0x32, 0x33, 0x34, 0x35 }));
            l.Add(K("pirate", "Pirate Davey", "Movement", new int[] { 0x31, 0x32, 0x33, 0x34, 0x35 }));
            l.Add(K("evelynn", "Evelynn", "Fighter", new int[] { 0x31, 0x32, 0x33, 0x34 }));
            return l;
        }

        private static KitDef K(string id, string name, string role, int[] keys)
        {
            KitDef k = new KitDef();
            k.Id = id; k.Name = name; k.Role = role; k.Keys = keys;
            return k;
        }

        public static void Start()
        {
            if (thread != null) return;
            stop = false;
            thread = new Thread(Loop);
            thread.IsBackground = true;
            thread.Start();
        }

        public static void Stop() { stop = true; }

        public static void SetActive(KitDef wanted)
        {
            for (int i = 0; i < Kits.Count; i++) Kits[i].On = Kits[i] == wanted;
            if (wanted != null) { wanted.Enabled = true; wanted.On = true; }
        }

        public static KitDef Active()
        {
            for (int i = 0; i < Kits.Count; i++) if (Kits[i].On) return Kits[i];
            return null;
        }

        private static void Loop()
        {
            Native.timeBeginPeriod(1);
            while (!stop)
            {
                KitDef k = Active();
                if (k == null || !k.Enabled || !Native.IsRobloxForeground())
                {
                    Thread.Sleep(50);
                    continue;
                }
                for (int i = 0; i < k.Keys.Length; i++)
                {
                    if (!k.On || !k.Enabled) break;
                    Native.Key(k.Keys[i]);
                    Thread.Sleep(k.DelayMs);
                }
                Thread.Sleep(260);
            }
            Native.timeEndPeriod(1);
        }
    }
}
