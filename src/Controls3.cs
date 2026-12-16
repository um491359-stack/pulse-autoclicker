// language: C#, file: Controls3.cs, target: Windows 10/11 (.NET Framework 4.8, csc)
// v3 vector icon set, sidebar nav button, caption buttons.
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Pulse
{
    public static class Glyphs
    {
        public static void Draw(Graphics g, string id, RectangleF r, Color c)
        {
            GraphicsState st = g.Save();
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TranslateTransform(r.X, r.Y);
            g.ScaleTransform(r.Width / 24f, r.Height / 24f);
            using (Pen p = new Pen(c, 1.9f))
            {
                p.StartCap = LineCap.Round; p.EndCap = LineCap.Round; p.LineJoin = LineJoin.Round;
                using (Pen thin = new Pen(c, 1.6f)) { thin.StartCap = LineCap.Round; thin.EndCap = LineCap.Round; thin.LineJoin = LineJoin.Round;
                switch (id)
                {
                    case "dashboard":
                        R(g, p, 3, 3, 7, 7, 2); R(g, p, 14, 3, 7, 7, 2); R(g, p, 3, 14, 7, 7, 2); R(g, p, 14, 14, 7, 7, 2);
                        break;
                    case "combat":
                        g.DrawEllipse(p, 5, 5, 14, 14);
                        g.DrawLine(p, 12, 1.5f, 12, 7); g.DrawLine(p, 12, 17, 12, 22.5f);
                        g.DrawLine(p, 1.5f, 12, 7, 12); g.DrawLine(p, 17, 12, 22.5f, 12);
                        using (SolidBrush b = new SolidBrush(c)) g.FillEllipse(b, 10.3f, 10.3f, 3.4f, 3.4f);
                        break;
                    case "gaming":
                        R(g, p, 2, 7, 20, 11, 5.5f);
                        g.DrawLine(thin, 6.2f, 12.5f, 10.2f, 12.5f); g.DrawLine(thin, 8.2f, 10.5f, 8.2f, 14.5f);
                        using (SolidBrush b = new SolidBrush(c)) { g.FillEllipse(b, 15.1f, 10.1f, 2.6f, 2.6f); g.FillEllipse(b, 17.8f, 12.6f, 2.6f, 2.6f); }
                        break;
                    case "utility":
                        R(g, p, 3, 4, 18, 12, 2.2f); g.DrawLine(p, 12, 16, 12, 20); g.DrawLine(p, 8, 20, 16, 20);
                        break;
                    case "mods":
                        g.DrawLine(p, 3, 6, 21, 6); g.DrawLine(p, 3, 12, 21, 12); g.DrawLine(p, 3, 18, 21, 18);
                        using (SolidBrush b = new SolidBrush(c)) { g.FillEllipse(b, 13, 4, 4, 4); g.FillEllipse(b, 6, 10, 4, 4); g.FillEllipse(b, 15, 16, 4, 4); }
                        break;
                    case "overlays":
                        R(g, thin, 3, 3, 13, 11, 2.4f); R(g, p, 8, 9, 13, 12, 2.4f);
                        break;
                    case "record":
                        g.DrawEllipse(p, 4, 4, 16, 16);
                        using (SolidBrush b = new SolidBrush(c)) g.FillEllipse(b, 8.2f, 8.2f, 7.6f, 7.6f);
                        break;
                    case "music":
                        g.DrawLine(p, 9, 5, 9, 17); g.DrawLine(p, 17, 3.5f, 17, 15.5f);
                        g.DrawLine(p, 9, 5, 17, 3.5f);
                        using (SolidBrush b = new SolidBrush(c)) { g.FillEllipse(b, 5.6f, 15, 5.2f, 4.2f); g.FillEllipse(b, 13.6f, 13.5f, 5.2f, 4.2f); }
                        break;
                    case "macros":
                        R(g, p, 2, 7, 20, 11, 3);
                        using (SolidBrush b = new SolidBrush(c)) { g.FillEllipse(b, 5, 10, 2, 2); g.FillEllipse(b, 9, 10, 2, 2); g.FillEllipse(b, 13, 10, 2, 2); g.FillEllipse(b, 17, 10, 2, 2); }
                        g.DrawLine(thin, 7, 15, 17, 15);
                        break;
                    case "tweaks":
                        using (SolidBrush b = new SolidBrush(c))
                        {
                            PointF[] bolt = new PointF[] { new PointF(13, 2), new PointF(5.5f, 13.5f), new PointF(11, 13.5f), new PointF(9.5f, 22), new PointF(18.5f, 10), new PointF(12.8f, 10) };
                            g.FillPolygon(b, bolt);
                        }
                        break;
                    case "settings":
                        for (int i = 0; i < 8; i++)
                        {
                            double a = i * Math.PI / 4.0;
                            float x1 = 12 + (float)Math.Cos(a) * 7.2f, y1 = 12 + (float)Math.Sin(a) * 7.2f;
                            float x2 = 12 + (float)Math.Cos(a) * 10f, y2 = 12 + (float)Math.Sin(a) * 10f;
                            g.DrawLine(p, x1, y1, x2, y2);
                        }
                        g.DrawEllipse(p, 4.6f, 4.6f, 14.8f, 14.8f);
                        g.DrawEllipse(thin, 8.4f, 8.4f, 7.2f, 7.2f);
                        break;
                    case "shield":
                        using (GraphicsPath sp = new GraphicsPath())
                        {
                            sp.AddLines(new PointF[] { new PointF(12, 2.5f), new PointF(20, 5.5f), new PointF(20, 12), new PointF(12, 21.5f), new PointF(4, 12), new PointF(4, 5.5f) });
                            sp.CloseFigure();
                            g.DrawPath(p, sp);
                        }
                        g.DrawLines(p, new PointF[] { new PointF(8, 12), new PointF(11, 15), new PointF(16, 9) });
                        break;
                    case "power":
                        g.DrawArc(p, 4, 3, 16, 16, -60, 300);
                        g.DrawLine(p, 12, 2, 12, 11);
                        break;
                } }
            }
            g.Restore(st);
        }

        private static void R(Graphics g, Pen p, float x, float y, float w, float h, float rad)
        {
            using (GraphicsPath path = Pulse.Draw.Round(new Rectangle((int)x, (int)y, (int)w, (int)h), (int)rad))
                g.DrawPath(p, path);
        }
    }

    public sealed class NavButton : Control
    {
        public string Icon;
        public bool Active;
        private bool hover;

        public NavButton(string icon, string title)
        {
            Icon = icon;
            Text = title;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Palette.Side;
            Height = 38;
            Cursor = Cursors.Hand;
            TabStop = false;
            Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);
        }

        public void SetActive(bool on)
        {
            if (Active != on)
            {
                Active = on;
                Font = new Font("Segoe UI", 9.5f, on ? FontStyle.Bold : FontStyle.Regular);
                Invalidate();
            }
        }

        protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hover = false; Invalidate(); base.OnMouseLeave(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Palette.Side);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle r = new Rectangle(10, 1, Width - 20, Height - 3);
            using (GraphicsPath p = Draw.Round(r, 10))
            {
                if (Active)
                {
                    using (LinearGradientBrush b = new LinearGradientBrush(r, Palette.Accent, Palette.Accent2, 0f))
                        g.FillPath(b, p);
                    using (Pen pen = new Pen(Color.FromArgb(70, 255, 255, 255)))
                        g.DrawPath(pen, p);
                }
                else if (hover)
                {
                    using (SolidBrush b = new SolidBrush(Palette.Card2)) g.FillPath(b, p);
                }
            }
            Color fg = Active ? Color.White : (hover ? Palette.Text : Palette.Sub);
            Glyphs.Draw(g, Icon, new RectangleF(23, (Height - 18) / 2f, 18, 18), fg);
            TextRenderer.DrawText(g, Text, Font, new Rectangle(50, 0, Width - 58, Height - 1), fg,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.NoPrefix);
        }
    }

    public sealed class CaptionButton : Control
    {
        public int Kind; // 0 min, 1 max, 2 close
        private bool hover;

        public CaptionButton(int kind)
        {
            Kind = kind;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Cursor = Cursors.Hand;
            TabStop = false;
        }

        protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hover = false; Invalidate(); base.OnMouseLeave(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Palette.Side);
            Rectangle r = new Rectangle(2, 2, Width - 4, Height - 4);
            using (GraphicsPath p = Draw.Round(r, 8))
            {
                if (hover)
                {
                    using (SolidBrush b = new SolidBrush(Kind == 2 ? Color.FromArgb(160, 52, 68) : Palette.Card2))
                        g.FillPath(b, p);
                }
            }
            Color c = hover ? Color.White : (Kind == 2 ? Palette.Sub : Palette.Sub);
            float cx = Width / 2f, cy = Height / 2f;
            using (Pen pen = new Pen(c, 1.5f))
            {
                pen.StartCap = LineCap.Round; pen.EndCap = LineCap.Round;
                if (Kind == 0) g.DrawLine(pen, cx - 5, cy, cx + 5, cy);
                else if (Kind == 1)
                {
                    using (GraphicsPath sq = Draw.Round(new Rectangle((int)(cx - 4.5f), (int)(cy - 4.5f), 9, 9), 1))
                        g.DrawPath(pen, sq);
                }
                else
                {
                    g.DrawLine(pen, cx - 4.5f, cy - 4.5f, cx + 4.5f, cy + 4.5f);
                    g.DrawLine(pen, cx + 4.5f, cy - 4.5f, cx - 4.5f, cy + 4.5f);
                }
            }
        }
    }
}
