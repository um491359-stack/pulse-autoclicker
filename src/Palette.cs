// language: C#, file: Palette.cs, target: Windows 10/11 (.NET Framework 4.8, csc)
// v3 theme: deep-space palette, gradient helpers, typography helpers.
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Pulse
{
    public static class Palette
    {
        // surfaces
        public static readonly Color Bg = Color.FromArgb(6, 9, 16);
        public static readonly Color Side = Color.FromArgb(9, 13, 22);
        public static readonly Color Card = Color.FromArgb(15, 21, 34);
        public static readonly Color Card2 = Color.FromArgb(22, 30, 47);
        public static readonly Color Card3 = Color.FromArgb(30, 40, 62);
        public static readonly Color Line = Color.FromArgb(36, 47, 72);
        public static readonly Color Dim = Color.FromArgb(44, 56, 84);
        // text
        public static readonly Color Text = Color.FromArgb(236, 242, 255);
        public static readonly Color Sub = Color.FromArgb(140, 154, 180);
        public static readonly Color Faint = Color.FromArgb(92, 106, 133);
        // brand
        public static readonly Color Accent = Color.FromArgb(124, 92, 255);
        public static readonly Color Accent2 = Color.FromArgb(56, 189, 255);
        public static readonly Color AccentHot = Color.FromArgb(164, 128, 255);
        public static readonly Color Green = Color.FromArgb(52, 211, 153);
        public static readonly Color Red = Color.FromArgb(255, 92, 122);
        public static readonly Color Orange = Color.FromArgb(251, 146, 60);
        public static readonly Color Teal = Color.FromArgb(45, 212, 191);
        public static readonly Color Gold = Color.FromArgb(251, 191, 36);

        public static Color Alpha(Color c, int a) { return Color.FromArgb(Math.Max(0, Math.Min(255, a)), c.R, c.G, c.B); }
        public static Color Mix(Color a, Color b, double t)
        {
            t = Math.Max(0, Math.Min(1, t));
            return Color.FromArgb(
                (int)(a.R + (b.R - a.R) * t),
                (int)(a.G + (b.G - a.G) * t),
                (int)(a.B + (b.B - a.B) * t));
        }
        public static LinearGradientBrush AccentBrush(Rectangle r, float angle)
        {
            LinearGradientBrush b = new LinearGradientBrush(r, Accent, Accent2, angle);
            ColorBlend cb = new ColorBlend(3);
            cb.Colors = new Color[] { Accent, AccentHot, Accent2 };
            cb.Positions = new float[] { 0f, 0.48f, 1f };
            b.InterpolationColors = cb;
            return b;
        }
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

        public static Font UiFont(float size, bool bold)
        {
            return new Font("Segoe UI", size, bold ? FontStyle.Bold : FontStyle.Regular, GraphicsUnit.Point);
        }

        public static Label Label(string text, int x, int y, int w, int h, float size, bool bold, Color fore)
        {
            Label l = new Label();
            l.Text = text;
            l.SetBounds(x, y, w, h);
            l.Font = new Font("Segoe UI", size, bold ? FontStyle.Bold : FontStyle.Regular);
            l.ForeColor = fore;
            l.BackColor = Color.Transparent;
            l.AutoSize = false;
            l.TextAlign = ContentAlignment.MiddleLeft;
            return l;
        }

        public static Label LabelOn(string text, int x, int y, int w, int h, float size, bool bold, Color fore, Color back)
        {
            Label l = Label(text, x, y, w, h, size, bold, fore);
            l.BackColor = Color.Transparent;
            return l;
        }

        public static string Fmt(double v) { return v >= 100 ? v.ToString("0") : v.ToString("0.##"); }

        public static void GradientText(Graphics g, string text, Font f, RectangleF rect, StringAlignment align)
        {
            using (LinearGradientBrush b = Palette.AccentBrush(Rectangle.Round(rect), 0f))
            using (StringFormat sf = new StringFormat())
            {
                sf.Alignment = align;
                sf.LineAlignment = StringAlignment.Center;
                g.DrawString(text, f, b, rect, sf);
            }
        }
    }
}
