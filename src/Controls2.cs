// language: C#, file: Controls2.cs, target: Windows 10/11 (.NET Framework 4.8, csc)
// v3 controls: animated toggle, gradient slider, meter bar.
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Pulse
{
    public sealed class PulseSlider : Control
    {
        private double min = 1.0, max = 100.0, val = 10.0;
        private bool drag, hover;
        public event EventHandler ValueChanged;
        public Color Accent = Palette.Accent;
        public Color Accent2 = Palette.Accent2;

        public double Min { get { return min; } set { min = value; Invalidate(); } }
        public double Max { get { return max; } set { max = value; Invalidate(); } }

        public double Value
        {
            get { return val; }
            set
            {
                double v = Math.Max(min, Math.Min(max, value));
                if (Math.Abs(v - val) > 0.0001)
                {
                    val = v;
                    Invalidate();
                    if (ValueChanged != null) ValueChanged(this, EventArgs.Empty);
                }
            }
        }

        public PulseSlider()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Height = 28;
            TabStop = false;
            Cursor = Cursors.Hand;
        }

        protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hover = false; if (!drag) Invalidate(); base.OnMouseLeave(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            int cy = Height / 2;
            int x0 = 9, x1 = Width - 9;
            int th = 6;
            using (GraphicsPath tp = Draw.Round(new Rectangle(x0, cy - th / 2, Math.Max(1, x1 - x0), th), th / 2))
            using (SolidBrush b = new SolidBrush(Palette.Dim)) g.FillPath(b, tp);
            double t = (val - min) / Math.Max(0.0001, max - min);
            t = Math.Max(0, Math.Min(1, t));
            int x = x0 + (int)Math.Round((x1 - x0) * t);
            if (x > x0)
            {
                using (GraphicsPath fp = Draw.Round(new Rectangle(x0, cy - th / 2, Math.Max(2, x - x0), th), th / 2))
                using (LinearGradientBrush b = new LinearGradientBrush(new Rectangle(x0, cy - th, Math.Max(2, x - x0), th * 2), Accent, Accent2, 0f))
                    g.FillPath(b, fp);
            }
            int kr = hover || drag ? 9 : 8;
            using (SolidBrush glow = new SolidBrush(Color.FromArgb(hover || drag ? 70 : 36, Accent)))
                g.FillEllipse(glow, x - kr - 5, cy - kr - 5, (kr + 5) * 2, (kr + 5) * 2);
            using (SolidBrush b = new SolidBrush(Color.FromArgb(245, 248, 255)))
                g.FillEllipse(b, x - kr, cy - kr, kr * 2, kr * 2);
            using (SolidBrush b = new SolidBrush(Accent))
                g.FillEllipse(b, x - 3, cy - 3, 6, 6);
        }

        private void FromMouse(int mx)
        {
            int x0 = 9, x1 = Width - 9;
            double t = (double)(mx - x0) / Math.Max(1, x1 - x0);
            Value = min + Math.Max(0, Math.Min(1, t)) * (max - min);
        }

        protected override void OnMouseDown(MouseEventArgs e) { drag = true; FromMouse(e.X); Invalidate(); base.OnMouseDown(e); }
        protected override void OnMouseMove(MouseEventArgs e) { if (drag) FromMouse(e.X); base.OnMouseMove(e); }
        protected override void OnMouseUp(MouseEventArgs e) { drag = false; Invalidate(); base.OnMouseUp(e); }
    }

    public sealed class PulseToggle : Control
    {
        private bool on, hover;
        private double anim;
        private Timer animTimer;
        public event EventHandler Changed;

        public bool On
        {
            get { return on; }
            set
            {
                if (on != value)
                {
                    on = value;
                    StartAnim();
                    if (Changed != null) Changed(this, EventArgs.Empty);
                }
            }
        }

        public PulseToggle()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Size = new Size(44, 24);
            Cursor = Cursors.Hand;
            TabStop = false;
            animTimer = new Timer();
            animTimer.Interval = 15;
            animTimer.Tick += delegate
            {
                double target = on ? 1.0 : 0.0;
                anim += (target - anim) * 0.35;
                if (Math.Abs(target - anim) < 0.02) { anim = target; animTimer.Stop(); }
                Invalidate();
            };
        }

        private void StartAnim() { animTimer.Start(); }

        protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hover = false; Invalidate(); base.OnMouseLeave(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle r = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath p = Draw.Round(r, Height / 2))
            {
                if (on || anim > 0.01)
                {
                    Color a = Palette.Mix(Palette.Dim, Palette.Accent, anim);
                    Color b = Palette.Mix(Palette.Dim, Palette.Accent2, anim);
                    using (LinearGradientBrush br = new LinearGradientBrush(new Rectangle(0, 0, Width, Height), a, b, 0f))
                        g.FillPath(br, p);
                }
                else
                {
                    using (SolidBrush br = new SolidBrush(hover ? Draw.Lighten(Palette.Dim, 14) : Palette.Dim))
                        g.FillPath(br, p);
                }
                using (Pen pen = new Pen(Color.FromArgb(on ? 70 : 30, 255, 255, 255)))
                    g.DrawPath(pen, p);
            }
            double t = Math.Max(0, Math.Min(1, on ? Math.Max(anim, 0) : anim));
            int d = Height - 6;
            int x = 3 + (int)Math.Round((Width - d - 6) * t);
            using (SolidBrush sh = new SolidBrush(Color.FromArgb(70, 0, 0, 0)))
                g.FillEllipse(sh, x, 4, d, d);
            using (SolidBrush b = new SolidBrush(Color.FromArgb(250, 252, 255)))
                g.FillEllipse(b, x, 3, d, d);
            if (on)
            {
                using (SolidBrush b = new SolidBrush(Palette.Accent))
                    g.FillEllipse(b, x + d / 2 - 2, 3 + d / 2 - 2, 4, 4);
            }
        }

        protected override void OnMouseDown(MouseEventArgs e) { On = !on; base.OnMouseDown(e); }
    }

    public sealed class PulseBar : Control
    {
        private double val;
        public Color Fill = Palette.Accent;
        public Color Fill2 = Palette.Accent2;

        public double Value
        {
            get { return val; }
            set
            {
                double v = Math.Max(0, Math.Min(1, value));
                if (Math.Abs(v - val) > 0.001) { val = v; Invalidate(); }
            }
        }

        public PulseBar()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Height = 8;
            TabStop = false;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle r = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath p = Draw.Round(r, Height / 2))
            using (SolidBrush b = new SolidBrush(Palette.Dim)) g.FillPath(b, p);
            int w = (int)Math.Round(Width * val);
            if (w > 2)
            {
                using (GraphicsPath p = Draw.Round(new Rectangle(0, 0, Math.Max(Height, w), Height), Height / 2))
                using (LinearGradientBrush b = new LinearGradientBrush(new Rectangle(0, 0, Math.Max(1, Width), Height), Fill, Fill2, 0f))
                    g.FillPath(b, p);
            }
        }
    }
}
