// language: C#, file: Controls.cs, target: Windows 10/11 (.NET Framework 4.8, csc)
// Base controls: CardPanel, FlatButton, PulseSlider, PulseToggle, Segmented.
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Pulse
{
    public sealed class CardPanel : Panel
    {
        public int Radius = 12;
        public Color Fill = Palette.Card;
        public Color Border = Palette.Line;

        public CardPanel()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Palette.Card;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath p = Draw.Round(new Rectangle(0, 0, Width - 1, Height - 1), Radius))
            {
                using (SolidBrush b = new SolidBrush(Fill)) g.FillPath(b, p);
                using (Pen pen = new Pen(Border)) g.DrawPath(pen, p);
            }
        }
    }

    public sealed class FlatButton : Button
    {
        public FlatButton()
        {
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            SetStyle(ControlStyles.Selectable, false);
            TabStop = false;
            Cursor = Cursors.Hand;
        }

        public void Style(Color fill, Color fore, float size, bool bold)
        {
            BackColor = fill;
            ForeColor = fore;
            FlatAppearance.MouseOverBackColor = Draw.Lighten(fill, 14);
            FlatAppearance.MouseDownBackColor = Draw.Lighten(fill, 26);
            Font = new Font("Segoe UI", size, bold ? FontStyle.Bold : FontStyle.Regular);
        }
    }

    public sealed class PulseSlider : Control
    {
        private double min = 1.0, max = 100.0, val = 10.0;
        private bool drag;
        public event EventHandler ValueChanged;
        public Color Accent = Palette.Accent;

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
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            int cy = Height / 2;
            int x0 = 8, x1 = Width - 8;
            using (SolidBrush b = new SolidBrush(Palette.Dim)) g.FillRectangle(b, x0, cy - 3, x1 - x0, 6);
            double t = (val - min) / (max - min);
            t = Math.Max(0, Math.Min(1, t));
            int x = x0 + (int)Math.Round((x1 - x0) * t);
            using (SolidBrush b = new SolidBrush(Accent)) g.FillRectangle(b, x0, cy - 3, Math.Max(0, x - x0), 6);
            using (SolidBrush b = new SolidBrush(Color.White)) g.FillEllipse(b, x - 7, cy - 7, 14, 14);
            using (SolidBrush b = new SolidBrush(Accent)) g.FillEllipse(b, x - 4, cy - 4, 8, 8);
        }

        private void FromMouse(int mx)
        {
            int x0 = 8, x1 = Width - 8;
            double t = (double)(mx - x0) / Math.Max(1, x1 - x0);
            Value = min + Math.Max(0, Math.Min(1, t)) * (max - min);
        }

        protected override void OnMouseDown(MouseEventArgs e) { drag = true; FromMouse(e.X); base.OnMouseDown(e); }
        protected override void OnMouseMove(MouseEventArgs e) { if (drag) FromMouse(e.X); base.OnMouseMove(e); }
        protected override void OnMouseUp(MouseEventArgs e) { drag = false; base.OnMouseUp(e); }
    }

    public sealed class PulseToggle : Control
    {
        private bool on;
        public event EventHandler Changed;

        public bool On
        {
            get { return on; }
            set
            {
                if (on != value)
                {
                    on = value;
                    Invalidate();
                    if (Changed != null) Changed(this, EventArgs.Empty);
                }
            }
        }

        public PulseToggle()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Size = new Size(42, 24);
            Cursor = Cursors.Hand;
            TabStop = false;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle r = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath p = Draw.Round(r, Height / 2))
            using (SolidBrush b = new SolidBrush(on ? Palette.Accent : Palette.Dim)) g.FillPath(b, p);
            int d = Height - 8;
            int x = on ? Width - d - 4 : 4;
            using (SolidBrush b = new SolidBrush(Color.White)) g.FillEllipse(b, x, 4, d, d);
        }

        protected override void OnMouseDown(MouseEventArgs e) { On = !On; base.OnMouseDown(e); }
    }
}
