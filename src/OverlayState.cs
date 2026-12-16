// language: C#, file: OverlayState.cs, target: Windows 10/11 (.NET Framework 4.8, csc)
// Overlay state + shared renderer (used by the live overlay window and the layout preview).
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Pulse
{
    public static class OverlayState
    {
        public const string K_CPS = "cps", K_FPS = "fps", K_PING = "ping", K_WASD = "wasd", K_MOUSE = "mouse", K_CLOCK = "clock";
        public static readonly string[] Keys = new string[] { K_CPS, K_FPS, K_PING, K_WASD, K_MOUSE, K_CLOCK };
        public static readonly Dictionary<string, bool> Enabled = new Dictionary<string, bool>();
        public static readonly Dictionary<string, Point> Pos = new Dictionary<string, Point>();
        public static bool OverlayVisible = true;
        public static int Opacity = 235;
        public static double CpsValue, FpsValue = 60, PingValue = -1;

        static OverlayState()
        {
            foreach (string k in Keys) Enabled[k] = false;
            Enabled[K_CPS] = true; Enabled[K_FPS] = true; Enabled[K_PING] = true; Enabled[K_WASD] = true; Enabled[K_MOUSE] = true;
            Pos[K_CPS] = new Point(24, 24);
            Pos[K_FPS] = new Point(160, 24);
            Pos[K_PING] = new Point(296, 24);
            Pos[K_WASD] = new Point(432, 24);
            Pos[K_MOUSE] = new Point(568, 24);
            Pos[K_CLOCK] = new Point(704, 24);
        }

        public static string Val(string key, int secs)
        {
            if (key == K_CPS) return CpsValue.ToString("0") + " CPS";
            if (key == K_FPS) return FpsValue.ToString("0") + " FPS";
            if (key == K_PING) return PingValue < 0 ? "-- MS" : PingValue.ToString("0") + " MS";
            if (key == K_CLOCK)
            {
                int h = (secs / 3600) % 24, m = (secs / 60) % 60, s = secs % 60;
                return h.ToString("00") + ":" + m.ToString("00") + ":" + s.ToString("00");
            }
            return key == K_WASD ? "WASD" : "MOUSE";
        }

        public static Size ItemSize(string key)
        {
            if (key == K_WASD) return new Size(112, 64);
            if (key == K_MOUSE) return new Size(88, 64);
            return new Size(126, 44);
        }

        public static void Render(Graphics g, int ox, int oy, int secs, bool preview)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            foreach (string key in Keys)
            {
                bool on;
                if (!Enabled.TryGetValue(key, out on) || !on) continue;
                Point p;
                if (!Pos.TryGetValue(key, out p)) continue;
                Rectangle r = new Rectangle(ox + p.X, oy + p.Y, ItemSize(key).Width, ItemSize(key).Height);
                using (GraphicsPath path = Draw.Round(r, 10))
                using (SolidBrush bg = new SolidBrush(Color.FromArgb(preview ? 200 : Opacity, 13, 17, 27)))
                using (Pen pen = new Pen(Color.FromArgb(120, Palette.Accent), 1f))
                {
                    g.FillPath(bg, path);
                    g.DrawPath(pen, path);
                }
                using (Font f = new Font("Segoe UI", 10f, FontStyle.Bold))
                using (Font fs = new Font("Segoe UI", 6.5f, FontStyle.Regular))
                using (SolidBrush white = new SolidBrush(Palette.Text))
                using (SolidBrush sub = new SolidBrush(Palette.Sub))
                {
                    if (key == K_WASD)
                    {
                        DrawKeyBox(g, r.X + 38, r.Y + 6, "W", Native.Down(0x57));
                        DrawKeyBox(g, r.X + 8, r.Y + 32, "A", Native.Down(0x41));
                        DrawKeyBox(g, r.X + 38, r.Y + 32, "S", Native.Down(0x53));
                        DrawKeyBox(g, r.X + 68, r.Y + 32, "D", Native.Down(0x44));
                    }
                    else if (key == K_MOUSE)
                    {
                        Rectangle body = new Rectangle(r.X + 26, r.Y + 8, 36, 48);
                        using (Pen mp = new Pen(Native.Down(0x01) ? Palette.Accent : Palette.Sub, 1.5f))
                        using (GraphicsPath rp = Draw.Round(body, 16)) g.DrawPath(mp, rp);
                        using (SolidBrush lb = new SolidBrush(Native.Down(0x01) ? Palette.Accent : Color.Transparent))
                        using (SolidBrush rb = new SolidBrush(Native.Down(0x02) ? Palette.Accent : Color.Transparent))
                        {
                            FillHalf(g, new Rectangle(r.X + 27, r.Y + 9, 17, 18), lb, true);
                            FillHalf(g, new Rectangle(r.X + 44, r.Y + 9, 17, 18), rb, false);
                        }
                        g.DrawString("MOUSE", fs, sub, r.X + 8, r.Y + r.Height - 12);
                    }
                    else if (key == K_CLOCK)
                    {
                        string t = Val(key, secs);
                        SizeF sz = g.MeasureString(t, f);
                        g.DrawString(t, f, white, r.X + (r.Width - sz.Width) / 2, r.Y + (r.Height - sz.Height) / 2);
                    }
                    else
                    {
                        string t = Val(key, secs);
                        SizeF sz = g.MeasureString(t, f);
                        g.DrawString(t, f, white, r.X + (r.Width - sz.Width) / 2, r.Y + (r.Height - sz.Height) / 2);
                    }
                }
            }
        }

        private static void FillHalf(Graphics g, Rectangle rc, SolidBrush b, bool left)
        {
            if (b.Color.A == 0) return;
            using (GraphicsPath p = new GraphicsPath())
            {
                int d = 12;
                p.AddArc(rc.X, rc.Y, d, d, 180, 90);
                p.AddArc(rc.Right - d, rc.Y, d, d, 270, 90);
                p.AddLine(rc.Right, rc.Bottom, rc.X, rc.Bottom);
                p.CloseFigure();
                g.FillPath(b, p);
            }
        }

        private static void DrawKeyBox(Graphics g, int x, int y, string label, bool down)
        {
            Rectangle r = new Rectangle(x, y, 24, 24);
            using (SolidBrush b = new SolidBrush(down ? Palette.Accent : Color.FromArgb(150, 30, 38, 54))) g.FillRectangle(b, r);
            using (SolidBrush w = new SolidBrush(Palette.Text))
            using (Font f = new Font("Segoe UI", 8f, FontStyle.Bold))
            {
                SizeF sz = g.MeasureString(label, f);
                g.DrawString(label, f, w, x + (24 - sz.Width) / 2, y + (24 - sz.Height) / 2);
            }
        }
    }
}
