// language: C#, file: OverlaysPage.cs, target: Windows 10/11 (.NET Framework 4.8, csc)
// Overlays page: per-item toggles, live preview, show-on-screen layered overlay.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Pulse
{
    public sealed partial class OverlaysPage : UserControl, IPage
    {
        private readonly MainForm host;
        private readonly Dictionary<string, PulseToggle> toggles = new Dictionary<string, PulseToggle>();
        private Panel preview;
        private FlatButton btnShow;
        private PulseToggle tglOnlyRoblox;
        private Label lblStatus;

        private static readonly string[][] Items = new string[][]
        {
            new string[] { "cps", "CPS", "Clicks per second" }, new string[] { "fps", "FPS", "Frame rate" },
            new string[] { "ping", "Ping", "Server latency" }, new string[] { "wasd", "WASD", "Movement keys" },
            new string[] { "mouse", "Mouse", "Mouse buttons" }, new string[] { "clock", "Clock", "Local time" },
        };

        public OverlaysPage(MainForm host)
        {
            this.host = host;
            BackColor = Palette.Bg;
            SetBounds(0, 0, 940, 900);
            Build();
        }

        private void Build()
        {
            Ui.Header(this, "Overlays", "Live stats on top of Roblox. Never takes clicks or focus.", 20, 10);
            lblStatus = Draw.Label("Flip a switch to place an overlay on screen.", 560, 24, 360, 22, 8f, false, Palette.Sub);
            lblStatus.TextAlign = ContentAlignment.MiddleRight;
            Controls.Add(lblStatus);

            CardPanel list = Ui.Card(this, 20, 68, 250, 396);
            Label lt = Draw.LabelOn("Your overlays", 16, 12, 200, 20, 10f, true, Palette.Text, Palette.Card);
            list.Controls.Add(lt);
            Label ls = Draw.LabelOn("pick one to edit", 16, 32, 200, 16, 7.5f, false, Palette.Sub, Palette.Card);
            list.Controls.Add(ls);
            for (int i = 0; i < Items.Length; i++)
            {
                string key = Items[i][0];
                int y = 60 + i * 52;
                Label n = Draw.LabelOn(Items[i][1], 16, y, 120, 20, 9.5f, true, Palette.Text, Palette.Card);
                list.Controls.Add(n);
                Label d = Draw.LabelOn(Items[i][2], 16, y + 20, 150, 16, 7.5f, false, Palette.Sub, Palette.Card);
                list.Controls.Add(d);
                PulseToggle t = Ui.Toggle(list, 192, y + 8, OverlayState.Enabled[key], null);
                string k = key;
                t.Changed += delegate { OverlayState.Enabled[k] = t.On; lblStatus.Text = "Overlays updated"; };
                toggles[key] = t;
            }

            // right side: display options
            CardPanel opts = Ui.Card(this, 286, 68, 634, 130);
            Label ot = Draw.LabelOn("Show them", 16, 12, 200, 20, 10f, true, Palette.Text, Palette.Card);
            opts.Controls.Add(ot);
            tglOnlyRoblox = Ui.Toggle(opts, 572, 14, host.OnlyRoblox, delegate
            {
                host.OnlyRoblox = tglOnlyRoblox.On;
                if (host.Overlay != null) host.Overlay.OnlyRoblox = host.OnlyRoblox;
            });
            Label od = Draw.LabelOn("Only while Roblox is in front (off = everywhere)", 16, 34, 520, 16, 8f, false, Palette.Sub, Palette.Card);
            opts.Controls.Add(od);
            btnShow = Ui.Button(opts, "Show on my screen", 16, 72, 170, 36, 9f, Palette.Accent, Color.White);
            btnShow.Click += delegate { ToggleLiveOverlay(); };
            Ui.Button(opts, "Reset layout", 196, 72, 120, 36, 9f, Palette.Card2, Palette.Text).Click += delegate { ResetLayout(); };
            Label note = Draw.LabelOn("Click-through layered window — games never lose focus. Drag items in the preview to place them.", 330, 76, 300, 32, 7.5f, false, Palette.Sub, Palette.Card);
            opts.Controls.Add(note);

            CardPanel pv = Ui.Card(this, 286, 210, 634, 360);
            Label pt = Draw.LabelOn("Layout  ·  screen preview", 16, 12, 300, 20, 10f, true, Palette.Text, Palette.Card);
            pv.Controls.Add(pt);
            preview = new Panel();
            preview.SetBounds(16, 40, 602, 300);
            preview.BackColor = Color.FromArgb(13, 17, 27);
            preview.Paint += delegate(object s, PaintEventArgs e)
            {
                using (SolidBrush b = new SolidBrush(Color.FromArgb(24, 34, 54))) e.Graphics.FillRectangle(b, 0, 0, 602, 22);
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                e.Graphics.ScaleTransform(0.64f, 0.64f);
                OverlayState.Render(e.Graphics, 0, 0, host.UptimeSecs, true);
            };
            preview.MouseDown += PreviewMouseDown;
            preview.MouseMove += PreviewMouseMove;
            preview.MouseUp += delegate { dragKey = null; };
            pv.Controls.Add(preview);
        }

        private string dragKey;
        private Point dragOffset;

        private void PreviewMouseDown(object sender, MouseEventArgs e)
        {
            Point p = new Point((int)(e.X / 0.64f), (int)(e.Y / 0.64f));
            foreach (string k in OverlayState.Keys)
            {
                if (!OverlayState.Enabled[k]) continue;
                Point ip = OverlayState.Pos[k];
                Size sz = OverlayState.ItemSize(k);
                Rectangle r = new Rectangle(ip.X, ip.Y, sz.Width, sz.Height);
                if (r.Contains(p)) { dragKey = k; dragOffset = new Point(p.X - ip.X, p.Y - ip.Y); break; }
            }
        }

        private void PreviewMouseMove(object sender, MouseEventArgs e)
        {
            if (dragKey == null) return;
            Point p = new Point((int)(e.X / 0.64f), (int)(e.Y / 0.64f));
            OverlayState.Pos[dragKey] = new Point(p.X - dragOffset.X, p.Y - dragOffset.Y);
        }

        private void ResetLayout()
        {
            OverlayState.Pos["cps"] = new Point(24, 24);
            OverlayState.Pos["fps"] = new Point(160, 24);
            OverlayState.Pos["ping"] = new Point(296, 24);
            OverlayState.Pos["wasd"] = new Point(432, 24);
            OverlayState.Pos["mouse"] = new Point(568, 24);
            OverlayState.Pos["clock"] = new Point(704, 24);
            lblStatus.Text = "Layout reset to the top row";
        }

        private void ToggleLiveOverlay()
        {
            OverlayState.OverlayVisible = !OverlayState.OverlayVisible;
            btnShow.Text = OverlayState.OverlayVisible ? "Hide on my screen" : "Show on my screen";
            if (host.Overlay != null)
            {
                host.Overlay.OnlyRoblox = host.OnlyRoblox;
                host.Overlay.Visible = OverlayState.OverlayVisible;
            }
            lblStatus.Text = OverlayState.OverlayVisible ? "Overlay live — top right of the screen" : "Overlay hidden";
        }
    }
}
