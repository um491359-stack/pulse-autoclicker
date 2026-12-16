// language: C#, file: Shell.cs, target: Windows 10/11 (.NET Framework 4.8, csc)
// Main window: borderless frame, sidebar nav, page host, shared services + tick.
using System;
using System.Collections.Generic;
using System.Drawing;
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

        private readonly Dictionary<string, UserControl> pages = new Dictionary<string, UserControl>();
        private readonly Dictionary<string, FlatButton> nav = new Dictionary<string, FlatButton>();
        private readonly Panel content;
        private readonly System.Windows.Forms.Timer ui;
        private Label lblSideState, lblSideClicks, lblTopState;
        private FlatButton lastNav;
        private int ticks;
        private string lastStartText = "";

        public MainForm()
        {
            AppPaths.Ensure();
            Tweaks = TweakList.All();
            foreach (TweakDef t in Tweaks) TweakById[t.Id] = t;
            Rec.StartThread();
            GlobalInput.Start();
            KitEngine.Start();

            Text = "Pulse Autoclicker";
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(1140, 748);
            BackColor = Palette.Bg;
            DoubleBuffered = true;

            // top bar
            Panel top = new Panel();
            top.SetBounds(200, 0, 940, 40);
            top.BackColor = Palette.Bg;
            top.MouseDown += DragWindow;
            Controls.Add(top);
            lblTopState = Draw.Label("IDLE", 20, 8, 200, 24, 8.5f, true, Palette.Sub);
            lblTopState.BackColor = Palette.Bg;
            top.Controls.Add(lblTopState);

            FlatButton min = new FlatButton(); min.Text = "–"; min.SetBounds(850, 7, 26, 26);
            min.Style(Palette.Bg, Palette.Sub, 11f, true);
            min.Click += delegate { WindowState = FormWindowState.Minimized; };
            top.Controls.Add(min);
            FlatButton close = new FlatButton(); close.Text = "×"; close.SetBounds(884, 7, 26, 26);
            close.Style(Palette.Bg, Palette.Sub, 13f, true);
            close.Click += delegate { Close(); };
            top.Controls.Add(close);

            content = new Panel();
            content.SetBounds(200, 40, 940, 708);
            content.BackColor = Palette.Bg;
            content.AutoScroll = true;
            Controls.Add(content);

            BuildSidebar();

            ui = new System.Windows.Forms.Timer();
            ui.Interval = 40;
            ui.Tick += delegate { TickAll(); };
            ui.Start();

            GlobalInput.HotkeyPressed += OnGlobalHotkey;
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
    }
}
