// language: C#, file: ShellTick.cs, target: Windows 10/11 (.NET Framework 4.8, csc)
// MainForm partial: global tick, hotkey routing, settings persistence.
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace Pulse
{
    public sealed partial class MainForm
    {
        private void TickAll()
        {
            ticks++;
            Click.Tick();
            PcStats.Update();
            FpsMeter.Sample(RefreshHz);
            GammaService.Sync();
            PingService.Start();

            if (ticks % 10 == 0) OverlayState.CpsValue = Click.Engine.Run ? Click.Engine.Measured : 0;
            OverlayState.FpsValue = FpsMeter.LastFps > 0 ? FpsMeter.LastFps : RefreshHz;
            OverlayState.PingValue = PingService.Last;

            if (ticks % 25 == 0)
            {
                UptimeSecs++;
                bool running = Click.Engine.Run;
                string st = running ? "CLICKING" : "IDLE";
                lblSideState.Text = st;
                lblSideState.ForeColor = running ? Palette.Green : Palette.Sub;
                lblSideClicks.Text = Click.Engine.Clicks + " clicks";
                lblTopState.Text = (Native.IsRobloxForeground() ? "Roblox in front" : "Roblox not in front") + "  ·  " + Click.HotkeyName + " on " + (Click.HoldMode ? "Hold" : "Toggle");
                lblTopState.ForeColor = Native.IsRobloxForeground() ? Palette.Green : Palette.Sub;
            }

            foreach (KeyValuePair<string, UserControl> kv in pages)
            {
                IPage p = kv.Value as IPage;
                if (p != null && kv.Key == ActivePage) p.Tick();
            }
        }

        private void OnGlobalHotkey(string name)
        {
            try
            {
                if (name == "F8") { if (!Rec.Recording) Rec.StartRecording(Rec.Fps, null); else Rec.StopRecording(); }
                else if (name == "F9") { if (!Rec.RingEnabled) Rec.SetRing(true, Rec.MaxRingSeconds); else Rec.SetRing(false, Rec.MaxRingSeconds); }
                else if (name == "AltF9") { if (!Rec.Recording) Rec.StartRecording(Rec.Fps, null); else Rec.StopRecording(); }
                else if (name == "AltF10")
                {
                    string path = Rec.SaveClip();
                    if (path.Length > 0) Rec.LastClipPath = path;
                }
            }
            catch { }
        }

        public void SetClickRun(bool on) { Click.Engine.Run = on; }

        public void SaveSettings()
        {
            try
            {
                List<string> l = new List<string>();
                l.Add("onlyRoblox=" + (OnlyRoblox ? "1" : "0"));
                l.Add("refreshHz=" + RefreshHz);
                l.Add("hotkey=" + Click.HotkeyVk);
                l.Add("hold=" + (Click.HoldMode ? "1" : "0"));
                File.WriteAllLines(Path.Combine(AppPaths.Root, "settings.txt"), l.ToArray(), Encoding.UTF8);
            }
            catch { }
        }

        public void LoadSettings()
        {
            try
            {
                string p = Path.Combine(AppPaths.Root, "settings.txt");
                if (!File.Exists(p)) return;
                foreach (string ln in File.ReadAllLines(p))
                {
                    int i = ln.IndexOf('=');
                    if (i < 0) continue;
                    string k = ln.Substring(0, i), v = ln.Substring(i + 1);
                    if (k == "onlyRoblox") OnlyRoblox = v == "1";
                    else if (k == "refreshHz") { int hz; int.TryParse(v, out hz); if (hz >= 30) RefreshHz = hz; }
                    else if (k == "hotkey") { int vk; int.TryParse(v, out vk); if (vk > 0) { Click.HotkeyVk = vk; Click.HotkeyName = ClickController.KeyName(vk); } }
                    else if (k == "hold") Click.HoldMode = v == "1";
                }
            }
            catch { }
        }
    }
}
