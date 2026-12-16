// language: C#, file: OverlayForm.cs, target: Windows 10/11 (.NET Framework 4.8, csc)
// Click-through layered overlay window: WS_EX_LAYERED|TRANSPARENT|NOACTIVATE|TOOLWINDOW, ULW_ALPHA updates.
using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Pulse
{
    public sealed class OverlayForm : Form
    {
        private Timer timer;
        private int secs;
        public volatile bool Allowed = true;      // OnlyRoblox check
        public volatile bool OnlyRoblox;

        public OverlayForm()
        {
            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.Manual;
            Bounds = new Rectangle(0, 0, Math.Max(640, Native.GetSystemMetrics(0)), Math.Max(480, Native.GetSystemMetrics(1)));
            TopMost = true;
            timer = new Timer();
            timer.Interval = 33;
            timer.Tick += delegate
            {
                secs++;
                bool show = Allowed && OverlayState.OverlayVisible && (!OnlyRoblox || Native.IsRobloxForeground());
                Visible = show;
                if (show) PaintOverlay();
            };
            timer.Start();
        }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= unchecked((int)0x80000) | 0x20 | 0x08000000; // LAYERED | TRANSPARENT | NOACTIVATE
                return cp;
            }
        }

        protected override bool ShowWithoutActivation { get { return true; } }

        private void PaintOverlay()
        {
            int w = Width, h = Height;
            using (Bitmap bmp = new Bitmap(w, h, PixelFormat.Format32bppPArgb))
            {
                using (Graphics g = Graphics.FromImage(bmp))
                {
                    g.Clear(Color.FromArgb(0, 0, 0, 0));
                    OverlayState.Render(g, 0, 0, secs, false);
                }
                IntPtr screenDc = Native.GetDC(IntPtr.Zero);
                IntPtr memDc = Native.CreateCompatibleDC(screenDc);
                IntPtr hBmp = bmp.GetHbitmap(Color.FromArgb(0));
                IntPtr old = Native.SelectObject(memDc, hBmp);
                try
                {
                    Native.POINT pptDst = new Native.POINT();
                    Native.POINT pptSrc = new Native.POINT();
                    Native.SIZE sz = new Native.SIZE();
                    sz.W = w; sz.H = h;
                    Native.BLENDFUNCTION blend = new Native.BLENDFUNCTION();
                    blend.BlendOp = 0; blend.BlendFlags = 0; blend.SourceConstantAlpha = 255; blend.AlphaFormat = 1;
                    Native.UpdateLayeredWindow(Handle, screenDc, ref pptDst, ref sz, memDc, ref pptSrc, 0, ref blend, 2);
                }
                finally
                {
                    Native.SelectObject(memDc, old);
                    Native.DeleteObject(hBmp);
                    Native.DeleteDC(memDc);
                    Native.ReleaseDC(IntPtr.Zero, screenDc);
                }
            }
        }

        public void RefreshBounds()
        {
            Bounds = new Rectangle(0, 0, Math.Max(640, Native.GetSystemMetrics(0)), Math.Max(480, Native.GetSystemMetrics(1)));
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            timer.Stop();
            base.OnFormClosing(e);
        }
    }
}
