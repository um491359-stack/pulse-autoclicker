// language: C#, file: TweaksList.cs, target: Windows 10/11 (.NET Framework 4.8, csc)
// Tweak definitions part 1: builders + FPS + Input sections.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using Microsoft.Win32;

namespace Pulse
{
    public static class TweakBuilders
    {
        public static TweakDef RegDword(string id, string sec, string name, string desc, string tag, bool admin,
            string hive, string sub, string valueName, int on)
        {
            TweakDef t = new TweakDef();
            t.Id = id; t.Section = sec; t.Name = name; t.Desc = desc; t.Tag = tag; t.NeedsAdmin = admin;
            t.Check = delegate
            {
                int v;
                return Reg.ReadDword(hive, sub, valueName, out v) && v == on;
            };
            t.Apply = delegate
            {
                TweakStore.BackupValue(id, hive, sub, valueName);
                Reg.Write(hive, sub, valueName, on, RegistryValueKind.DWord);
            };
            t.Revert = delegate
            {
                TweakStore.RestoreValue(id, hive, sub, valueName, 1 - on, RegistryValueKind.DWord);
            };
            return t;
        }

        public static TweakDef RegStr(string id, string sec, string name, string desc, string tag, bool admin,
            string hive, string sub, string valueName, string on, string off)
        {
            TweakDef t = new TweakDef();
            t.Id = id; t.Section = sec; t.Name = name; t.Desc = desc; t.Tag = tag; t.NeedsAdmin = admin;
            t.Check = delegate { return Reg.ReadStr(hive, sub, valueName, "") == on; };
            t.Apply = delegate
            {
                TweakStore.BackupValue(id, hive, sub, valueName);
                Reg.Write(hive, sub, valueName, on, RegistryValueKind.String);
            };
            t.Revert = delegate
            {
                TweakStore.RestoreValue(id, hive, sub, valueName, off, RegistryValueKind.String);
            };
            return t;
        }

        // custom action tracked in the custom-state file
        public static TweakDef Custom(string id, string sec, string name, string desc, string tag, bool admin, Action on, Action off)
        {
            TweakDef t = new TweakDef();
            t.Id = id; t.Section = sec; t.Name = name; t.Desc = desc; t.Tag = tag; t.NeedsAdmin = admin;
            t.Check = delegate { TweakStore.EnsureLoaded(); return TweakStore.CustomOn.Contains(id); };
            t.Apply = delegate
            {
                TweakStore.EnsureLoaded();
                on();
                TweakStore.CustomOn.Add(id);
                TweakStore.SaveCustom();
            };
            t.Revert = delegate
            {
                TweakStore.EnsureLoaded();
                off();
                TweakStore.CustomOn.Remove(id);
                TweakStore.SaveCustom();
            };
            return t;
        }
    }

    public static class TweakList
    {
        public static List<TweakDef> All()
        {
            List<TweakDef> l = new List<TweakDef>();
            AddFps(l);
            AddInput(l);
            AddPrivacy(l);
            AddExtras(l);
            AddAdvanced(l);
            return l;
        }

