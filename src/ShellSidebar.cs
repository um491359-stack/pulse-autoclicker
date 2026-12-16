// language: C#, file: ShellSidebar.cs, target: Windows 10/11 (.NET Framework 4.8, csc)
// v3 MainForm partial: sidebar (logo panel, vector-nav, status footer) + page switching.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Pulse
{
    public sealed class BrandPanel : Control
    {
        public BrandPanel()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Palette.Side;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Palette.Side);
            // logo: rounded gradient square with a pulse/heartbeat stroke
            Rectangle lr = new Rectangle(18, 18, 34, 34);
            using (GraphicsPath lp = Draw.Round(lr, 11))
            {
                using (LinearGradientBrush b = Palette.AccentBrush(lr, 45f)) g.FillPath(b, lp);
                using (Pen hp = new Pen(Color.FromArgb(40, 255, 255, 255), 1f)) g.DrawPath(hp, lp);
            }
            using (Pen p = new Pen(Color.White, 2.1f))
            {
                p.StartCap = LineCap.Round; p.EndCap = LineCap.Round; p.LineJoin = LineJoin.Round;
                g.DrawLines(p, new PointF[]
                {
                    new PointF(24, 36), new PointF(29, 36), new PointF(32, 27),
                    new PointF(36, 43), new PointF(39, 32), new PointF(42, 36), new PointF(46, 36)
                });
            }
            using (Font f = new Font("Segoe UI", 14.5f, FontStyle.Bold))
                g.DrawString("Pulse", f, new SolidBrush(Palette.Text), 60, 16);
            using (Font f2 = new Font("Segoe UI", 6.6f, FontStyle.Bold))
            {
                using (SolidBrush sb = new SolidBrush(Palette.Sub))
                    g.DrawString("AUTOCLICKER + TOOLKIT", f2, sb, 61, 41);
            }
        }
    }

    public sealed partial class MainForm
    {
        public static readonly string[][] NavItems = new string[][]
        {
            new string[] { "dashboard", "Dashboard", "dashboard" },
            new string[] { "combat", "Combat", "combat" },
            new string[] { "gaming", "Gaming", "gaming" },
            new string[] { "utility", "Utility", "utility" },
            new string[] { "mods", "Mods", "mods" },
            new string[] { "overlays", "Overlays", "overlays" },
            new string[] { "record", "Record", "record" },
            new string[] { "music", "Music", "music" },
            new string[] { "macros", "Macros", "macros" },
            new string[] { "tweaks", "Tweaks", "tweaks" },
            new string[] { "settings", "Settings", "settings" },
        };

        private readonly Dictionary<string, NavButton> nav = new Dictionary<string, NavButton>();
        private Panel navHost, footPanel;
        private Label lblFootPulse;

        [DllImport("user32.dll")]
        private static extern int SendMessage(IntPtr hWnd, int msg, int wParam, int lParam);

        private void BuildSidebar()
        {
            side.Paint += delegate(object s, PaintEventArgs e)
            {
                using (Pen p = new Pen(Palette.Line)) e.Graphics.DrawLine(p, side.Width - 1, 0, side.Width - 1, side.Height);
            };

            brand = new BrandPanel();
            brand.SetBounds(0, 0, SideW, 72);
            side.Controls.Add(brand);

            navHost = new Panel();
            navHost.BackColor = Palette.Side;
            navHost.SetBounds(0, 74, SideW, 490);
            side.Controls.Add(navHost);

            int y = 6;
            for (int i = 0; i < NavItems.Length; i++)
            {
                string id = NavItems[i][0], label = NavItems[i][1], icon = NavItems[i][2];
                NavButton b = new NavButton(icon, label);
                b.SetBounds(14, y, SideW - 28, 38);
                string pid = id;
                b.Click += delegate { ShowPage(pid); };
                navHost.Controls.Add(b);
                nav[id] = b;
                y += 41;
            }

            // divider above settings
            Panel sep = new Panel();
            sep.BackColor = Palette.Line;
            sep.SetBounds(22, 74 + 9 * 41 + 4, SideW - 44, 1);
            side.Controls.Add(sep);

            footPanel = new Panel();
            footPanel.BackColor = Palette.Side;
            Panel fpCard = new Panel();
            fpCard.SetBounds(12, 8, SideW - 24, 62);
            fpCard.BackColor = Palette.Card;
            Draw.RoundControl(fpCard, 12);
            fpCard.Paint += delegate(object s, PaintEventArgs e)
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (GraphicsPath p = Draw.Round(new Rectangle(0, 0, fpCard.Width - 1, fpCard.Height - 1), 12))
                {
                    using (Pen pen = new Pen(Palette.Line)) e.Graphics.DrawPath(pen, p);
                }
                using (SolidBrush b = new SolidBrush(Palette.Green)) e.Graphics.FillEllipse(b, 13, 18, 8, 8);
            };
            szDot = new Label();
            footPanel.Controls.Add(fpCard);
            lblSideState = Draw.LabelOn("IDLE", 28, 12, SideW - 70, 18, 8.5f, true, Palette.Green, Palette.Card);
            lblSideState.BackColor = Palette.Card;
            fpCard.Controls.Add(lblSideState);
            lblSideClicks = Draw.LabelOn("0 clicks  ·  0.0 cps", 13, 34, SideW - 54, 16, 7.6f, false, Palette.Sub, Palette.Card);
            lblSideClicks.BackColor = Palette.Card;
            fpCard.Controls.Add(lblSideClicks);
            side.Controls.Add(footPanel);

            lblFootPulse = Draw.Label("v3.0  ·  Roblox-ready", 20, 0, 180, 18, 7f, false, Palette.Faint);
            lblFootPulse.BackColor = Palette.Side;
            side.Controls.Add(lblFootPulse);
        }

        private Label szDot;

        private void LayoutSidebar(int h)
        {
            if (side == null) return;
            int fh = 116;
            footPanel.SetBounds(0, Math.Max(560, h - fh), SideW, 88);
            lblFootPulse.SetBounds(20, Math.Max(560, h - fh) + 90, SideW - 10, 18);
        }

        private void BuildFooter() { }

        private void DragWindow()
        {
            try
            {
                ReleaseCapture();
                SendMessage(Handle, 0xA1, (IntPtr)0x2, IntPtr.Zero);
            }
            catch { }
        }

        public UserControl AddPage(string id, UserControl page)
        {
            page.Visible = false;
            page.Dock = DockStyle.None;
            content.Controls.Add(page);
            pages[id] = page;
            return page;
        }

        private void FitPage(UserControl target)
        {
            int w = Math.Max(940, content.ClientSize.Width - (content.VerticalScroll.Visible ? SystemInformation.VerticalScrollBarWidth : 0));
            target.Bounds = new Rectangle(0, 0, w, target.Height);
        }

        public void ShowPage(string id)
        {
            UserControl target;
            if (!pages.TryGetValue(id, out target))
            {
                target = PagesFactory.Create(this, id);
                if (target == null) return;
                AddPage(id, target);
            }
            ActivePage = id;
            foreach (KeyValuePair<string, UserControl> kv in pages) kv.Value.Visible = kv.Key == id;
            FitPage(target);
            content.AutoScrollPosition = new Point(0, 0);
            target.Invalidate(true);
            foreach (KeyValuePair<string, NavButton> kv in nav) kv.Value.SetActive(kv.Key == id);
        }
    }
}
