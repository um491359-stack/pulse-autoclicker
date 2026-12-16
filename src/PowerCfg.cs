// language: C#, file: PowerCfg.cs, target: Windows 10/11 (.NET Framework 4.8, csc)
// powercfg wrapper: active-plan switch with restore, USB selective suspend toggle.
using System;
using System.Diagnostics;

namespace Pulse
{
    public static class PowerCfg
    {
        public const string High = "8c5e7fda-e8bf-4a96-9a85-a6e23a8c635c";
        public const string Balanced = "381b4222-f694-41f0-9685-ff5bb260df2e";
        private static string originalPlan = "";

        public static string Run(string args)
        {
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo("powercfg", args);
                psi.UseShellExecute = false;
                psi.RedirectStandardOutput = true;
                psi.CreateNoWindow = true;
                using (Process p = Process.Start(psi))
                {
                    string o = p.StandardOutput.ReadToEnd();
                    p.WaitForExit(3000);
                    return o ?? "";
                }
            }
            catch { return ""; }
        }

        public static string Active()
        {
            try
            {
                string o = Run("/getactivescheme");
                int i = o.IndexOf("GUID");
                if (i >= 0 && o.Length >= i + 40) return o.Substring(i + 4, 36).Trim();
            }
            catch { }
            return "";
        }

        public static void Previous()
        {
            if (originalPlan.Length != 36) originalPlan = Balanced;
        }

        public static void SetActive(string guid)
        {
            if (originalPlan.Length != 36)
            {
                string cur = Active();
                if (cur.Length == 36) originalPlan = cur;
            }
            Run("/setactive " + guid);
        }

        public static void RestoreOriginal()
        {
            if (originalPlan.Length == 36) Run("/setactive " + originalPlan);
        }

        // toggle USB selective suspend under the active scheme's USB settings subgroup
        public static void UsbSuspend(bool enabled)
        {
            Run("/setacvalueindex SCHEME_CURRENT 2a737441-1930-4402-8d77-b2bebba308a3 48e6b7a6-50f5-4782-a5d4-53bb8f07e226 " + (enabled ? "1" : "0"));
            Run("/setdcvalueindex SCHEME_CURRENT 2a737441-1930-4402-8d77-b2bebba308a3 48e6b7a6-50f5-4782-a5d4-53bb8f07e226 " + (enabled ? "1" : "0"));
            Run("/setactive SCHEME_CURRENT");
        }
    }
}
