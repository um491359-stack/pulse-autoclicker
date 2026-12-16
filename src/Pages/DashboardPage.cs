// language: C#, file: DashboardPage.cs, target: Windows 10/11 (.NET Framework 4.8, csc)
// Dashboard: at-a-glance status, PC stats, quick jumps.
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Pulse
{
    public sealed partial class DashboardPage : UserControl, IPage
    {
        private readonly MainForm host;
        private Label lblClicks, lblCps, lblUptime, lblRoblox, lblCpu, lblMem, lblPc, lblCpuBar, lblMemBar;
        private Label lblRecState, lblGmState, lblClickState, lblKitState, lblOvState;

        public DashboardPage(MainForm host)
        {
            this.host = host;
            BackColor = Palette.Bg;
            SetBounds(0, 0, 940, 900);
            Build();
        }

        private Label OnCard(Control c, string text, int x, int y, int w, int h, float sz, bool bold, Color fore)
        {
            Label l = Draw.LabelOn(text, x, y, w, h, sz, bold, fore, c.BackColor);
            c.Controls.Add(l);
            return l;
        }

        private void Build()
        {
            Ui.Header(this, "Dashboard", "Pulse at a glance: what's running, your PC, and quick jumps.", 20, 10);
            lblRoblox = Draw.Label("Roblox not running", 660, 22, 260, 22, 9f, true, Palette.Sub);
            lblRoblox.TextAlign = ContentAlignment.MiddleRight;
            Controls.Add(lblRoblox);

            CardPanel hero = Ui.Card(this, 20, 70, 900, 120);
            OnCard(hero, "Everything's ready", 20, 12, 420, 34, 17f, true, Palette.Text);
            OnCard(hero, "Open Roblox, pick a page on the left, start with your hotkey.", 20, 48, 460, 18, 8.5f, false, Palette.Sub);
            OnCard(hero, "CLICKER", 480, 14, 130, 16, 7f, true, Palette.Sub);
            lblCps = OnCard(hero, "IDLE", 480, 32, 140, 34, 16f, true, Palette.Text);
            OnCard(hero, "CLICKS", 620, 14, 120, 16, 7f, true, Palette.Sub);
            lblClicks = OnCard(hero, "0", 620, 32, 120, 34, 16f, true, Palette.Text);
            OnCard(hero, "UPTIME", 750, 14, 120, 16, 7f, true, Palette.Sub);
            lblUptime = OnCard(hero, "00:00", 750, 32, 130, 34, 16f, true, Palette.Text);
            OnCard(hero, "Hotkey: " + host.Click.HotkeyName + " · " + (host.Click.HoldMode ? "Hold" : "Toggle"), 480, 84, 400, 18, 8f, false, Palette.Sub);

            // running now
            CardPanel run = Ui.Card(this, 20, 204, 470, 264);
            OnCard(run, "Running now", 18, 12, 300, 20, 10f, true, Palette.Text);
            int y = 44;
            lblClickState = OnCard(run, "Clicker — idle", 18, y, 430, 24, 9f, false, Palette.Text); y += 34;
            lblRecState = OnCard(run, "Record — off", 18, y, 430, 24, 9f, false, Palette.Text); y += 34;
            lblGmState = OnCard(run, "Game Mode — off", 18, y, 430, 24, 9f, false, Palette.Text); y += 34;
            lblOvState = OnCard(run, "Overlays — off", 18, y, 430, 24, 9f, false, Palette.Text); y += 34;
            lblKitState = OnCard(run, "Auto Kit — off", 18, y, 430, 24, 9f, false, Palette.Text); y += 36;
            OnCard(run, "Settings live in %APPDATA%\\PulseAutoclicker. Nothing leaves this PC.", 18, 220, 440, 18, 7.5f, false, Palette.Sub);

            BuildPc();
            BuildJumps();
        }

        private void BuildPc()
        {
            CardPanel pc = Ui.Card(this, 506, 204, 414, 264);
            OnCard(pc, "This PC", 18, 12, 300, 20, 10f, true, Palette.Text);
            OnCard(pc, "updated every second", 18, 32, 300, 16, 7.5f, false, Palette.Sub);
            OnCard(pc, "PROCESSOR", 18, 64, 120, 14, 7f, true, Palette.Sub);
            lblCpu = OnCard(pc, "0%", 330, 62, 70, 18, 8.5f, true, Palette.Text);
            lblCpu.TextAlign = ContentAlignment.MiddleRight;
            lblCpuBar = OnCard(pc, "", 18, 86, 378, 8, 8f, false, Palette.Accent);
            OnCard(pc, "MEMORY", 18, 108, 120, 14, 7f, true, Palette.Sub);
            lblMem = OnCard(pc, "0 / 0 GB", 280, 106, 120, 18, 8.5f, true, Palette.Text);
            lblMem.TextAlign = ContentAlignment.MiddleRight;
            lblMemBar = OnCard(pc, "", 18, 130, 378, 8, 8f, false, Palette.Accent2);
            lblPc = OnCard(pc, "", 18, 150, 384, 100, 8f, false, Palette.Sub);
        }

        private void BuildJumps()
        {
            CardPanel jumps = Ui.Card(this, 20, 484, 900, 160);
            OnCard(jumps, "Jump back in", 18, 12, 300, 20, 10f, true, Palette.Text);
            string[][] items = new string[][]
            {
                new string[] { "Combat", "Clicker, hotkey, presets", "combat" },
                new string[] { "Gaming", "Game Mode, FPS, ping", "gaming" },
                new string[] { "Overlays", "CPS, FPS, ping on screen", "overlays" },
                new string[] { "Record", "Instant replay, clips", "record" },
                new string[] { "Utility", "Resolution, brightness", "utility" },
                new string[] { "Tweaks", "Windows tweaks with undo", "tweaks" },
            };
            for (int i = 0; i < items.Length; i++)
            {
                int col = i % 3, row = i / 3;
                string id = items[i][2];
                FlatButton b = Ui.Button(jumps, items[i][0] + "\n" + items[i][1], 18 + col * 292, 44 + row * 54, 280, 46, 8.5f, Palette.Card2, Palette.Text);
                b.TextAlign = ContentAlignment.MiddleLeft;
                b.Click += delegate { host.ShowPage(id); };
            }
        }
    }
}
