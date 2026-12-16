// language: C#, file: UiKit.cs, target: Windows 10/11 (.NET Framework 4.8, csc)
// Segmented control + reusable row/card builders for the pages.
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Pulse
{
    public sealed class Segmented : Panel
    {
        private readonly FlatButton[] items = new FlatButton[2];
        private int index;
        public event EventHandler Changed;
        public int Index { get { return index; } }

        public Segmented(string a, string b, int w, int h)
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Palette.Card2;
            Size = new Size(w, h);
            int iw = (w - 2) / 2;
            for (int i = 0; i < 2; i++)
            {
                FlatButton btn = new FlatButton();
                btn.Text = i == 0 ? a : b;
                btn.SetBounds(1 + i * iw, 1, iw - (i == 0 ? 1 : 0), h - 2);
                btn.Style(Palette.Card2, Palette.Sub, 9f, true);
                int idx = i;
                btn.Click += delegate { SetIndex(idx, true); };
                Controls.Add(btn);
                items[i] = btn;
            }
            Draw.RoundControl(this, 8);
            Paint += delegate(object s, PaintEventArgs e)
            {
                using (Pen p = new Pen(Palette.Line)) e.Graphics.DrawRectangle(p, 0, 0, Width - 1, Height - 1);
            };
            index = 0;
            RefreshStyles();
        }

        public void SetIndex(int i, bool fire)
        {
            if (i != 0 && i != 1) return;
            bool changed = index != i;
            index = i;
            RefreshStyles();
            if (fire && changed && Changed != null) Changed(this, EventArgs.Empty);
        }

        private void RefreshStyles()
        {
            for (int i = 0; i < 2; i++)
            {
                if (i == index) items[i].Style(Palette.Accent, Color.White, 9f, true);
                else items[i].Style(Palette.Card2, Palette.Sub, 9f, true);
                items[i].Invalidate();
            }
        }
    }

    public static class Ui
    {
        public static CardPanel Card(Control parent, int x, int y, int w, int h)
        {
            CardPanel c = new CardPanel();
            c.SetBounds(x, y, w, h);
            parent.Controls.Add(c);
            return c;
        }

        public static FlatButton Button(Control parent, string text, int x, int y, int w, int h, float size, Color fill, Color fore)
        {
            FlatButton b = new FlatButton();
            b.Text = text;
            b.SetBounds(x, y, w, h);
            b.Style(fill, fore, size, true);
            Draw.RoundControl(b, 8);
            parent.Controls.Add(b);
            return b;
        }

        public static PulseToggle Toggle(Control parent, int x, int y, bool on, EventHandler changed)
        {
            PulseToggle t = new PulseToggle();
            t.SetBounds(x, y, 42, 24);
            t.On = on;
            if (changed != null) t.Changed += changed;
            parent.Controls.Add(t);
            return t;
        }

        public static Label Section(Control parent, string text, int x, int y, int w)
        {
            Label l = Draw.Label(text, x, y, w, 20, 8f, true, Palette.Sub);
            parent.Controls.Add(l);
            return l;
        }

        public static Label Header(Control parent, string title, string subtitle, int x, int y)
        {
            Label l = Draw.Label(title, x, y, 600, 34, 18f, true, Palette.Text);
            parent.Controls.Add(l);
            Label sub = Draw.Label(subtitle, x, y + 32, 700, 18, 9f, false, Palette.Sub);
            parent.Controls.Add(sub);
            return l;
        }

        // one settings row: name + desc left, control pinned right. Returns row height used.
        public static int Row(Control parent, int x, int y, int w, string name, string desc, Control control, bool adminFlag)
        {
            int descLines = 1;
            if (desc != null && desc.Length > 64) descLines = 2;
            int h = 34 + (descLines * 16) + 8;
            Label n = Draw.Label(name + (adminFlag ? "  (admin)" : ""), x, y, w - 70, 22, 9.5f, true, Palette.Text);
            parent.Controls.Add(n);
            if (desc != null)
            {
                Label d = Draw.Label(desc.Replace("\n", " "), x, y + 22, w - 80, descLines * 16, 8f, false, Palette.Sub);
                parent.Controls.Add(d);
            }
            if (control != null)
            {
                control.Left = x + w - control.Width;
                control.Top = y + (h - control.Height) / 2 - 4;
                parent.Controls.Add(control);
            }
            return h;
        }

        public static Label StatusChip(Control parent, string text, int x, int y, Color fore, Color back)
        {
            Label l = Draw.LabelOn(text, x, y, 150, 26, 8.5f, true, fore, back);
            l.TextAlign = ContentAlignment.MiddleCenter;
            l.BackColor = back;
            parent.Controls.Add(l);
            return l;
        }
    }
}
