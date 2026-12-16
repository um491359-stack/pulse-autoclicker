// language: C#, file: TweakList2.cs, target: Windows 10/11 (.NET Framework 4.8, csc)
// Tweak definitions part 2: Background & privacy + Windows extras + Advanced.
using System;
using System.Collections.Generic;
using Microsoft.Win32;

namespace Pulse
{
    public static class TweakList2
    {
        public static void AddPrivacy(List<TweakDef> l)
        {
            l.Add(TweakBuilders.RegDword("p.telemetry", "Background & privacy", "Telemetry off",
                "Cuts diagnostic data to the lowest level your Windows edition allows.", "Privacy", true,
                "HKLM", @"SOFTWARE\Policies\Microsoft\Windows\DataCollection", "AllowTelemetry", 0));

            l.Add(TweakBuilders.RegDword("p.activity", "Background & privacy", "Activity history off",
                "Windows stops keeping a list of the apps and files you open.", "Privacy", true,
                "HKLM", @"SOFTWARE\Policies\Microsoft\Windows\System", "PublishUserActivities", 0));

            l.Add(TweakBuilders.RegStr("p.typing", "Background & privacy", "Typing data off",
                "Stops Windows collecting what you type and write to improve its suggestions.", "Privacy", false,
                "HKCU", @"Software\Microsoft\Input\TIPC", "Enabled", "0", "1"));

            l.Add(TweakBuilders.RegDword("p.ads", "Background & privacy", "Ads and suggestions off",
                "No suggested apps in Start, no tips installing themselves.", "Privacy", false,
                "HKCU", @"Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager", "SubscribedContent-338393Enabled", 0));
        }

        public static void AddExtras(List<TweakDef> l)
        {
            l.Add(TweakBuilders.RegDword("x.notify", "Windows extras", "Notifications off",
                "No pop-ups over the game or anywhere else.", "Quiet", false,
                "HKCU", @"Software\Microsoft\Windows\CurrentVersion\PushNotifications", "ToastEnabled", 0));

            l.Add(TweakBuilders.RegDword("x.menu", "Windows extras", "Menus open instantly",
                "Submenus open as soon as you point at them, without the 0.4 second wait.", "Snappy", false,
                "HKCU", @"Control Panel\Desktop", "MenuShowDelay", 0));

            l.Add(TweakBuilders.RegDword("x.storagesense", "Windows extras", "Storage Sense off",
                "Windows stops deleting old files from Downloads and the Recycle Bin on its own.", "Control", false,
                "HKCU", @"Software\Microsoft\Windows\CurrentVersion\StorageSense\Parameters\StoragePolicy", "01", 0));
        }

        public static void AddAdvanced(List<TweakDef> l)
        {
            l.Add(TweakBuilders.RegDword("a.hvci", "Advanced", "Memory integrity off",
                "Turns off Memory integrity and the virtualization layer it runs in. Biggest gain on older CPUs.", "More FPS", true,
                "HKLM", @"SYSTEM\CurrentControlSet\Control\DeviceGuard\Scenarios\HypervisorEnforcedCodeIntegrity", "Enabled", 0));

            l.Add(TweakBuilders.RegDword("a.hwsched", "Advanced", "GPU scheduling on",
                "Lets the graphics card plan its own work. Reboot to apply.", "Advanced", true,
                "HKLM", @"SYSTEM\CurrentControlSet\Control\GraphicsDrivers", "HwSchMode", 2));

            l.Add(TweakBuilders.RegDword("a.vrr", "Advanced", "Variable refresh rate on",
                "For G-Sync and FreeSync screens: the screen follows your FPS, so the picture doesn't tear.", "Displays", false,
                "HKCU", @"Software\Microsoft\DirectX\UserGpuPreferences", "DirectXUserGlobalSettings", 1));

            l.Add(TweakBuilders.RegDword("a.drvupdate", "Advanced", "Drivers updated by you",
                "Windows Update stops swapping your graphics driver for an older one.", "Stable", true,
                "HKLM", @"SOFTWARE\Microsoft\WindowsUpdate\UX\Settings", "ExcludeWUDriversInQualityUpdate", 1));

            l.Add(TweakBuilders.RegDword("a.mpo", "Advanced", "Multiplane overlay off",
                "Fixes flicker and stutter in borderless games. Only turn on if you see them.", "Experimental", false,
                "HKLM", @"SOFTWARE\Microsoft\Windows\Dwm", "OverlayTestMode", 4));
        }
    }
}
