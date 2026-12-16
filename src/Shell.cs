// language: C#, file: Shell.cs, target: Windows 10/11 (.NET Framework 4.8, csc)
// v3 main window: borderless resizable frame, sidebar + top bar + scrolling page host.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Pulse
{
    public interface IPage { void Tick(); }

    public sealed partial class MainForm : Form
    {
        public new readonly ClickController Click = new ClickController();
        public readonly Recorder Rec = new Recorder();
        public readonly List<TweakDef> Tweaks;
        public readonly Dictionary<string, TweakDef> TweakById = new Dictionary<string, TweakDef>();
        public OverlayForm Overlay;
        public volatile bool OnlyRoblox = true;
        public volatile int RefreshHz = 60;
        public volatile string ActivePage = "dashboard";
        public int UptimeSecs;
        public const int SideW = 214, TopH = 44;

        private readonly Dictionary<string, UserControl> pages = new Dictionary<string, UserControl>();
        private readonly Panel content;
        private Panel top, side;
        private BrandPanel brand;
        private CaptionButton capMin, capMax, capClose;
        private System.Windows.Forms.Timer ui;
        private Label lblSideState, lblSideClicks, lblTopState;
        private int ticks;
        private bool maxed;
        private Rectangle restoreBounds;
        private bool dwmRounded;

        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int val, int size);
        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr h, int msg, IntPtr w, IntPtr l);
        [DllImport("user32.dll")]
        private static extern bool ReleaseCapture();

        public MainForm()
        {
            AppPaths.Ensure();
            Tweaks = TweakList.All();
            foreach (TweakDef t in Tweaks) TweakById[t.Id] = t;
            Click.Engine.Begin();
            Rec.StartThread();
            GlobalInput.Start();
            KitEngine.Start();

            Text = "Pulse Autoclicker";
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(1180, 720);
            MinimumSize = new Size(1000, 620);
            BackColor = Palette.Bg;
            DoubleBuffered = true;
            KeyPreview = true;

            // top bar
            top = new Panel();
            top.BackColor = Palette.Bg;
            top.MouseDown += delegate(object s, MouseEventArgs e) { if (e.Button == MouseButtons.Left) DragWindow(); };
            top.MouseDoubleClick += delegate { ToggleMax(); };
            top.Paint += delegate(object s, PaintEventArgs e)
            {
                using (Pen p = new Pen(Palette.Line)) e.Graphics.DrawLine(p, 0, top.Height - 1, top.Width, top.Height - 1);
            };
            Controls.Add(top);
            lblTopState = Draw.Label("IDLE", 24, 11, 520, 22, 8.5f, true, Palette.Sub);
            lblTopState.BackColor = Palette.Bg;
            top.Controls.Add(lblTopState);
            lblTopState.MouseDown += delegate(object s2, MouseEventArgs e2) { if (e2.Button == MouseButtons.Left) DragWindow(); };
            lblTopState.MouseDoubleClick += delegate { ToggleMax(); };
            capMin = new CaptionButton(0); capMin.Click += delegate { WindowState = FormWindowState.Minimized; };
            capMax = new CaptionButton(1); capMax.Click += delegate { ToggleMax(); };
            capClose = new CaptionButton(2); capClose.Click += delegate { Close(); };
            top.Controls.Add(capMin); top.Controls.Add(capMax); top.Controls.Add(capClose);

            content = new Panel();
            content.BackColor = Palette.Bg;
            content.AutoScroll = true;
            Controls.Add(content);

            side = new Panel();
            side.BackColor = Palette.Side;
            Controls.Add(side);
            BuildSidebar();
            BuildFooter();

            ui = new System.Windows.Forms.Timer();
            ui.Interval = 30;
            ui.Tick += delegate { TickAll(); };
            ui.Start();

            GlobalInput.HotkeyPressed += OnGlobalHotkey;
            Load += delegate { LayoutShell(); ApplyRounded(); };
            Resize += delegate { LayoutShell(); };
            FormClosing += delegate
            {
                ui.Stop();
                Click.Engine.Stop();
                Rec.StopThread();
                Rec.SetRing(false, 30);
                Rec.StopRecording();
                GlobalInput.Stop();
                KitEngine.Stop();
                GammaService.Restore();
                if (Overlay != null) Overlay.Close();
                SaveSettings();
            };

            PagesFactory.Build(this);
            ShowPage("dashboard");
        }

        private void ApplyRounded()
        {
            try
            {
                int pref = 2; // DWMWCP_ROUND
                int hr = DwmSetWindowAttribute(Handle, 33, ref pref, 4);
                dwmRounded = hr == 0;
            }
            catch { dwmRounded = false; }
            if (!dwmRounded) RoundRegion();
        }

        private void RoundRegion()
        {
            if (maxed || WindowState == FormWindowState.Maximized) { Region = null; return; }
            using (GraphicsPath p = Draw.Round(new Rectangle(0, 0, Width, Height), 12))
                Region = new Region(p);
        }

        private void LayoutShell()
        {
            if (top == null) return;
            int w = ClientSize.Width, h = ClientSize.Height;
            side.SetBounds(0, 0, SideW, h);
            top.SetBounds(SideW, 0, Math.Max(10, w - SideW), TopH);
            content.SetBounds(SideW, TopH, Math.Max(10, w - SideW), Math.Max(10, h - TopH));
            capClose.SetBounds(top.Width - 42, 8, 32, 28);
            capMax.SetBounds(top.Width - 78, 8, 32, 28);
            capMin.SetBounds(top.Width - 114, 8, 32, 28);
            LayoutSidebar(h);
            UserControl active;
            if (pages.TryGetValue(ActivePage, out active)) FitPage(active);
            if (nav != null) foreach (KeyValuePair<string, NavButton> kv in nav)
            {
                if (kv.Value.Parent != null && kv.Value.Parent.Width != SideW - 28) kv.Value.Width = SideW - 28;
            }
        }

        private void ToggleMax()
        {
            if (!maxed)
            {
                restoreBounds = Bounds;
                maxed = true;
                Bounds = Screen.FromControl(this).WorkingArea;
                capMax.Kind = 1;
            }
            else
            {
                maxed = false;
                Bounds = restoreBounds;
                capMax.Kind = 1;
            }
            capMax.Invalidate();
            RoundRegion();
            LayoutShell();
        }

        protected override void OnHandleCreated(EventArgs e) { base.OnHandleCreated(e); }

        private const int WM_NCHITTEST = 0x84;
        protected override void WndProc(ref Message m)
        {
            if (m.Msg == WM_NCHITTEST && !maxed && WindowState != FormWindowState.Maximized)
            {
                long v = m.LParam.ToInt64();
                int sx = (short)(v & 0xFFFF);
                int sy = (short)((v >> 16) & 0xFFFF);
                Point p = PointToClient(new Point(sx, sy));
                int b = 7;
                bool left = p.X <= b, right = p.X >= ClientSize.Width - b;
                bool top = p.Y <= b, bot = p.Y >= ClientSize.Height - b;
                if (left && top) { m.Result = (IntPtr)13; return; }
                if (right && top) { m.Result = (IntPtr)14; return; }
                if (left && bot) { m.Result = (IntPtr)16; return; }
                if (right && bot) { m.Result = (IntPtr)17; return; }
                if (left) { m.Result = (IntPtr)10; return; }
                if (right) { m.Result = (IntPtr)11; return; }
                if (top) { m.Result = (IntPtr)12; return; }
                if (bot) { m.Result = (IntPtr)15; return; }
            }
            base.WndProc(ref m);
        }
    }
}
