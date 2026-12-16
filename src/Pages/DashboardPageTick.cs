// language: C#, file: DashboardPageTick.cs, target: Windows 10/11 (.NET Framework 4.8, csc)
// v3 Dashboard partial: live values + hero state.
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Pulse
{
    public sealed partial class DashboardPage
    {
        private int slow;

        private void RefreshHero()
        {
            bool run = host.Click.Engine.Run;
            lastRun = run;
            if (run)
            {
                btnHero.Text = "Stop clicking";
                btnHero.SetGradient(Color.FromArgb(220, 72, 100), Palette.Red, Color.White, 10.5f, true);
                btnHero.Radius = 9;
                lblHeroSub.Text = "Clicking now at " + host.Click.Engine.Measured.ToString("0.0") + " CPS — " + host.Click.HotkeyName + " toggles.";
                lblHeroSub.ForeColor = Palette.Green;
            }
            else
            {
                btnHero.Text = "Start clicking";
                btnHero.UseAccent(Color.White, 10.5f, true);
                btnHero.Radius = 9;
                lblHeroSub.Text = "Ready — Roblox-ready clicker with the full toolkit behind it.";
                lblHeroSub.ForeColor = Palette.Sub;
            }
            btnHero.Invalidate();
        }

        public void Tick()
        {
            bool run = host.Click.Engine.Run;
            if (run != lastRun) RefreshHero();

            lblCps.Text = run ? host.Click.Engine.Measured.ToString("0.0") + " CPS" : "IDLE";
            lblCps.ForeColor = run ? Palette.Green : Palette.Text;
            lblClicks.Text = host.Click.Engine.Clicks.ToString("N0");
            int s = host.UptimeSecs;
            lblUptime.Text = (s / 60).ToString("00") + ":" + (s % 60).ToString("00");

            bool rbx = Native.IsRobloxForeground();
            bool rbxAny = RbxWindow.ClientRunning();
            if (rbx) { lblRoblox.Text = "In front"; lblRoblox.ForeColor = Palette.Green; }
            else if (rbxAny) { lblRoblox.Text = "Running"; lblRoblox.ForeColor = Palette.Orange; }
            else { lblRoblox.Text = "Not found"; lblRoblox.ForeColor = Palette.Sub; }

            lblClickState.Text = "Clicker  ·  " + (run ? "clicking at " + host.Click.Engine.Measured.ToString("0.0") + " CPS" : "idle — waiting for start") +
                (host.Click.Engine.RobloxOnly ? "  ·  Roblox-only" : "");
            lblClickState.ForeColor = run ? Palette.Green : Palette.Text;
            lblRecState.Text = "Record  ·  " + (host.Rec.Recording ? "recording" : (host.Rec.RingEnabled ? "instant replay armed (" + host.Rec.MaxRingSeconds + " s)" : "off"));
            lblRecState.ForeColor = host.Rec.Recording ? Palette.Red : (host.Rec.RingEnabled ? Palette.Green : Palette.Text);
            lblGmState.Text = "Game Mode  ·  " + (GameModeService.Active ? "on — Roblox boosted" : "off");
            lblGmState.ForeColor = GameModeService.Active ? Palette.Green : Palette.Text;

            int ov = 0;
            foreach (bool v in OverlayState.Enabled.Values) if (v) ov++;
            lblOvState.Text = "Overlays  ·  " + (ov > 0 && OverlayState.OverlayVisible ? ov + " widget(s) visible" : "off");
            lblOvState.ForeColor = ov > 0 && OverlayState.OverlayVisible ? Palette.Green : Palette.Text;

            KitDef kit = KitEngine.Active();
            if (kit != null)
            {
                lblKitState.Text = "Auto Kit  ·  " + kit.Name + " — " + (rbx ? "sending keys" : "waiting for Roblox");
                lblKitState.ForeColor = rbx ? Palette.Green : Palette.Orange;
            }
            else
            {
                lblKitState.Text = "Auto Kit  ·  off";
                lblKitState.ForeColor = Palette.Text;
            }

            slow++;
            if (slow % 5 != 0) return;

            double cpu = PcStats.CpuPercent;
            lblCpu.Text = cpu.ToString("0") + "%";
            lblCpuBar.Fill = cpu > 85 ? Palette.Red : Palette.Accent;
            lblCpuBar.Fill2 = cpu > 85 ? Palette.Orange : Palette.AccentHot;
            lblCpuBar.Value = cpu / 100.0;

            double tot = Math.Max(1, PcStats.MemTotalMb);
            double used = PcStats.MemUsedMb;
            lblMem.Text = (used / 1024.0).ToString("0.0") + " / " + (tot / 1024.0).ToString("0.0") + " GB";
            lblMemBar.Value = used / tot;

            try
            {
                DisplayService.Mode m = DisplayService.Describe();
                lblPc.Text = "Display\n" + m.W + " × " + m.H + "  ·  " + m.Hz + " Hz\n\n" +
                    "System\nWindows " + Environment.OSVersion.Version.Major + "." + Environment.OSVersion.Version.Minor +
                    "  ·  " + Environment.ProcessorCount + " threads  ·  " + Environment.MachineName + "\n\n" +
                    "Roblox\n" + (rbxAny ? "client running" : "not running") + "  ·  " + (RbxPaths.ActiveFlagFile() != null ? "FFlags file found" : "no FFlags file");
            }
            catch { }
        }
    }
}
