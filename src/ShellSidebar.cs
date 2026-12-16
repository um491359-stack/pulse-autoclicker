// language: C#, file: ShellSidebar.cs, target: Windows 10/11 (.NET Framework 4.8, csc)
// MainForm partial: sidebar build + page switching.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Pulse
{
    public sealed partial class MainForm
    {
        public static readonly string[][] NavItems = new string[][]
        {
            new string[] { "dashboard", "Dashboard" }, new string[] { "combat", "Combat" },
            new string[] { "gaming", "Gaming" }, new string[] { "utility", "Utility" },
            new string[] { "mods", "Mods" }, new string[] { "overlays", "Overlays" },
            new string[] { "record", "Record" }, new string[] { "music", "Music" },
            new string[] { "macros", "Macros" }, new string[] { "tweaks", "Tweaks" },
            new string[] { "settings", "Settings" },
        };

        private void BuildSidebar()
        {
            Panel side = new Panel();
            side.SetBounds(0, 0, 200, 748);
            side.BackColor = Palette.Side;
            side.Paint += delegate(object s, PaintEventArgs e)
            {
                using (Pen p = new Pen(Palette.Line)) e.Graphics.DrawLine(p, 199, 0, 199, 748);
            };
            Controls.Add(side);

            Panel logo = new Panel();
            logo.SetBounds(16, 14, 26, 26);
            logo.BackColor = Palette.Side;
            logo.Paint += delegate(object s, PaintEventArgs e)
            {
                Graphics g = e.Graphics;
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                using (SolidBrush b = new SolidBrush(Palette.Accent)) g.FillEllipse(b, 0, 0, 25, 25);
                using (SolidBrush w = new SolidBrush(Color.White))
                using (Font f = new Font("Segoe UI", 10f, FontStyle.Bold))
                {
                    StringFormat sf = new StringFormat();
                    sf.Alignment = StringAlignment.Center;
                    sf.LineAlignment = StringAlignment.Center;
                    g.DrawString("P", f, w, new RectangleF(0, 0, 26, 26), sf);
                }
            };
            side.Controls.Add(logo);
            side.Controls.Add(Draw.LabelOn("Pulse", 50, 12, 120, 20, 11f, true, Palette.Text, Palette.Side));
            side.Controls.Add(Draw.LabelOn("AUTOCLICKER + TOOLKIT", 50, 29, 150, 14, 6.5f, true, Palette.Sub, Palette.Side));

            int y = 56;
            for (int i = 0; i < NavItems.Length; i++)
            {
                string id = NavItems[i][0], label = NavItems[i][1];
                FlatButton b = new FlatButton();
                b.Text = "   " + label;
                b.TextAlign = ContentAlignment.MiddleLeft;
                b.SetBounds(10, y, 180, 36);
                b.Style(Palette.Side, Palette.Sub, 9.5f, false);
                b.FlatAppearance.MouseOverBackColor = Palette.Card2;
                b.FlatAppearance.MouseDownBackColor = Palette.Card2;
                Draw.RoundControl(b, 8);
                string pid = id;
                b.Click += delegate { ShowPage(pid); };
                side.Controls.Add(b);
                nav[id] = b;
                y += 39;
            }

            lblSideState = Draw.LabelOn("IDLE", 16, 700, 80, 18, 8.5f, true, Palette.Sub, Palette.Side);
            side.Controls.Add(lblSideState);
            lblSideClicks = Draw.LabelOn("0 clicks", 16, 718, 160, 16, 8f, false, Palette.Sub, Palette.Side);
            side.Controls.Add(lblSideClicks);
            Panel dot = new Panel();
            dot.SetBounds(170, 706, 10, 10);
            dot.BackColor = Palette.Green;
            Draw.RoundControl(dot, 5);
            side.Controls.Add(dot);
        }

        public void AddPage(string id, UserControl page)
        {
            page.Dock = DockStyle.None;
            page.SetBounds(0, 0, content.Width, content.Height);
            page.BackColor = Palette.Bg;
            page.Visible = false;
            content.Controls.Add(page);
            pages[id] = page;
        }

        public void ShowPage(string id)
        {
            if (!pages.ContainsKey(id))
            {
                UserControl made = PagesFactory.Create(this, id);
                if (made == null) return;
                AddPage(id, made);
            }
            foreach (KeyValuePair<string, UserControl> kv in pages) kv.Value.Visible = kv.Key == id;
            ActivePage = id;
            foreach (KeyValuePair<string, FlatButton> kv in nav)
            {
                bool on = kv.Key == id;
                if (on) kv.Value.Style(Palette.Card2, Palette.Text, 9.5f, true);
                else kv.Value.Style(Palette.Side, Palette.Sub, 9.5f, false);
                kv.Value.FlatAppearance.MouseOverBackColor = Palette.Card2;
                kv.Value.FlatAppearance.MouseDownBackColor = Palette.Card2;
            }
            pages[id].BringToFront();
        }

        private void DragWindow(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Native.ReleaseCapture();
                Native.SendMessage(Handle, Native.WM_NCLBUTTONDOWN, Native.HT_CAPTION, 0);
            }
        }
    }
}