        private static void AddFps(List<TweakDef> l)
        {
            // Roblox FPS cap unlimited via FastFlag (merged into ClientAppSettings.json)
            TweakDef cap = new TweakDef();
            cap.Id = "fps.cap"; cap.Section = "FPS"; cap.Name = "Roblox FPS cap unlimited";
            cap.Desc = "Sets DFIntTaskSchedulerTargetFps to 9999 in the selected install's ClientSettings.\nApplied by the next Roblox launch.";
            cap.Tag = "More FPS";
            cap.Check = delegate { return Ff.NumEquals(Ff.Current(), "DFIntTaskSchedulerTargetFps", 9999); };
            cap.Apply = delegate
            {
                Dictionary<string, object> u = new Dictionary<string, object>();
                u["DFIntTaskSchedulerTargetFps"] = 9999;
                Ff.Merge(u);
            };
            cap.Revert = delegate
            {
                Dictionary<string, object> cur = Ff.Current();
                cur.Remove("DFIntTaskSchedulerTargetFps");
                RobloxLocator.WriteFFlags(RobloxLocator.Selected, Ff.Serialize(cur));
            };
            l.Add(cap);

            // High performance power plan while playing
            l.Add(TweakBuilders.Custom("fps.power", "FPS", "Full power in game",
                "Switches the active power plan to High performance, then puts your usual one back.", "More FPS", false,
                delegate { PowerCfg.SetActive(PowerCfg.High); },
                delegate { PowerCfg.RestoreOriginal(); }));

            // Roblox process priority
            l.Add(TweakBuilders.Custom("fps.roboPrio", "FPS", "Roblox gets the CPU first",
                "Sets every running Roblox process to High priority.", "Steadier FPS", false,
                delegate { GameModeExtra.BoostOnce(); },
                delegate { GameModeExtra.ResetPriority("Roblox"); }));

            // Background apps
            l.Add(TweakBuilders.Custom("fps.bgSlow", "FPS", "Other apps slowed in game",
                "Running windowed apps drop to Below normal priority and hand back unused memory.", "Steadier FPS", false,
                delegate { GameModeExtra.SlowBackgroundOnce(); },
                delegate { GameModeExtra.RestoreBackgroundOnce(); }));

            // Windows Game Mode
            l.Add(TweakBuilders.RegDword("fps.gameMode", "FPS", "Game Mode on",
                "Windows holds back updates and background work while you play.", "Steadier FPS", false,
                "HKCU", @"Software\Microsoft\GameBar", "AutoGameModeEnabled", 1));

            // Game DVR / Game Bar capture off (two values)
            TweakDef dvr = new TweakDef();
            dvr.Id = "fps.gamebar"; dvr.Section = "FPS"; dvr.Name = "Game Bar recording off";
            dvr.Desc = "Stops Xbox Game Bar capturing the last minutes in the background."; dvr.Tag = "More FPS";
            dvr.Check = delegate
            {
                int a, b;
                return Reg.ReadDword("HKCU", @"System\GameConfigStore", "GameDVR_Enabled", out a) && a == 0
                    && Reg.ReadDword("HKCU", @"Software\Microsoft\Windows\CurrentVersion\GameDVR", "AppCaptureEnabled", out b) && b == 0;
            };
            dvr.Apply = delegate
            {
                TweakStore.BackupValue("fps.gamebar.a", "HKCU", @"System\GameConfigStore", "GameDVR_Enabled");
                TweakStore.BackupValue("fps.gamebar.b", "HKCU", @"Software\Microsoft\Windows\CurrentVersion\GameDVR", "AppCaptureEnabled");
                Reg.Write("HKCU", @"System\GameConfigStore", "GameDVR_Enabled", 0, RegistryValueKind.DWord);
                Reg.Write("HKCU", @"Software\Microsoft\Windows\CurrentVersion\GameDVR", "AppCaptureEnabled", 0, RegistryValueKind.DWord);
            };
            dvr.Revert = delegate
            {
                TweakStore.RestoreValue("fps.gamebar.a", "HKCU", @"System\GameConfigStore", "GameDVR_Enabled", 1, RegistryValueKind.DWord);
                TweakStore.RestoreValue("fps.gamebar.b", "HKCU", @"Software\Microsoft\Windows\CurrentVersion\GameDVR", "AppCaptureEnabled", 1, RegistryValueKind.DWord);
            };
            l.Add(dvr);

            // Windowed game optimizations
            TweakDef fse = new TweakDef();
            fse.Id = "fps.windowed"; fse.Section = "FPS"; fse.Name = "Windowed game optimizations on";
            fse.Desc = "Lowers input delay for borderless Roblox windows. Restart Roblox after."; fse.Tag = "Less input delay";
            fse.Check = delegate
            {
                int a;
                return Reg.ReadDword("HKCU", @"System\GameConfigStore", "GameDVR_FSEBehaviorMode", out a) && a == 2;
            };
            fse.Apply = delegate
            {
                string sub = @"System\GameConfigStore";
                TweakStore.BackupValue("fps.windowed.a", "HKCU", sub, "GameDVR_FSEBehaviorMode");
                TweakStore.BackupValue("fps.windowed.b", "HKCU", sub, "GameDVR_HonorUserFSEBehaviorMode");
                TweakStore.BackupValue("fps.windowed.c", "HKCU", sub, "GameDVR_DXGIHonorFSEWindowsCompatible");
                Reg.Write("HKCU", sub, "GameDVR_FSEBehaviorMode", 2, RegistryValueKind.DWord);
                Reg.Write("HKCU", sub, "GameDVR_HonorUserFSEBehaviorMode", 1, RegistryValueKind.DWord);
                Reg.Write("HKCU", sub, "GameDVR_DXGIHonorFSEWindowsCompatible", 1, RegistryValueKind.DWord);
            };
            fse.Revert = delegate
            {
                string sub = @"System\GameConfigStore";
                TweakStore.RestoreValue("fps.windowed.a", "HKCU", sub, "GameDVR_FSEBehaviorMode", 0, RegistryValueKind.DWord);
                TweakStore.RestoreValue("fps.windowed.b", "HKCU", sub, "GameDVR_HonorUserFSEBehaviorMode", 0, RegistryValueKind.DWord);
                TweakStore.RestoreValue("fps.windowed.c", "HKCU", sub, "GameDVR_DXGIHonorFSEWindowsCompatible", 0, RegistryValueKind.DWord);
            };
            l.Add(fse);

            // GPU preference high performance for the Roblox exe
            TweakDef gpu = new TweakDef();
            gpu.Id = "fps.gpu"; gpu.Section = "FPS"; gpu.Name = "Roblox on the fast GPU";
            gpu.Desc = "Registers RobloxPlayerBeta.exe for the High performance GPU in Windows graphics settings."; gpu.Tag = "More FPS";
            gpu.Check = delegate
            {
                string exe = RobloxExePath();
                if (exe == null) return false;
                return Reg.ReadStr("HKCU", @"Software\Microsoft\DirectX\UserGpuPreferences", exe, "").IndexOf("GpuPreference=2") >= 0;
            };
            gpu.Apply = delegate
            {
                string exe = RobloxExePath();
                if (exe == null) return;
                TweakStore.BackupValue("fps.gpu", "HKCU", @"Software\Microsoft\DirectX\UserGpuPreferences", exe);
                Reg.Write("HKCU", @"Software\Microsoft\DirectX\UserGpuPreferences", exe, "GpuPreference=2;", RegistryValueKind.String);
            };
            gpu.Revert = delegate
            {
                string exe = RobloxExePath();
                if (exe == null) return;
                TweakStore.RestoreValue("fps.gpu", "HKCU", @"Software\Microsoft\DirectX\UserGpuPreferences", exe, "GpuPreference=0;", RegistryValueKind.String);
            };
            l.Add(gpu);
        }

