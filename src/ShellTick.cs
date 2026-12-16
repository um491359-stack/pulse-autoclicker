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
            try { Click.Tick(); } catch { }
            if (Overlay != null && Overlay.OnlyRoblox != OnlyRoblox) Overlay.OnlyRoblox = OnlyRoblox;
            PcStats.Update();
            FpsMeter.Sample(RefreshHz);
            try { GammaService.Sync(); } catch { }
            PingService.Start();

            if (ticks % 10 == 0) OverlayState.CpsValue = Click.Engine.Run ? Click.Engine.Measured : 0;
            OverlayState.FpsValue = FpsMeter.LastFps > 0 ? FpsMeter.LastFps : RefreshHz;
            OverlayState.PingValue = PingService.Last;

            if (ticks % 25 == 0)
            {
                UptimeSecs++;
                bool running = Click.Engine.Run;
                bool fg = Native.IsRobloxForeground();
                string st = running ? "CLICKING" : "IDLE";
                lblSideState.Text = st;
                lblSideState.ForeColor = running ? Palette.Green : Palette.Sub;
                lblSideClicks.Text = Click.Engine.Clicks + " clicks  ·  " + Click.Engine.Measured.ToString("0.0") + " cps";
                lblTopState.Text = (fg ? "● Roblox in front" : "○ Roblox not in front") +
                    "     " + Click.HotkeyName + " — " + (Click.HoldMode ? "hold to click" : "toggle clicking") +
                    (OnlyRoblox ? "     Roblox-only ON" : "     Roblox-only OFF");
                lblTopState.ForeColor = fg ? Palette.Green : Palette.Sub;
            }

            foreach (KeyValuePair<string, UserControl> kv in pages)
            {
                IPage p = kv.Value as IPage;
                if (p != null && kv.Key == ActivePage)
                {
                    try { p.Tick(); }
                    catch (Exception ex) { CrashLog("page " + kv.Key, ex); }
                }
            }
        }

        private void CrashLog(string where, Exception ex)
        {
            try
            {
                File.AppendAllText(Path.Combine(AppPaths.Root, "crash.log"),
                    DateTime.Now + " [" + where + "] " + ex + Environment.NewLine);
            }
            catch { }
        }

        private void OnGlobalHotkey(string name)
        {
            try
            {
                if (name == "F8" || name == "AltF9")
                {
                    if (!Rec.Recording) Rec.StartRecording(Rec.Fps, null);
                    else Rec.StopRecording();
                }
                else if (name == "F9")
                {
                    if (!Rec.RingEnabled) Rec.SetRing(true, Rec.MaxRingSeconds);
                    else Rec.SetRing(false, Rec.MaxRingSeconds);
                }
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
                l.Add("mouseButton=" + Click.Engine.Button);
                l.Add("cpsMin=" + Click.Engine.CpsMin.ToString("0.###", System.Globalization.CultureInfo.InvariantCulture));
                l.Add("cpsMax=" + Click.Engine.CpsMax.ToString("0.###", System.Globalization.CultureInfo.InvariantCulture));
                l.Add("duty=" + Click.Engine.Duty.ToString("0.###", System.Globalization.CultureInfo.InvariantCulture));
                l.Add("robloxOnlyClick=" + (Click.Engine.RobloxOnly ? "1" : "0"));
                l.Add("gameMode=" + (GameModeService.Active ? "1" : "0"));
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
                    else if (k == "mouseButton") { int b; int.TryParse(v, out b); Click.Engine.Button = Math.Max(0, Math.Min(2, b)); }
                    else if (k == "cpsMin") { double d; double.TryParse(v, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out d); if (d >= 1) Click.Engine.CpsMin = d; }
                    else if (k == "cpsMax") { double d; double.TryParse(v, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out d); if (d >= 1) Click.Engine.CpsMax = d; }
                    else if (k == "duty") { double d; double.TryParse(v, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out d); if (d >= 1 && d <= 95) Click.Engine.Duty = d; }
                    else if (k == "robloxOnlyClick") Click.Engine.RobloxOnly = v == "1";
                    else if (k == "gameMode") { if (v == "1") try { GameModeService.Enable(); } catch { } }
                }
            }
            catch { }
        }
    }
}
