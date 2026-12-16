// language: C#, file: DashboardPageTick.cs, target: Windows 10/11 (.NET Framework 4.8, csc)
// Dashboard partial: live values.
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Pulse
{
    public sealed partial class DashboardPage
    {
        public void Tick()
        {
            bool run = host.Click.Engine.Run;
            lblCps.Text = run ? host.Click.Engine.Measured.ToString("0.0") + " CPS" : "IDLE";
            lblCps.ForeColor = run ? Palette.Green : Palette.Text;
            lblClicks.Text = host.Click.Engine.Clicks.ToString();
            int s = host.UptimeSecs;
            lblUptime.Text = (s / 60).ToString("00") + ":" + (s % 60).ToString("00");

            bool rbx = Native.IsRobloxForeground();
            bool rbxAny = System.Diagnostics.Process.GetProcessesByName("RobloxPlayerBeta").Length > 0;
            lblRoblox.Text = rbx ? "● Roblox in front" : rbxAny ? "● Roblox running" : "Roblox not running";
            lblRoblox.ForeColor = rbxAny ? Palette.Green : Palette.Sub;

            lblClickState.Text = "Clicker — " + (run ? "clicking at " + host.Click.Engine.Measured.ToString("0.0") + " CPS" : "idle");
            lblClickState.ForeColor = run ? Palette.Green : Palette.Text;
            lblRecState.Text = "Record — " + (host.Rec.Recording ? "recording" : (host.Rec.RingEnabled ? "instant replay on" : "off"));
            lblRecState.ForeColor = host.Rec.Recording ? Palette.Red : (host.Rec.RingEnabled ? Palette.Green : Palette.Text);
            lblGmState.Text = "Game Mode — " + (GameModeService.Active ? "on" : "off");
            lblGmState.ForeColor = GameModeService.Active ? Palette.Green : Palette.Text;
            int ov = 0;
            foreach (bool v in OverlayState.Enabled.Values) if (v) ov++;
            lblOvState.Text = "Overlays — " + (ov > 0 && OverlayState.OverlayVisible ? ov + " on" : "off");
            lblOvState.ForeColor = ov > 0 ? Palette.Green : Palette.Text;
            KitDef kit = KitEngine.Active();
            lblKitState.Text = "Auto Kit — " + (kit != null ? kit.Name : "off");
            lblKitState.ForeColor = kit != null ? Palette.Green : Palette.Text;

            double cpu = PcStats.CpuPercent;
            lblCpu.Text = cpu.ToString("0") + "%";
            lblCpuBar.Width = Math.Max(1, (int)(378 * Math.Min(1.0, cpu / 100.0)));
            lblCpuBar.BackColor = cpu > 85 ? Palette.Red : Palette.Accent;

            double tot = Math.Max(1, PcStats.MemTotalMb);
            double used = PcStats.MemUsedMb;
            lblMem.Text = (used / 1024.0).ToString("0.0") + " / " + (tot / 1024.0).ToString("0.0") + " GB";
            lblMemBar.Width = Math.Max(1, (int)(378 * Math.Min(1.0, used / tot)));
            lblMemBar.BackColor = Palette.Accent2;

            if (lblPc.Text.IndexOf("Screen") < 0)
            {
                string screen = DisplayService.CurrentMode().PelsWidth + " × " + DisplayService.CurrentMode().PelsHeight + " at " + DisplayService.CurrentHz() + " Hz";
                string os = Environment.OSVersion.VersionString;
                lblPc.Text = "Screen\n" + screen + "\n\nWindows\n" + os + "\n\nMachine\n" + Environment.MachineName + " · " + Environment.ProcessorCount + " threads";
            }
        }
    }
}
