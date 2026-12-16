// language: C#, file: PagesFactory.cs, target: Windows 10/11 (.NET Framework 4.8, csc)
// Page registry: builds a page by id.
using System;
using System.Windows.Forms;

namespace Pulse
{
    public static class PagesFactory
    {
        public static UserControl Create(MainForm host, string id)
        {
            switch (id)
            {
                case "dashboard": return new DashboardPage(host);
                case "combat": return new CombatPage(host);
                case "gaming": return new GamingPage(host);
                case "utility": return new UtilityPage(host);
                case "mods": return new ModsPage(host);
                case "overlays": return new OverlaysPage(host);
                case "record": return new RecordPage(host);
                case "music": return new MusicPage(host);
                case "macros": return new MacrosPage(host);
                case "tweaks": return new TweaksPage(host);
                case "settings": return new SettingsPage(host);
            }
            return null;
        }

        public static void Build(MainForm host) { host.LoadSettings(); host.Rec.MaxRingSeconds = 30; }
    }
}