        public static string RobloxExePath()
        {
            if (RobloxLocator.Selected != null) return RobloxLocator.Selected.Exe;
            try
            {
                foreach (Process p in Process.GetProcessesByName("RobloxPlayerBeta"))
                {
                    string path = p.MainModule.FileName;
                    if (!string.IsNullOrEmpty(path)) return path;
                }
            }
            catch { }
            return null;
        }

        private static void AddInput(List<TweakDef> l)
        {
            // Mouse acceleration off (speed + thresholds)
            TweakDef accel = new TweakDef();
            accel.Id = "in.accel"; accel.Section = "Input"; accel.Name = "Mouse acceleration off";
            accel.Desc = "Same mouse move always turns the aim the same amount."; accel.Tag = "Raw aim";
            accel.Check = delegate { return Reg.ReadStr("HKCU", @"Control Panel\Mouse", "MouseSpeed", "1") == "0"; };
            accel.Apply = delegate
            {
                string sub = @"Control Panel\Mouse";
                TweakStore.BackupValue("in.accel.s", "HKCU", sub, "MouseSpeed");
                TweakStore.BackupValue("in.accel.t1", "HKCU", sub, "MouseThreshold1");
                TweakStore.BackupValue("in.accel.t2", "HKCU", sub, "MouseThreshold2");
                Reg.Write("HKCU", sub, "MouseSpeed", "0", RegistryValueKind.String);
                Reg.Write("HKCU", sub, "MouseThreshold1", "0", RegistryValueKind.String);
                Reg.Write("HKCU", sub, "MouseThreshold2", "0", RegistryValueKind.String);
                Native.SystemParametersInfo(4, 0, new int[] { 0, 0, 0 }, 3);
            };
            accel.Revert = delegate
            {
                string sub = @"Control Panel\Mouse";
                TweakStore.RestoreValue("in.accel.s", "HKCU", sub, "MouseSpeed", "1", RegistryValueKind.String);
                TweakStore.RestoreValue("in.accel.t1", "HKCU", sub, "MouseThreshold1", "6", RegistryValueKind.String);
                TweakStore.RestoreValue("in.accel.t2", "HKCU", sub, "MouseThreshold2", "10", RegistryValueKind.String);
                Native.SystemParametersInfo(4, 0, new int[] { 6, 10, 1 }, 3);
            };
            l.Add(accel);

            l.Add(TweakBuilders.RegStr("in.sticky", "Input", "Sticky Keys popup off",
                "Shift pressed five times won't throw a popup over the game.", "No popups", false,
                "HKCU", @"Control Panel\Accessibility\StickyKeys", "Flags", "506", "510"));

            TweakDef repeat = new TweakDef();
            repeat.Id = "in.repeat"; repeat.Section = "Input"; repeat.Name = "Key repeat at max";
            repeat.Desc = "A held key repeats sooner and faster. Handy in chat and anywhere you hold a key."; repeat.Tag = "Snappier typing";
            repeat.Check = delegate
            {
                return Reg.ReadStr("HKCU", @"Control Panel\Keyboard", "KeyboardDelay", "") == "0"
                    && Reg.ReadStr("HKCU", @"Control Panel\Keyboard", "KeyboardSpeed", "") == "31";
            };
            repeat.Apply = delegate
            {
                string sub = @"Control Panel\Keyboard";
                TweakStore.BackupValue("in.repeat.d", "HKCU", sub, "KeyboardDelay");
                TweakStore.BackupValue("in.repeat.s", "HKCU", sub, "KeyboardSpeed");
                Reg.Write("HKCU", sub, "KeyboardDelay", "0", RegistryValueKind.String);
                Reg.Write("HKCU", sub, "KeyboardSpeed", "31", RegistryValueKind.String);
            };
            repeat.Revert = delegate
            {
                string sub = @"Control Panel\Keyboard";
                TweakStore.RestoreValue("in.repeat.d", "HKCU", sub, "KeyboardDelay", "1", RegistryValueKind.String);
                TweakStore.RestoreValue("in.repeat.s", "HKCU", sub, "KeyboardSpeed", "31", RegistryValueKind.String);
            };
            l.Add(repeat);

            l.Add(TweakBuilders.Custom("in.usb", "Input", "USB ports stay awake",
                "Stops Windows putting idle USB ports to sleep so the first click after a pause isn't missed.", "Less input delay", true,
                delegate { PowerCfg.UsbSuspend(false); },
                delegate { PowerCfg.UsbSuspend(true); }));
        }

        private static void AddPrivacy(List<TweakDef> l) { TweakList2.AddPrivacy(l); }
        private static void AddExtras(List<TweakDef> l) { TweakList2.AddExtras(l); }
        private static void AddAdvanced(List<TweakDef> l) { TweakList2.AddAdvanced(l); }
    }
}
