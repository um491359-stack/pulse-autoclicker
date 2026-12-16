// language: C#, file: GameModeExtra.cs, target: Windows 10/11 (.NET Framework 4.8, csc)
// One-shot tweak helpers: priority reset, background restore (used by the FPS tweaks).
using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace Pulse
{
    public static class GameModeExtra
    {
        private static readonly List<int> background = new List<int>();
        private static readonly List<int> boosted = new List<int>();

        public static void BoostOnce()
        {
            try
            {
                foreach (Process p in Process.GetProcesses())
                {
                    if (p.ProcessName.IndexOf("Roblox", StringComparison.OrdinalIgnoreCase) < 0) continue;
                    try
                    {
                        p.PriorityClass = ProcessPriorityClass.High;
                        if (!boosted.Contains(p.Id)) boosted.Add(p.Id);
                    }
                    catch { }
                }
            }
            catch { }
        }

        public static int SlowBackgroundOnce()
        {
            int done = 0;
            try
            {
                foreach (Process p in Process.GetProcesses())
                {
                    try
                    {
                        if (p.Id == Process.GetCurrentProcess().Id) continue;
                        if (p.MainWindowHandle == IntPtr.Zero) continue;
                        string n = p.ProcessName.ToLowerInvariant();
                        if (n == "explorer" || n.IndexOf("roblox") >= 0 || n.IndexOf("pulseautoclicker") >= 0) continue;
                        Native.EmptyWorkingSet(p.Handle);
                        p.PriorityClass = ProcessPriorityClass.BelowNormal;
                        if (!background.Contains(p.Id)) background.Add(p.Id);
                        done++;
                    }
                    catch { }
                }
            }
            catch { }
            return done;
        }

        public static void RestoreBackgroundOnce()
        {
            foreach (int pid in background)
            {
                try
                {
                    Process p = Process.GetProcessById(pid);
                    p.PriorityClass = ProcessPriorityClass.Normal;
                }
                catch { }
            }
            background.Clear();
        }

        public static void ResetPriority(string prefix)
        {
            foreach (int pid in boosted)
            {
                try
                {
                    Process p = Process.GetProcessById(pid);
                    if (p.ProcessName.IndexOf(prefix, StringComparison.OrdinalIgnoreCase) >= 0)
                        p.PriorityClass = ProcessPriorityClass.Normal;
                }
                catch { }
            }
            boosted.Clear();
        }
    }
}
