// language: C#, file: OverlaysPageTick.cs, target: Windows 10/11 (.NET Framework 4.8, csc)
// OverlaysPage partial: live overlay window creation + preview repaint.
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Pulse
{
    public sealed partial class OverlaysPage
    {
        private int ticks;

        public void Tick()
        {
            if (host.Overlay == null)
            {
                host.Overlay = new OverlayForm();
                host.Overlay.OnlyRoblox = host.OnlyRoblox;
                host.Overlay.Show();
            }
            ticks++;
            if (ticks % 3 == 0 && preview != null) preview.Invalidate();
            if (ticks % 30 == 0)
            {
                int on = 0;
                foreach (bool b in OverlayState.Enabled.Values) if (b) on++;
                if (on == 0) lblStatus.Text = "All overlays are off";
            }
        }
    }
}
