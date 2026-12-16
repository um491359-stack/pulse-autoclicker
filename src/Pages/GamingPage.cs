// language: C#, file: GamingPage.cs, target: Windows 10/11 (.NET Framework 4.8, csc)
// Gaming page: Game Mode + ping test.
using System;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;

namespace Pulse
{
    public sealed partial class GamingPage : UserControl, IPage
    {
        private readonly MainForm host;
        private FlatButton btnPower;
        private Label lblMode, lblSlowed, lblFreed, lblV1, lblV2, lblV3, lblAvg, lblMin, lblMax, lblJitter, lblLoss, lblNet;
        private bool lastOn, burstRunning;

        public GamingPage(MainForm host)
        {
            this.host = host;
            BackColor = Palette.Bg;
            SetBounds(0, 0, 940, 900);
            Build();
        }

        private Label On(Control c, string text, int x, int y, int w, int h, float sz, bool bold, Color fore)
        {
            Label l = Draw.LabelOn(text, x, y, w, h, sz, bold, fore, c.BackColor);
            c.Controls.Add(l);
            return l;
        }

        private void Build()
        {
            Ui.Header(this, "Gaming", "One switch for smoother Roblox, plus a ping check.", 20, 10);

            CardPanel mode = Ui.Card(this, 20, 68, 900, 236);
            On(mode, "Game Mode", 18, 12, 300, 22, 10.5f, true, Palette.Text);
            On(mode, "Turn it on and play. Everything goes back when you stop.", 18, 34, 340, 16, 8f, false, Palette.Sub);

            btnPower = new FlatButton();
            btnPower.Text = "OFF\nTap to start";
            btnPower.SetBounds(360, 28, 180, 180);
            btnPower.Style(Palette.Card2, Palette.Text, 11f, true);
            btnPower.FlatAppearance.BorderSize = 1;
            btnPower.FlatAppearance.BorderColor = Palette.Line;
            Draw.RoundControl(btnPower, 90);
            btnPower.Click += delegate { ToggleMode(); };
            mode.Controls.Add(btnPower);

            On(mode, "ROBLOX", 610, 60, 100, 14, 7f, true, Palette.Sub);
            lblMode = On(mode, "not running", 610, 78, 260, 20, 9f, true, Palette.Text);
            On(mode, "APPS SLOWED DOWN", 610, 108, 140, 14, 7f, true, Palette.Sub);
            lblSlowed = On(mode, "-", 610, 126, 100, 20, 9f, true, Palette.Text);
            On(mode, "MEMORY FREED", 760, 108, 140, 14, 7f, true, Palette.Sub);
            lblFreed = On(mode, "-", 760, 126, 120, 20, 9f, true, Palette.Text);
            On(mode, "High performance power plan · Roblox on High priority", 610, 160, 280, 16, 7.5f, false, Palette.Sub);

            CardPanel what = Ui.Card(this, 20, 316, 900, 168);
            On(what, "What Game Mode does", 18, 12, 320, 20, 10f, true, Palette.Text);
            lblV1 = On(what, "Boost Roblox — Roblox gets the CPU first, runs on High priority.", 18, 44, 860, 20, 8.5f, false, Palette.Text);
            lblV2 = On(what, "Calm background apps — windowed apps drop to Below normal priority.", 18, 74, 860, 20, 8.5f, false, Palette.Text);
            lblV3 = On(what, "Free up memory — background apps hand back unused memory.", 18, 104, 860, 20, 8.5f, false, Palette.Text);
            On(what, "Nothing permanent: priorities and power plan go back when you stop.", 18, 138, 860, 16, 7.5f, false, Palette.Sub);

            BuildPing();
        }
    }
}
