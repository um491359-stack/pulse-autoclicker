// language: C#, file: Controls.cs, target: Windows 10/11 (.NET Framework 4.8, csc)
// v3 base controls: gradient CardPanel + custom-painted FlatButton.
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Pulse
{
    public class CardPanel : Panel
    {
        public int Radius = 14;
        public Color Fill = Palette.Card;
        public Color Border = Palette.Line;
        public bool Sheen = true;
        public Color Edge = Color.Empty;

        public CardPanel()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Palette.Card;
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (Width > 4 && Height > 4)
            {
                using (GraphicsPath p = Draw.Round(new Rectangle(0, 0, Width - 1, Height - 1), Radius))
                    Region = new Region(p);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle r = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath p = Draw.Round(r, Radius))
            {
                using (LinearGradientBrush b = new LinearGradientBrush(
                    new Rectangle(0, 0, Math.Max(1, Width), Math.Max(1, Height)),
                    Draw.Lighten(Fill, 7), Fill, 90f))
                {
                    g.FillPath(b, p);
                }
                if (Sheen && Height > Radius * 2 + 3)
                {
                    using (Pen sp = new Pen(Color.FromArgb(18, 255, 255, 255)))
                        g.DrawLine(sp, Radius, 1, Width - Radius - 1, 1);
                }
                using (Pen pen = new Pen(Border))
                    g.DrawPath(pen, p);
                if (!Edge.IsEmpty)
                {
                    using (Pen ep = new Pen(Edge, 2f))
                    {
                        using (GraphicsPath clip = new GraphicsPath())
                        {
                            clip.AddArc(2, 1, Radius * 2 - 6, Radius * 2 - 6, 190, 70);
                            g.DrawPath(ep, clip);
                        }
                    }
                }
            }
        }
    }

    public sealed class FlatButton : Button
    {
        private Color from = Palette.Card2;
        private Color to = Palette.Card2;
        private Color fore = Palette.Text;
        private Color border = Color.Empty;
        private bool grad;
        private bool hover, down;
        public int Radius = 8;

        public FlatButton()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            TabStop = false;
            Cursor = Cursors.Hand;
            Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            SetBounds(0, 0, 80, 30);
        }

        public void Style(Color fill, Color foreColor, float size, bool bold)
        {
            from = fill;
            to = Draw.Lighten(fill, 6);
            fore = foreColor;
            grad = false;
            border = Color.FromArgb(22, 255, 255, 255);
            Font = new Font("Segoe UI", size, bold ? FontStyle.Bold : FontStyle.Regular);
            ApplyRegion();
            Invalidate();
        }

        public void SetGradient(Color a, Color b, Color foreColor, float size, bool bold)
        {
            from = a; to = b; fore = foreColor; grad = true;
            border = Color.Empty;
            Font = new Font("Segoe UI", size, bold ? FontStyle.Bold : FontStyle.Regular);
            ApplyRegion();
            Invalidate();
        }

        public void UseAccent(Color foreColor, float size, bool bold)
        {
            SetGradient(Palette.Accent, Palette.Accent2, foreColor, size, bold);
        }

        private void ApplyRegion()
        {
            if (Width > 0 && Height > 0)
            {
                try
                {
                    using (GraphicsPath p = Draw.Round(new Rectangle(0, 0, Width, Height), Radius))
                        Region = new Region(p);
                }
                catch { }
            }
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            ApplyRegion();
        }

        protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hover = false; down = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { down = true; Invalidate(); base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { down = false; Invalidate(); base.OnMouseUp(e); }
        protected override void OnEnabledChanged(EventArgs e) { Invalidate(); base.OnEnabledChanged(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle r = new Rectangle(0, 0, Width - 1, Height - 1);
            int d = down ? -14 : hover ? 12 : 0;
            Color c1 = Draw.Lighten(from, grad ? 0 : d);
            Color c2 = Draw.Lighten(to, grad ? d / 2 : d + 2);
            if (!grad && from == Palette.Side) { c1 = hover || down ? Palette.Card2 : Palette.Side; c2 = c1; }
            if (!grad && down && c1 == Palette.Side) c1 = Palette.Card2;
            using (GraphicsPath p = Draw.Round(r, Radius))
            {
                using (LinearGradientBrush b = new LinearGradientBrush(
                    new Rectangle(0, 0, Math.Max(1, Width), Math.Max(1, Height)), c1, c2, 90f))
                {
                    g.FillPath(b, p);
                }
                if (!grad && hover)
                {
                    using (Pen hp = new Pen(Color.FromArgb(42, 255, 255, 255)))
                        g.DrawPath(hp, p);
                }
                else if (!border.IsEmpty)
                {
                    using (Pen bp = new Pen(border))
                        g.DrawPath(bp, p);
                }
                if (grad && hover)
                {
                    using (SolidBrush glow = new SolidBrush(Color.FromArgb(20, 255, 255, 255)))
                        g.FillPath(glow, p);
                }
            }
            TextFormatFlags flags = TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak |
                                    TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix;
            if (TextAlign == ContentAlignment.MiddleLeft) flags |= TextFormatFlags.Left;
            else if (TextAlign == ContentAlignment.MiddleRight) flags |= TextFormatFlags.Right;
            else flags |= TextFormatFlags.HorizontalCenter;
            Rectangle tr = new Rectangle(4, 1, Math.Max(1, Width - 8), Math.Max(1, Height - 2));
            TextRenderer.DrawText(g, Text, Font, tr, Enabled ? fore : Palette.Faint, flags);
        }
    }
}
