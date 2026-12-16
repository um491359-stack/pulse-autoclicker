// language: C#, file: SettingsPage.cs, target: Windows 10/11 (.NET Framework 4.8, csc)
// Settings page: global options, folders, about.
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Pulse
{
    public sealed class SettingsPage : UserControl, IPage
    {
        private readonly MainForm host;

        public SettingsPage(MainForm host)
        {
            this.host = host;
            BackColor = Palette.Bg;
            SetBounds(0, 0, 940, 900);
            Build();
        }

        private void Build()
        {
            Ui.Header(this, "Settings", "App options, data folders and info.", 20, 10);
            CardPanel c = Ui.Card(this, 20, 68, 900, 360);
            Label t = Draw.LabelOn("Pulse options", 18, 12, 300, 22, 10.5f, true, Palette.Text, Palette.Card);
            c.Controls.Add(t);

            Label n1 = Draw.LabelOn("Overlays & colour grades only while Roblox is in front", 18, 52, 420, 22, 9f, true, Palette.Text, Palette.Card);
            c.Controls.Add(n1);
            Label d1 = Draw.LabelOn("Off: they stay on everywhere.", 18, 74, 420, 16, 7.5f, false, Palette.Sub, Palette.Card);
            c.Controls.Add(d1);
            PulseToggle t1 = Ui.Toggle(c, 840, 56, host.OnlyRoblox, null);
            t1.Changed += delegate
            {
                host.OnlyRoblox = t1.On;
                if (host.Overlay != null) host.Overlay.OnlyRoblox = host.OnlyRoblox;
            };

            Label n2 = Draw.LabelOn("Display refresh rate used for the FPS readout", 18, 112, 420, 22, 9f, true, Palette.Text, Palette.Card);
            c.Controls.Add(n2);
            Label d2 = Draw.LabelOn("Set this to your monitor's real refresh rate if the FPS overlay looks wrong.", 18, 134, 420, 16, 7.5f, false, Palette.Sub, Palette.Card);
            c.Controls.Add(d2);
            NumericUpDown hz = new NumericUpDown();
            hz.Minimum = 30; hz.Maximum = 360; hz.Value = Math.Max(30, Math.Min(360, host.RefreshHz));
            hz.SetBounds(760, 112, 120, 28);
            hz.BackColor = Palette.Card2; hz.ForeColor = Palette.Text;
            hz.BorderStyle = BorderStyle.FixedSingle;
            hz.ValueChanged += delegate { host.RefreshHz = (int)hz.Value; };
            c.Controls.Add(hz);

            Label n3 = Draw.LabelOn("Hotkey", 18, 172, 420, 22, 9f, true, Palette.Text, Palette.Card);
            c.Controls.Add(n3);
            Label d3 = Draw.LabelOn("Change the clicker hotkey on the Combat page. Global recorder hotkeys: F9 replay, Alt+F10 save clip, F8 record.", 18, 194, 820, 16, 7.5f, false, Palette.Sub, Palette.Card);
            c.Controls.Add(d3);

            Label n4 = Draw.LabelOn("Data folder", 18, 240, 420, 22, 9f, true, Palette.Text, Palette.Card);
            c.Controls.Add(n4);
            Label d4 = Draw.LabelOn(AppPaths.Root, 18, 262, 600, 16, 7.5f, false, Palette.Sub, Palette.Card);
            c.Controls.Add(d4);
            Ui.Button(c, "Open data folder", 660, 240, 150, 34, 9f, Palette.Card2, Palette.Text).Click += delegate { AppPaths.Ensure(); Shell.Open(AppPaths.Root); };
            Ui.Button(c, "Open recordings", 660, 280, 150, 34, 9f, Palette.Card2, Palette.Text).Click += delegate { AppPaths.Ensure(); Shell.Open(AppPaths.Recordings); };

            CardPanel about = Ui.Card(this, 20, 440, 900, 160);
            Label at = Draw.LabelOn("Pulse Autoclicker + Toolkit  ·  v3.0 Aurora", 18, 14, 500, 24, 11f, true, Palette.Text, Palette.Card);
            about.Controls.Add(at);
            Label ad = Draw.LabelOn("Merged from Lyre and 5ol feature sets: autoclicker with duty cycle and range, Game Mode, resolution tools, gamma colour grades, FFlags editor, layered overlays, screen recorder with instant replay, macro recorder, Auto Kit, and reversible Windows tweaks.\n\nSingle-file C# WinForms build, .NET Framework 4.8, no installer. All settings stay on this PC.", 18, 46, 860, 100, 8.5f, false, Palette.Sub, Palette.Card);
            about.Controls.Add(ad);

            Label e = Draw.LabelOn("Close the window and Pulse restores anything it temporarily changed: resolution, gamma, power plan, priorities.", 20, 616, 900, 18, 8f, false, Palette.Sub, Palette.Bg);
            Controls.Add(e);
        }

        public void Tick() { }
    }
}
