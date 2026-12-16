// language: C#, file: DashboardPage.cs, target: Windows 10/11 (.NET Framework 4.8, csc)
// v3 Dashboard: hero, four stat tiles, running-now panel, PC panel, quick actions.
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Pulse
{
    public sealed partial class DashboardPage : UserControl, IPage
    {
        private readonly MainForm host;
        private Label lblClicks, lblCps, lblUptime, lblRoblox;
        private Label lblCpu, lblMem, lblPc;
        private PulseBar lblCpuBar, lblMemBar;
        private Label lblRecState, lblGmState, lblClickState, lblKitState, lblOvState;
        private Label lblHeroSub;
        private FlatButton btnHero;
        private bool lastRun;

        public DashboardPage(MainForm host)
        {
            this.host = host;
            BackColor = Palette.Bg;
            SetBounds(0, 0, 940, 860);
            Build();
        }

        private Label OnCard(Control c, string text, int x, int y, int w, int h, float sz, bool bold, Color fore)
        {
            Label l = Draw.LabelOn(text, x, y, w, h, sz, bold, fore, c.BackColor);
            c.Controls.Add(l);
            return l;
        }

        private void Stat(string caption, string glyph, int x, Label value)
        {
            CardPanel c = Ui.Card(this, x, 218, 213, 104);
            IconBox ib = new IconBox(glyph, Palette.Accent);
            ib.SetBounds(165, 12, 34, 34);
            c.Controls.Add(ib);
            Label cap = Draw.LabelOn(caption.ToUpperInvariant(), 16, 14, 130, 16, 7.2f, true, Palette.Faint, Palette.Card);
            c.Controls.Add(cap);
            value.Parent = c;
            value.SetBounds(16, 42, 190, 40);
            value.Font = new Font("Segoe UI", 19f, FontStyle.Bold);
            value.TextAlign = ContentAlignment.MiddleLeft;
            c.Controls.Add(value);
        }

        private void Build()
        {
            Ui.Header(this, "Dashboard", "Everything at a glance — clicker, Roblox, recording, overlays.", 24, 12);

            // hero
            CardPanel hero = Ui.Card(this, 20, 80, 900, 122);
            hero.Edge = Palette.Accent;
            IconBox hb = new IconBox("combat", Palette.Accent);
            hb.SetBounds(22, 26, 52, 52);
            hero.Controls.Add(hb);
            Label ht = Draw.LabelOn("Pulse Autoclicker", 90, 20, 470, 40, 22f, true, Palette.Text, Palette.Card);
            hero.Controls.Add(ht);
            lblHeroSub = Draw.LabelOn("Ready — Roblox-ready clicker with the full toolkit behind it.", 90, 66, 520, 22, 9f, false, Palette.Sub, Palette.Card);
            hero.Controls.Add(lblHeroSub);
            btnHero = Ui.Button(hero, "Start clicking", 694, 22, 182, 46, 10.5f, Palette.Accent, Color.White);
            btnHero.Click += delegate
            {
                host.SetClickRun(!host.Click.Engine.Run);
                RefreshHero();
            };
            Label hk = Draw.LabelOn(host.Click.HotkeyName + "  ·  " + (host.Click.HoldMode ? "hold to click" : "toggle clicking"), 694, 76, 182, 18, 8f, false, Palette.Sub, Palette.Card);
            hk.TextAlign = ContentAlignment.MiddleCenter;
            hero.Controls.Add(hk);

            // stat tiles
            lblClicks = new Label(); lblCps = new Label(); lblUptime = new Label(); lblRoblox = new Label();
            Stat("Clicks", "combat", 20, lblClicks);
            Stat("Speed", "tweaks", 249, lblCps);
            Stat("Uptime", "record", 478, lblUptime);
            Stat("Roblox", "shield", 707, lblRoblox);
            lblRoblox.Font = new Font("Segoe UI", 13.5f, FontStyle.Bold);
            lblRoblox.Text = "—";
            lblClicks.Text = "0"; lblCps.Text = "IDLE"; lblUptime.Text = "00:00";

            // running now
            CardPanel run = Ui.Card(this, 20, 342, 560, 296);
            Label rt = Draw.LabelOn("Running now", 20, 14, 300, 24, 11.5f, true, Palette.Text, Palette.Card);
            run.Controls.Add(rt);
            Label rsub = Draw.LabelOn("Live states from every service", 20, 38, 300, 16, 8f, false, Palette.Faint, Palette.Card);
            run.Controls.Add(rsub);
            lblClickState = Row(run, "Clicker idle", 60, 0, "combat");
            lblRecState = Row(run, "Record off", 104, 1, "record");
            lblGmState = Row(run, "Game Mode off", 148, 2, "power");
            lblOvState = Row(run, "Overlays off", 192, 3, "overlays");
            lblKitState = Row(run, "Auto Kit off", 236, 4, "macros");

            // this pc
            CardPanel pc = Ui.Card(this, 596, 342, 324, 296);
            Label pt = Draw.LabelOn("This PC", 20, 14, 200, 24, 11.5f, true, Palette.Text, Palette.Card);
            pc.Controls.Add(pt);
            Label c1 = Draw.LabelOn("CPU", 20, 52, 80, 16, 7.4f, true, Palette.Faint, Palette.Card);
            pc.Controls.Add(c1);
            lblCpu = Draw.LabelOn("0%", 210, 48, 94, 20, 9.5f, true, Palette.Text, Palette.Card);
            lblCpu.TextAlign = ContentAlignment.MiddleRight;
            pc.Controls.Add(lblCpu);
            lblCpuBar = new PulseBar();
            lblCpuBar.Fill = Palette.Accent; lblCpuBar.Fill2 = Palette.AccentHot;
            lblCpuBar.SetBounds(20, 72, 284, 8);
            pc.Controls.Add(lblCpuBar);
            Label c2 = Draw.LabelOn("MEMORY", 20, 96, 80, 16, 7.4f, true, Palette.Faint, Palette.Card);
            pc.Controls.Add(c2);
            lblMem = Draw.LabelOn("0 / 0 GB", 160, 92, 144, 20, 9.5f, true, Palette.Text, Palette.Card);
            lblMem.TextAlign = ContentAlignment.MiddleRight;
            pc.Controls.Add(lblMem);
            lblMemBar = new PulseBar();
            lblMemBar.Fill = Palette.Teal; lblMemBar.Fill2 = Palette.Accent2;
            lblMemBar.SetBounds(20, 116, 284, 8);
            pc.Controls.Add(lblMemBar);
            lblPc = Draw.LabelOn("", 20, 140, 288, 140, 8f, false, Palette.Sub, Palette.Card);
            lblPc.TextAlign = ContentAlignment.TopLeft;
            pc.Controls.Add(lblPc);

            // quick actions
            Label qa = Draw.Label("Quick actions", 24, 654, 240, 18, 8f, true, Palette.Faint);
            Controls.Add(qa);
            FlatButton q1 = Ui.Button(this, "Open Combat", 20, 680, 172, 46, 9.5f, Palette.Card2, Palette.Text);
            q1.Click += delegate { host.ShowPage("combat"); };
            FlatButton q2 = Ui.Button(this, "Overlays", 204, 680, 172, 46, 9.5f, Palette.Card2, Palette.Text);
            q2.Click += delegate { host.ShowPage("overlays"); };
            FlatButton q3 = Ui.Button(this, "Record", 388, 680, 172, 46, 9.5f, Palette.Card2, Palette.Text);
            q3.Click += delegate { host.ShowPage("record"); };
            FlatButton q4 = Ui.Button(this, "Macros & Kits", 572, 680, 172, 46, 9.5f, Palette.Card2, Palette.Text);
            q4.Click += delegate { host.ShowPage("macros"); };
            FlatButton q5 = Ui.Button(this, "Tweaks", 756, 680, 164, 46, 9.5f, Palette.Card2, Palette.Text);
            q5.Click += delegate { host.ShowPage("tweaks"); };
            Label foot = Draw.Label("Ctrl: click speed, duty cycle, mouse button, hotkey, presets.  Roblox-only click mode keeps clicks off when Roblox isn't in front.", 24, 746, 880, 18, 7.8f, false, Palette.Faint);
            Controls.Add(foot);
            RefreshHero();
        }

        private Label Row(Control parent, string text, int y, int idx, string glyph)
        {
            CardPanel pill = new CardPanel();
            pill.Fill = Palette.Card2; pill.Radius = 12; pill.Sheen = false;
            pill.SetBounds(16, y, 528, 36);
            IconBox ib = new IconBox(glyph, Palette.Accent2);
            ib.SetBounds(10, 8, 20, 20);
            pill.Controls.Add(ib);
            Label l = Draw.LabelOn(text, 40, 2, 478, 32, 9.5f, true, Palette.Text, Palette.Card2);
            pill.Controls.Add(l);
            parent.Controls.Add(pill);
            return l;
        }
    }

    // rounded tile with a vector glyph, reusable on dashboard cards.
    public sealed class IconBox : Control
    {
        public string Glyph;
        public Color Tint;
        public bool Filled = true;

        public IconBox(string glyph, Color tint)
        {
            Glyph = glyph; Tint = tint;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Palette.Card;
            TabStop = false;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.Clear(BackColor);
            Rectangle r = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath p = Draw.Round(r, Math.Max(6, Math.Min(Width, Height) / 3)))
            {
                if (Filled)
                {
                    using (SolidBrush b = new SolidBrush(Palette.Alpha(Tint, 38))) g.FillPath(b, p);
                    using (Pen pen = new Pen(Palette.Alpha(Tint, 90))) g.DrawPath(pen, p);
                }
                else
                {
                    using (Pen pen = new Pen(Palette.Line)) g.DrawPath(pen, p);
                }
            }
            int pad = Math.Max(3, Math.Min(Width, Height) / 4);
            Glyphs.Draw(g, Glyph, new RectangleF(pad, pad, Width - pad * 2, Height - pad * 2), Tint);
        }
    }
}
