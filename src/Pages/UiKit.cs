// language: C#, file: UiKit.cs, target: Windows 10/11 (.NET Framework 4.8, csc)
// v3 UI kit: segmented control + reusable card/header builders.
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
            int iw = (w - 4) / 2;
            for (int i = 0; i < 2; i++)
            {
                FlatButton btn = new FlatButton();
                btn.Text = i == 0 ? a : b;
                btn.SetBounds(2 + i * iw, 2, iw, h - 4);
                btn.Style(Palette.Card2, Palette.Sub, 9f, true);
                btn.Radius = 8;
                int idx = i;
                btn.Click += delegate { SetIndex(idx, true); };
                Controls.Add(btn);
                items[i] = btn;
            }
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
                if (i == index)
                {
                    items[i].UseAccent(Color.White, 9f, true);
                }
                else
                {
                    items[i].Style(Palette.Card2, Palette.Sub, 9f, true);
                    items[i].Radius = 8;
                }
                items[i].Invalidate();
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath p = Draw.Round(new Rectangle(0, 0, Width - 1, Height - 1), 10))
            {
                using (SolidBrush b = new SolidBrush(Palette.Card)) g.FillPath(b, p);
                using (Pen pen = new Pen(Palette.Line)) g.DrawPath(pen, p);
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
            if (fill == Palette.Accent)
            {
                b.SetGradient(Palette.Accent, Palette.Accent2, fore, size, true);
            }
            else if (fill == Palette.Red)
            {
                b.SetGradient(Color.FromArgb(230, 76, 104), Palette.Red, fore, size, true);
            }
            else
            {
                b.Style(fill, fore, size, true);
            }
            b.Radius = 9;
            parent.Controls.Add(b);
            return b;
        }

        public static PulseToggle Toggle(Control parent, int x, int y, bool on, EventHandler changed)
        {
            PulseToggle t = new PulseToggle();
            t.SetBounds(x, y, 44, 24);
            t.On = on;
            if (changed != null) t.Changed += changed;
            parent.Controls.Add(t);
            return t;
        }

        public static Label Section(Control parent, string text, int x, int y, int w)
        {
            Label l = Draw.Label(text.ToUpperInvariant(), x, y, w, 20, 7.5f, true, Palette.Faint);
            parent.Controls.Add(l);
            return l;
        }

        public static Label Header(Control parent, string title, string subtitle, int x, int y)
        {
            Panel bar = new Panel();
            bar.SetBounds(x - 12, y + 7, 4, 24);
            bar.BackColor = Palette.Accent;
            bar.Paint += delegate(object s, PaintEventArgs e)
            {
                using (LinearGradientBrush b = new LinearGradientBrush(new Rectangle(0, 0, 4, 24), Palette.Accent, Palette.Accent2, 90f))
                    e.Graphics.FillRectangle(b, 0, 0, 4, 24);
            };
            parent.Controls.Add(bar);
            Label l = Draw.Label(title, x, y, 700, 38, 21f, true, Palette.Text);
            parent.Controls.Add(l);
            Label sub = Draw.Label(subtitle, x, y + 36, 760, 18, 9f, false, Palette.Sub);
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
            l.ForeColor = fore;
            Draw.RoundControl(l, 13);
            parent.Controls.Add(l);
            return l;
        }
    }
}
