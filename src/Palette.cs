// language: C#, file: Palette.cs, target: Windows 10/11 (.NET Framework 4.8, csc)
// Colour palette + drawing helpers.
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Pulse
{
    public static class Palette
    {
        public static readonly Color Bg = Color.FromArgb(9, 12, 19);
        public static readonly Color Side = Color.FromArgb(12, 16, 25);
        public static readonly Color Card = Color.FromArgb(16, 21, 31);
        public static readonly Color Card2 = Color.FromArgb(22, 28, 41);
        public static readonly Color Line = Color.FromArgb(33, 42, 60);
        public static readonly Color Text = Color.FromArgb(234, 240, 250);
        public static readonly Color Sub = Color.FromArgb(128, 141, 163);
        public static readonly Color Accent = Color.FromArgb(122, 92, 255);
        public static readonly Color Accent2 = Color.FromArgb(58, 160, 255);
        public static readonly Color Green = Color.FromArgb(46, 214, 138);
        public static readonly Color Red = Color.FromArgb(255, 86, 96);
        public static readonly Color Dim = Color.FromArgb(38, 47, 65);
        public static readonly Color Teal = Color.FromArgb(48, 200, 190);
        public static readonly Color Orange = Color.FromArgb(255, 170, 70);
    }

    public static class Draw
    {
        public static GraphicsPath Round(Rectangle r, int rad)
        {
            GraphicsPath p = new GraphicsPath();
            int d = Math.Max(1, rad * 2);
            if (d > r.Width) d = Math.Max(1, r.Width);
            if (d > r.Height) d = Math.Max(1, r.Height);
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }

        public static void RoundControl(Control c, int rad)
        {
            c.Region = new Region(Round(new Rectangle(0, 0, c.Width, c.Height), rad));
        }

        public static Color Lighten(Color c, int d)
        {
            return Color.FromArgb(Clamp(c.R + d), Clamp(c.G + d), Clamp(c.B + d));
        }

        private static int Clamp(int v) { return v < 0 ? 0 : v > 255 ? 255 : v; }

        public static Label Label(string text, int x, int y, int w, int h, float size, bool bold, Color fore)
        {
            Label l = new Label();
            l.Text = text;
            l.SetBounds(x, y, w, h);
            l.Font = new Font("Segoe UI", size, bold ? FontStyle.Bold : FontStyle.Regular);
            l.ForeColor = fore;
            l.BackColor = Palette.Bg;
            l.AutoSize = false;
            l.TextAlign = ContentAlignment.MiddleLeft;
            return l;
        }

        public static Label LabelOn(string text, int x, int y, int w, int h, float size, bool bold, Color fore, Color back)
        {
            Label l = Label(text, x, y, w, h, size, bold, fore);
            l.BackColor = back;
            return l;
        }

        public static string Fmt(double v) { return v >= 100 ? v.ToString("0") : v.ToString("0.##"); }
    }
}
