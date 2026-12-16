// language: C#, file: Core.cs, target: Windows 10/11 (.NET Framework 4.8, csc)
// Pulse Autoclicker + toolkit — core services: native interop, click engine, stats, display,
// gamma grades, Roblox locator, FFlags, game mode, ping.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Net.NetworkInformation;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using Microsoft.Win32;

namespace Pulse
{
    public static class AppPaths
    {
        public static readonly string Root = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "PulseAutoclicker");
        public static readonly string Kits = Path.Combine(Root, "kits");
        public static readonly string Exports = Path.Combine(Root, "exports");
        public static readonly string Backup = Path.Combine(Root, "backup");
        public static readonly string Macros = Path.Combine(Root, "macros");
        public static readonly string Recordings = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Pulse", "Recordings");
        public static readonly string Presets = Path.Combine(Root, "presets.txt");
        public static readonly string KitMeta = Path.Combine(Kits, "kits.txt");
        public static readonly string TweakBackup = Path.Combine(Root, "tweak_backup.txt");

        public static void Ensure()
        {
            try
            {
                Directory.CreateDirectory(Root);
                Directory.CreateDirectory(Kits);
                Directory.CreateDirectory(Exports);
                Directory.CreateDirectory(Backup);
                Directory.CreateDirectory(Macros);
                Directory.CreateDirectory(Recordings);
            }
            catch (IOException) { }
        }
    }

    internal static class Native
    {
        [DllImport("user32.dll")] public static extern short GetAsyncKeyState(int vKey);
        [DllImport("user32.dll", SetLastError = true)] public static extern uint SendInput(uint n, INPUT[] inputs, int size);
        [DllImport("user32.dll")] public static extern IntPtr GetForegroundWindow();
        [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern int GetWindowText(IntPtr h, StringBuilder s, int max);
        [DllImport("user32.dll")] public static extern uint GetWindowThreadProcessId(IntPtr h, out uint pid);
        [DllImport("user32.dll")] public static extern bool ReleaseCapture();
        [DllImport("user32.dll")] public static extern IntPtr SendMessage(IntPtr h, int msg, int w, int l);
        [DllImport("user32.dll")] public static extern int GetSystemMetrics(int idx);
        [DllImport("user32.dll")] public static extern IntPtr GetDC(IntPtr hwnd);
        [DllImport("user32.dll")] public static extern int ReleaseDC(IntPtr hwnd, IntPtr hdc);
        [DllImport("user32.dll")] public static extern IntPtr SetWindowsHookEx(int id, HookProc proc, IntPtr mod, uint thread);
        [DllImport("user32.dll")] public static extern bool UnhookWindowsHookEx(IntPtr hook);
        [DllImport("user32.dll")] public static extern IntPtr CallNextHookEx(IntPtr hook, int code, IntPtr w, IntPtr l);
        [DllImport("kernel32.dll")] public static extern IntPtr GetModuleHandle(string name);
        [DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr h);
        [DllImport("user32.dll")] public static extern bool ShowWindow(IntPtr h, int cmd);
        [DllImport("user32.dll")] public static extern bool MoveWindow(IntPtr h, int x, int y, int w, int hgt, bool repaint);
        [DllImport("user32.dll")] public static extern bool DestroyIcon(IntPtr h);
        [DllImport("user32.dll")] public static extern bool SystemParametersInfo(uint action, uint param, IntPtr vparam, uint winini);
        [DllImport("user32.dll")] public static extern bool SystemParametersInfo(uint action, uint param, int[] vparam, uint winini);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern int DrawText(IntPtr hdc, string text, int count, ref RECT rect, uint flags);

        [DllImport("winmm.dll")] public static extern uint timeBeginPeriod(uint ms);
        [DllImport("winmm.dll")] public static extern uint timeEndPeriod(uint ms);
        [DllImport("winmm.dll", CharSet = CharSet.Unicode)] public static extern int mciSendString(string cmd, StringBuilder ret, int len, IntPtr hwnd);

        [DllImport("kernel32.dll")] public static extern bool GetSystemTimes(out FILETIME idle, out FILETIME kernel, out FILETIME user);
        [DllImport("kernel32.dll")] public static extern bool GlobalMemoryStatusEx(ref MEMORYSTATUSEX st);
        [DllImport("kernel32.dll")] public static extern IntPtr OpenProcess(uint access, bool inherit, int pid);
        [DllImport("kernel32.dll")] public static extern bool CloseHandle(IntPtr h);
        [DllImport("psapi.dll")] public static extern bool EmptyWorkingSet(IntPtr h);

        [DllImport("gdi32.dll")] public static extern bool SetDeviceGammaRamp(IntPtr hdc, ushort[] ramp);
        [DllImport("gdi32.dll")] public static extern bool GetDeviceGammaRamp(IntPtr hdc, ushort[] ramp);
        [DllImport("gdi32.dll")] public static extern IntPtr CreateCompatibleDC(IntPtr hdc);
        [DllImport("gdi32.dll")] public static extern bool DeleteDC(IntPtr hdc);
        [DllImport("gdi32.dll")] public static extern IntPtr SelectObject(IntPtr hdc, IntPtr obj);
        [DllImport("gdi32.dll")] public static extern bool DeleteObject(IntPtr obj);

        [DllImport("dwmapi.dll")] public static extern int DwmGetCompositionTimingInfo(IntPtr hwnd, ref DWM_TIMING_INFO info);
        [DllImport("dwmapi.dll")] public static extern int DwmIsCompositionEnabled(out bool enabled);

        [DllImport("user32.dll")] public static extern bool EnumDisplaySettings(string device, int modeNum, ref DEVMODE mode);
        [DllImport("user32.dll")] public static extern int ChangeDisplaySettingsEx(string device, ref DEVMODE mode, IntPtr hwnd, int flags, IntPtr lparam);
        [DllImport("user32.dll", SetLastError = true)] public static extern bool UpdateLayeredWindow(IntPtr hwnd, IntPtr hdcDst, ref POINT pptDst,
            ref SIZE psize, IntPtr hdcSrc, ref POINT pptSrc, int crKey, ref BLENDFUNCTION blend, int flags);

        [DllImport("user32.dll")] public static extern bool EnumWindows(EnumProc proc, IntPtr lparam);
        [DllImport("user32.dll")] public static extern bool IsWindowVisible(IntPtr h);
        [DllImport("user32.dll")] public static extern bool GetWindowRect(IntPtr h, out RECT r);

        public delegate bool EnumProc(IntPtr hwnd, IntPtr lparam);
        public delegate IntPtr HookProc(int code, IntPtr w, IntPtr l);

        public const uint INPUT_MOUSE = 0;
        public const uint INPUT_KEY = 1;
        public const uint LEFTDOWN = 0x0002, LEFTUP = 0x0004;
        public const uint RIGHTDOWN = 0x0008, RIGHTUP = 0x0010;
        public const uint MIDDLEDOWN = 0x0020, MIDDLEUP = 0x0040;
        public const uint KEYUP = 0x0002;
        public const int WM_NCLBUTTONDOWN = 0xA1, HT_CAPTION = 0x2;

        public const int WH_KEYBOARD_LL = 13, WH_MOUSE_LL = 14;

        [StructLayout(LayoutKind.Sequential)]
        public struct FILETIME { public uint Low, High; public ulong Value { get { return ((ulong)High << 32) | Low; } } }

        [StructLayout(LayoutKind.Sequential)]
        public struct MEMORYSTATUSEX
        {
            public uint Length, Load;
            public ulong TotalPhys, AvailPhys, TotalPageFile, AvailPageFile, TotalVirtual, AvailVirtual, AvailExt;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct POINT { public int X, Y; }

        [StructLayout(LayoutKind.Sequential)]
        public struct SIZE { public int W, H; }

        [StructLayout(LayoutKind.Sequential)]
        public struct RECT { public int Left, Top, Right, Bottom; }

        [StructLayout(LayoutKind.Sequential)]
        public struct BLENDFUNCTION { public byte BlendOp, BlendFlags, SourceConstantAlpha, AlphaFormat; }

        [StructLayout(LayoutKind.Sequential)]
        public struct MOUSEINPUT
        {
            public int dx, dy;
            public uint mouseData, dwFlags, time;
            public IntPtr extra;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct KEYBDINPUT
        {
            public ushort vk, scan;
            public uint flags, time;
            public IntPtr extra;
        }

        [StructLayout(LayoutKind.Explicit)]
        public struct INPUTUNION
        {
            [FieldOffset(0)] public MOUSEINPUT mi;
            [FieldOffset(0)] public KEYBDINPUT ki;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct INPUT
        {
            public uint type;
            public INPUTUNION u;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct MSLLHOOKSTRUCT { public POINT pt; public uint mouseData, flags, time; public IntPtr extra; }

        [StructLayout(LayoutKind.Sequential)]
        public struct KBDLLHOOKSTRUCT { public uint vk, scan, flags, time; public IntPtr extra; }

        [StructLayout(LayoutKind.Sequential)]
        public struct UNSIGNED_RATIO { public uint Numerator, Denominator; }

        [StructLayout(LayoutKind.Sequential)]
        public struct DWM_TIMING_INFO
        {
            public uint cbSize;
            public UNSIGNED_RATIO rateRefresh, rateCompose, rateStat;
            public ulong qpcRefreshPeriod, qpcVBlank, cRefresh;
            public uint cDXRefresh;
            public ulong qpcCompose, cFrame;
            public uint cDXPresent;
            public ulong cRefreshFrame, cFrameSubmitted;
            public uint cDXPresentSubmitted;
            public ulong cFrameConfirmed;
            public uint cDXPresentConfirmed;
            public ulong cRefreshConfirmed;
            public uint cDXRefreshConfirmed;
            public ulong cFramesLate;
            public uint cFramesOutstanding;
            public ulong cFrameDisplayed, qpcFrameDisplayed, cRefreshFrameDisplayed, cFrameComplete, qpcFrameComplete,
                cFramePending, qpcFramePending, cFramesDisplayed, cFramesComplete, cFramesPending, cFramesAvailable,
                cFramesDropped, cFramesMissed, cRefreshNextDisplayed, cRefreshNextPresented, cRefreshesDisplayed,
                cRefreshesPresented, cRefreshStarted, cPixelsReceived, cPixelsDrawn, cBuffersEmpty;
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        public struct DEVMODE
        {
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string DeviceName;
            public short SpecVersion, DriverVersion, Size, DriverExtra;
            public int Fields;
            public int PosX, PosY, DisplayOrientation, DisplayFixedOutput;
            public short Color, Duplex, YResolution, TTOption, Collate;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string FormName;
            public short LogPixels;
            public int BitsPerPel, PelsWidth, PelsHeight, DisplayFlags, DisplayFrequency;
            public int ICMMethod, ICMIntent, MediaType, DitherType, Reserved1, Reserved2, PanningWidth, PanningHeight;
        }

        public static bool Down(int vk) { return (GetAsyncKeyState(vk) & 0x8000) != 0; }

        public static void Mouse(uint flag)
        {
            INPUT[] a = new INPUT[1];
            a[0].type = INPUT_MOUSE;
            a[0].u.mi.dwFlags = flag;
            SendInput(1, a, Marshal.SizeOf(typeof(INPUT)));
        }

        public static void Key(int vk)
        {
            INPUT[] a = new INPUT[2];
            a[0].type = INPUT_KEY; a[0].u.ki.vk = (ushort)vk;
            a[1].type = INPUT_KEY; a[1].u.ki.vk = (ushort)vk; a[1].u.ki.flags = KEYUP;
            SendInput(2, a, Marshal.SizeOf(typeof(INPUT)));
        }

        public static void KeyEvent(int vk, bool down)
        {
            INPUT[] a = new INPUT[1];
            a[0].type = INPUT_KEY;
            a[0].u.ki.vk = (ushort)vk;
            if (!down) a[0].u.ki.flags = KEYUP;
            SendInput(1, a, Marshal.SizeOf(typeof(INPUT)));
        }

        public static void MouseEvent(int btn, bool down)
        {
            uint f = btn == 1 ? (down ? RIGHTDOWN : RIGHTUP) : btn == 2 ? (down ? MIDDLEDOWN : MIDDLEUP) : (down ? LEFTDOWN : LEFTUP);
            Mouse(f);
        }

        public static bool IsRobloxForeground()
        {
            try
            {
                IntPtr h = GetForegroundWindow();
                if (h == IntPtr.Zero) return false;
                uint pid;
                GetWindowThreadProcessId(h, out pid);
                if (pid == 0) return false;
                Process p = Process.GetProcessById((int)pid);
                string n = p.ProcessName;
                return n.IndexOf("roblox", StringComparison.OrdinalIgnoreCase) >= 0;
            }
            catch { return false; }
        }

        public static string ForegroundProcessName()
        {
            try
            {
                uint pid;
                GetWindowThreadProcessId(GetForegroundWindow(), out pid);
                if (pid == 0) return "";
                return Process.GetProcessById((int)pid).ProcessName;
            }
            catch { return ""; }
        }

        public static bool IsAdmin()
        {
            try
            {
                System.Security.Principal.WindowsIdentity id = System.Security.Principal.WindowsIdentity.GetCurrent();
                System.Security.Principal.WindowsPrincipal p = new System.Security.Principal.WindowsPrincipal(id);
                return p.IsInRole(System.Security.Principal.WindowsBuiltInRole.Administrator);
            }
            catch { return false; }
        }
    }

    // ── click engine ─────────────────────────────────────────────────────────

    public sealed class Clicker
    {
        private readonly object sync = new object();
        private readonly List<double> stamps = new List<double>();
        private long clicks;
        private Thread worker;
        private volatile bool stopping;

        public volatile bool Run;
        public volatile int Button;
        public volatile bool Randomize;
        public volatile bool RobloxOnly = true;

        private readonly object cfg = new object();
        private double cpsMin = 12.0, cpsMax = 12.0, duty = 20.0;

        public double CpsMin { get { lock (cfg) { return cpsMin; } } set { lock (cfg) { cpsMin = value; } } }
        public double CpsMax { get { lock (cfg) { return cpsMax; } } set { lock (cfg) { cpsMax = value; } } }
        public double Duty { get { lock (cfg) { return duty; } } set { lock (cfg) { duty = value; } } }

        public long Clicks { get { lock (sync) { return clicks; } } }

        public double Measured
        {
            get
            {
                lock (sync)
                {
                    if (stamps.Count < 2) return 0.0;
                    double span = stamps[stamps.Count - 1] - stamps[0];
                    if (span <= 0.001) return 0.0;
                    return (stamps.Count - 1) / (span / 1000.0);
                }
            }
        }

        public void Begin()
        {
            if (worker != null) return;
            stopping = false;
            worker = new Thread(Loop);
            worker.IsBackground = true;
            worker.Priority = ThreadPriority.Highest;
            worker.Start();
        }

        public void Stop() { stopping = true; }

        private void Snapshot(out double mn, out double mx, out double dt)
        {
            lock (cfg) { mn = cpsMin; mx = cpsMax; dt = duty; }
        }

        private void Loop()
        {
            Native.timeBeginPeriod(1);
            Random rnd = new Random();
            Stopwatch sw = Stopwatch.StartNew();
            bool held = false;
            uint heldUp = Native.LEFTUP;
            try
            {
                while (!stopping)
                {
                    int btnNow = Button;
                    uint liveUp = btnNow == 1 ? Native.RIGHTUP : (btnNow == 2 ? Native.MIDDLEUP : Native.LEFTUP);
                    bool gate = Run && (!RobloxOnly || Native.IsRobloxForeground());
                    if (!gate)
                    {
                        if (held) { Native.Mouse(heldUp); held = false; }
                        if (!Run) lock (sync) { stamps.Clear(); }
                        Thread.Sleep(3);
                        continue;
                    }

                    int btn = btnNow;
                    uint downFlag = btn == 1 ? Native.RIGHTDOWN : (btn == 2 ? Native.MIDDLEDOWN : Native.LEFTDOWN);
                    uint upFlag = liveUp;

                    double mn, mx, dutyPct;
                    Snapshot(out mn, out mx, out dutyPct);
                    bool randomize = Randomize;

                    double cps = mn;
                    if (randomize && mx > mn) cps = mn + rnd.NextDouble() * (mx - mn);
                    if (cps < 0.5) cps = 0.5;

                    double period = 1000.0 / cps;
                    double d = dutyPct;
                    if (d < 1.0) d = 1.0;
                    if (d > 95.0) d = 95.0;

                    double downMs = period * d / 100.0;
                    double upMs = period - downMs;
                    if (downMs < 0.15) downMs = 0.15;
                    if (upMs < 0.15) upMs = 0.15;

                    double start = sw.Elapsed.TotalMilliseconds;
                    if (held) { Native.Mouse(heldUp); held = false; }
                    Native.Mouse(downFlag);
                    held = true; heldUp = upFlag;
                    lock (sync)
                    {
                        clicks++;
                        stamps.Add(start);
                        if (stamps.Count > 64) stamps.RemoveRange(0, stamps.Count - 64);
                    }

                    if (!WaitUntil(sw, start + downMs))
                    {
                        Native.Mouse(upFlag); held = false;
                        continue;
                    }
                    Native.Mouse(upFlag); held = false;
                    WaitUntil(sw, start + period);
                }
            }
            finally
            {
                if (held) { try { Native.Mouse(heldUp); } catch { } }
                Native.timeEndPeriod(1);
            }
        }

        private bool WaitUntil(Stopwatch sw, double targetMs)
        {
            while (true)
            {
                if (!Run) return false;
                double left = targetMs - sw.Elapsed.TotalMilliseconds;
                if (left <= 0.0) return true;
                if (left > 2.5) Thread.Sleep((int)(left - 2.0));
                else Thread.SpinWait(30);
            }
        }
    }

    public sealed class ClickController
    {
        public readonly Clicker Engine = new Clicker();
        public volatile int HotkeyVk = 0x06;
        public volatile string HotkeyName = "Mouse 5";
        public volatile bool HoldMode;
        public volatile bool Capturing;
        public bool JustCaptured;
        private bool prevKey;
        public string PresetName = "";

        public static readonly int[] CaptureVks = BuildCaptureVks();

        private static int[] BuildCaptureVks()
        {
            List<int> list = new List<int>();
            list.Add(0x05); list.Add(0x06);
            for (int vk = 0x70; vk <= 0x7B; vk++) list.Add(vk);
            for (int vk = 0x30; vk <= 0x39; vk++) list.Add(vk);
            for (int vk = 0x41; vk <= 0x5A; vk++) list.Add(vk);
            list.Add(0x09); list.Add(0x0D); list.Add(0x20); list.Add(0x10); list.Add(0x11); list.Add(0x12); list.Add(0x14);
            return list.ToArray();
        }

        public static string KeyName(int vk)
        {
            if (vk == 0x04) return "Mouse 3";
            if (vk == 0x05) return "Mouse 4";
            if (vk == 0x06) return "Mouse 5";
            if (vk >= 0x70 && vk <= 0x7B) return "F" + (vk - 0x6F);
            if (vk >= 0x30 && vk <= 0x39) return ((char)vk).ToString();
            if (vk >= 0x41 && vk <= 0x5A) return ((char)vk).ToString();
            if (vk == 0x0D) return "Enter";
            if (vk == 0x20) return "Space";
            if (vk == 0x09) return "Tab";
            if (vk == 0x10) return "Shift";
            if (vk == 0x11) return "Ctrl";
            if (vk == 0x12) return "Alt";
            if (vk == 0x14) return "Caps Lock";
            return "Key " + vk;
        }

        public void Tick()
        {
            if (Capturing)
            {
                prevKey = Native.Down(HotkeyVk);
                bool captured = false;
                for (int i = 0; i < CaptureVks.Length; i++)
                {
                    int vk = CaptureVks[i];
                    if (Native.Down(vk))
                    {
                        HotkeyVk = vk;
                        HotkeyName = KeyName(vk);
                        Capturing = false;
                        captured = true;
                        Engine.Run = false;
                        JustCaptured = true;
                        break;
                    }
                }
                if (!captured && Native.Down(0x1B))
                {
                    Capturing = false;
                    JustCaptured = true;
                }
                return;
            }

            bool now = Native.Down(HotkeyVk);
            if (HoldMode)
            {
                if (Engine.Run != now) Engine.Run = now;
            }
            else
            {
                if (now && !prevKey) Engine.Run = !Engine.Run;
            }
            prevKey = now;
        }
    }

    // ── stats ────────────────────────────────────────────────────────────────

    public static class PcStats
    {
        public static double CpuPercent;
        public static double MemUsedMb;
        public static double MemTotalMb;
        private static ulong prevIdle, prevKernel, prevUser;
        private static bool hasPrev;
        private static long lastMs;

        [DllImport("psapi.dll")] private static extern bool GetPerformanceInfo(out PERFINFO info, uint size);
        [StructLayout(LayoutKind.Sequential)] private struct PERFINFO
        {
            public uint cb; public IntPtr CommitTotal, CommitLimit, CommitPeak, PhysicalTotal, PhysicalAvailable;
            public IntPtr SystemCache, KernelTotal, KernelPaged, KernelNonpaged, PageSize, HandleCount, ProcessCount, ThreadCount;
        }

        public static void Update()
        {
            long now = Environment.TickCount;
            if (now - lastMs < 400) return;
            lastMs = now;

            try
            {
                Native.MEMORYSTATUSEX m = new Native.MEMORYSTATUSEX();
                m.Length = (uint)Marshal.SizeOf(typeof(Native.MEMORYSTATUSEX));
                if (Native.GlobalMemoryStatusEx(ref m))
                {
                    MemTotalMb = m.TotalPhys / 1048576.0;
                    MemUsedMb = (m.TotalPhys - m.AvailPhys) / 1048576.0;
                }
            }
            catch { }

            try
            {
                Native.FILETIME i, k, u;
                if (Native.GetSystemTimes(out i, out k, out u))
                {
                    if (hasPrev)
                    {
                        ulong di = i.Value - prevIdle, dk = k.Value - prevKernel, du = u.Value - prevUser;
                        ulong total = dk + du;
                        if (total > 0)
                        {
                            double busy = 1.0 - (double)di / total;
                            busy = Math.Max(0, Math.Min(1, busy));
                            CpuPercent = CpuPercent * 0.5 + busy * 100.0 * 0.5;
                        }
                    }
                    prevIdle = i.Value; prevKernel = k.Value; prevUser = u.Value; hasPrev = true;
                }
            }
            catch { }
        }
    }

    public static class FpsMeter
    {
        public static double LastFps;
        private static ulong lastFrames;
        private static long lastTick;
        private static double fallbackHz;

        public static void Sample(int refreshHz)
        {
            long now = Environment.TickCount;
            if (refreshHz > 0) fallbackHz = refreshHz;
            if (now - lastTick < 400) return;
            try
            {
                Native.DWM_TIMING_INFO info = new Native.DWM_TIMING_INFO();
                info.cbSize = (uint)Marshal.SizeOf(typeof(Native.DWM_TIMING_INFO));
                if (Native.DwmGetCompositionTimingInfo(IntPtr.Zero, ref info) == 0)
                {
                    ulong frames = info.cFramesDisplayed;
                    if (lastTick != 0 && now > lastTick)
                    {
                        double delta = (double)(frames - lastFrames);
                        double fps = delta * 1000.0 / (now - lastTick);
                        if (fps > 0 && fps < 1000)
                        {
                            LastFps = LastFps <= 0 ? fps : LastFps * 0.5 + fps * 0.5;
                            lastFrames = frames; lastTick = now;
                            return;
                        }
                    }
                    lastFrames = frames;
                }
            }
            catch { }
            LastFps = fallbackHz;
            lastTick = now;
        }
    }

    public static class PingService
    {
        public static double Last = -1, Avg = -1, Min = -1, Max = -1, Jitter = -1, Loss = 0;
        private static readonly Queue<double> window = new Queue<double>();
        private static int sent, failed;
        private static Thread thread;
        private static volatile bool stop;
        public const string Host = "roblox.com";

        public static void Start()
        {
            if (thread != null) return;
            thread = new Thread(Loop);
            thread.IsBackground = true;
            thread.Start();
        }

        private static void Loop()
        {
            Ping p = new Ping();
            while (!stop)
            {
                try
                {
                    PingReply r = p.Send(Host, 1500);
                    sent++;
                    if (r.Status == IPStatus.Success)
                    {
                        double ms = r.RoundtripTime;
                        Last = ms;
                        window.Enqueue(ms);
                        if (window.Count > 15) window.Dequeue();
                    }
                    else
                    {
                        failed++;
                        window.Enqueue(-1);
                        if (window.Count > 15) window.Dequeue();
                    }
                    Recompute();
                }
                catch { }
                Thread.Sleep(2500);
            }
        }

        private static void Recompute()
        {
            double sum = 0, mn = double.MaxValue, mx = 0, diffs = 0;
            int valid = 0, total = 0;
            double prev = -1;
            foreach (double v in window)
            {
                total++;
                if (v < 0) continue;
                valid++;
                sum += v;
                if (v < mn) mn = v;
                if (v > mx) mx = v;
                if (prev >= 0) diffs += Math.Abs(v - prev);
                prev = v;
            }
            if (valid > 0)
            {
                Avg = sum / valid; Min = mn; Max = mx;
                Jitter = valid > 1 ? diffs / (valid - 1) : 0;
            }
            Loss = total > 0 ? (double)(total - valid) / total * 100.0 : 0;
            try { lock (typeof(PingService)) { } } catch { }
            lock (window) { }
        }

        public static double[] Burst(int count)
        {
            // synchronous 10-packet test, returns avg/min/max/jitter/lost
            double sum = 0, mn = double.MaxValue, mx = 0, diffs = 0, prev = -1;
            int got = 0;
            Ping p = new Ping();
            for (int i = 0; i < count; i++)
            {
                try
                {
                    PingReply r = p.Send(Host, 1500);
                    if (r.Status == IPStatus.Success)
                    {
                        double ms = r.RoundtripTime;
                        sum += ms; got++;
                        if (ms < mn) mn = ms;
                        if (ms > mx) mx = ms;
                        if (prev >= 0) diffs += Math.Abs(ms - prev);
                        prev = ms;
                    }
                }
                catch { }
                Thread.Sleep(120);
            }
            if (got == 0) return new double[] { -1, -1, -1, -1, 100 };
            return new double[] { sum / got, mn, mx, got > 1 ? diffs / (got - 1) : 0, (double)(count - got) / count * 100.0 };
        }
    }

    // ── Roblox install + FFlags ───────────────────────────────────────────────

    public class RobloxInstall
    {
        public string Brand;      // Roblox / Froststrap / Bloxstrap
        public string RootDir;    // ...\Roblox
        public string VersionDir; // ...\Roblox\Versions\version-xxxx
        public string Exe;        // RobloxPlayerBeta.exe

        public string ClientSettingsDir { get { return Path.Combine(VersionDir, "ClientSettings"); } }
        public string ContentDir { get { return Path.Combine(VersionDir, "content"); } }
        public string FFlagsPath { get { return Path.Combine(ClientSettingsDir, "ClientAppSettings.json"); } }
        public override string ToString() { return Brand + " · " + Path.GetFileName(VersionDir); }
    }

    public static class RobloxLocator
    {
        public static RobloxInstall Selected;

        public static List<RobloxInstall> Detect()
        {
            List<RobloxInstall> res = new List<RobloxInstall>();
            string local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            string[] brands = new string[] { "Roblox", "Froststrap", "Bloxstrap", "Voidstrap" };
            for (int b = 0; b < brands.Length; b++)
            {
                string root = Path.Combine(local, brands[b], "Versions");
                if (!Directory.Exists(root)) continue;
                try
                {
                    string[] dirs = Directory.GetDirectories(root);
                    for (int i = 0; i < dirs.Length; i++)
                    {
                        string exe = Path.Combine(dirs[i], "RobloxPlayerBeta.exe");
                        if (!File.Exists(exe)) exe = Path.Combine(dirs[i], "RobloxPlayerLauncher.exe");
                        if (!File.Exists(exe)) continue;
                        RobloxInstall ri = new RobloxInstall();
                        ri.Brand = brands[b];
                        ri.RootDir = Path.Combine(local, brands[b]);
                        ri.VersionDir = dirs[i];
                        ri.Exe = exe;
                        res.Add(ri);
                    }
                }
                catch { }
            }
            // newest first — most recently updated version is the live one
            res.Sort(delegate(RobloxInstall a, RobloxInstall b)
            {
                return Directory.GetLastWriteTime(b.VersionDir).CompareTo(Directory.GetLastWriteTime(a.VersionDir));
            });
            if (Selected == null && res.Count > 0) Selected = res[0];
            return res;
        }

        public static string TryReadFFlags(RobloxInstall ri)
        {
            try
            {
                if (ri != null && File.Exists(ri.FFlagsPath)) return File.ReadAllText(ri.FFlagsPath);
            }
            catch { }
            return "";
        }

        public static string WriteFFlags(RobloxInstall ri, string json)
        {
            if (ri == null) return "no Roblox install found";
            try
            {
                Directory.CreateDirectory(ri.ClientSettingsDir);
                string backup = Path.Combine(AppPaths.Backup, "ClientAppSettings." + ri.Brand + ".json");
                if (File.Exists(ri.FFlagsPath) && !File.Exists(backup))
                {
                    AppPaths.Ensure();
                    File.Copy(ri.FFlagsPath, backup, true);
                }
                File.WriteAllText(ri.FFlagsPath, json, new UTF8Encoding(false));
                return "written to " + ri.FFlagsPath;
            }
            catch (Exception ex) { return "write failed: " + ex.Message; }
        }

        public static string RestoreFFlags(RobloxInstall ri)
        {
            if (ri == null) return "no Roblox install found";
            try
            {
                string backup = Path.Combine(AppPaths.Backup, "ClientAppSettings." + ri.Brand + ".json");
                if (File.Exists(backup))
                {
                    File.Copy(backup, ri.FFlagsPath, true);
                    return "restored original ClientAppSettings.json";
                }
                if (File.Exists(ri.FFlagsPath))
                {
                    File.Delete(ri.FFlagsPath);
                    return "removed ClientAppSettings.json";
                }
                return "nothing to restore";
            }
            catch (Exception ex) { return "restore failed: " + ex.Message; }
        }
    }

    // ── display resolution ───────────────────────────────────────────────────

    public static class DisplayService
    {
        public class Mode
        {
            public int W, H, Hz;
            public override string ToString() { return W + " × " + H + " · " + Hz + " Hz"; }
        }

        private const int ENUM_CURRENT_SETTINGS = -1;
        private const int CDS_UPDATEREGISTRY = 1;
        private static bool captured;
        private static Native.DEVMODE original;

        internal static Native.DEVMODE CurrentMode()
        {
            Native.DEVMODE dm = new Native.DEVMODE();
            dm.Size = (short)Marshal.SizeOf(typeof(Native.DEVMODE));
            Native.EnumDisplaySettings(null, ENUM_CURRENT_SETTINGS, ref dm);
            return dm;
        }

        public static Mode Describe()
        {
            Mode m = new Mode();
            try { Native.DEVMODE d = CurrentMode(); m.W = d.PelsWidth; m.H = d.PelsHeight; m.Hz = d.DisplayFrequency; }
            catch { m.W = 1920; m.H = 1080; m.Hz = 60; }
            return m;
        }

        public static int CurrentHz()
        {
            try { return CurrentMode().DisplayFrequency; } catch { return 60; }
        }

        public static List<Mode> List()
        {
            List<Mode> res = new List<Mode>();
            Dictionary<string, int> best = new Dictionary<string, int>();
            Native.DEVMODE dm = new Native.DEVMODE();
            dm.Size = (short)Marshal.SizeOf(typeof(Native.DEVMODE));
            for (int i = 0; Native.EnumDisplaySettings(null, i, ref dm); i++)
            {
                string key = dm.PelsWidth + "x" + dm.PelsHeight;
                if (!best.ContainsKey(key)) best[key] = dm.DisplayFrequency;
                else if (dm.DisplayFrequency > best[key]) best[key] = dm.DisplayFrequency;
                if (i > 4000) break;
            }
            foreach (KeyValuePair<string, int> kv in best)
            {
                string[] xy = kv.Key.Split('x');
                Mode m = new Mode();
                m.W = int.Parse(xy[0]); m.H = int.Parse(xy[1]); m.Hz = kv.Value;
                res.Add(m);
            }
            res.Sort(delegate(Mode a, Mode b)
            {
                int cmp = a.W.CompareTo(b.W);
                if (cmp == 0) cmp = a.H.CompareTo(b.H);
                return cmp;
            });
            return res;
        }

        public static int Apply(int w, int h, int hz)
        {
            try
            {
                if (!captured)
                {
                    original = CurrentMode();
                    captured = true;
                }
                Native.DEVMODE dm = CurrentMode();
                dm.Fields = 0x80000 | 0x100000 | 0x400000; // PELSWIDTH | PELSHEIGHT | DISPLAYFREQUENCY
                dm.PelsWidth = w;
                dm.PelsHeight = h;
                if (hz > 0) dm.DisplayFrequency = hz;
                int r = Native.ChangeDisplaySettingsEx(null, ref dm, IntPtr.Zero, CDS_UPDATEREGISTRY, IntPtr.Zero);
                return r; // 0 = success
            }
            catch { return -99; }
        }

        public static int Restore()
        {
            if (!captured) return 0;
            try
            {
                original.Size = (short)Marshal.SizeOf(typeof(Native.DEVMODE));
                int r = Native.ChangeDisplaySettingsEx(null, ref original, IntPtr.Zero, CDS_UPDATEREGISTRY, IntPtr.Zero);
                captured = false;
                return r;
            }
            catch { return -99; }
        }

        public static bool FitRobloxToScreen()
        {
            try
            {
                Process[] procs = Process.GetProcessesByName("RobloxPlayerBeta");
                if (procs.Length == 0) return false;
                IntPtr h = procs[0].MainWindowHandle;
                if (h == IntPtr.Zero) return false;
                int w = Native.GetSystemMetrics(0), ht = Native.GetSystemMetrics(1);
                Native.ShowWindow(h, 3); // SW_MAXIMIZE
                Native.MoveWindow(h, 0, 0, w, ht, true);
                Native.SetForegroundWindow(h);
                return true;
            }
            catch { return false; }
        }
    }

    // ── gamma / brightness / colour grades ──────────────────────────────────

    public static class GammaService
    {
        public class Grade
        {
            public string Name, Sub;
            public double R, G, B, Gamma, Contrast;
        }

        public static readonly Grade[] Grades = new Grade[]
        {
            new Grade { Name = "None", Sub = "Default display", R = 1, G = 1, B = 1, Gamma = 1, Contrast = 1 },
            new Grade { Name = "Vivid", Sub = "Richer colours, a touch more punch.", R = 1.07, G = 1.03, B = 1.12, Gamma = 0.96, Contrast = 1.08 },
            new Grade { Name = "Clarity", Sub = "Crisp and bright for spotting plays.", R = 1.0, G = 1.02, B = 1.05, Gamma = 0.93, Contrast = 1.12 },
            new Grade { Name = "Cinematic", Sub = "Deep contrast, warm and moody.", R = 1.09, G = 1.0, B = 0.92, Gamma = 1.02, Contrast = 1.16 },
            new Grade { Name = "Sunset", Sub = "Golden hour all day.", R = 1.15, G = 1.0, B = 0.85, Gamma = 1.0, Contrast = 1.05 },
            new Grade { Name = "Arctic", Sub = "Cold, clean blues.", R = 0.92, G = 1.0, B = 1.14, Gamma = 0.96, Contrast = 1.06 },
            new Grade { Name = "Retro", Sub = "Faded film with warm highlights.", R = 1.1, G = 1.02, B = 0.85, Gamma = 1.06, Contrast = 0.94 },
            new Grade { Name = "Noir", Sub = "Black and white with hard shadows.", R = 1, G = 1, B = 1, Gamma = 1.12, Contrast = 1.28 },
            new Grade { Name = "Dream", Sub = "Soft pastel glow.", R = 1.05, G = 1.02, B = 1.1, Gamma = 0.9, Contrast = 0.9 },
        };

        public static volatile bool Enabled;
        public static volatile bool OnlyRoblox = true;
        public static volatile int GradeIndex = 0;
        public static volatile int BrightnessPct = 100;

        private static ushort[] originalRamp;
        private static bool hasOriginal;
        private static string lastKey = "";

        private static void CaptureOriginal()
        {
            if (hasOriginal) return;
            try
            {
                IntPtr hdc = Native.GetDC(IntPtr.Zero);
                ushort[] ramp = new ushort[768];
                if (Native.GetDeviceGammaRamp(hdc, ramp)) { originalRamp = ramp; hasOriginal = true; }
                Native.ReleaseDC(IntPtr.Zero, hdc);
            }
            catch { }
        }

        private static ushort[] Build(int gradeIdx, int brightnessPct)
        {
            Grade g = Grades[Math.Max(0, Math.Min(Grades.Length - 1, gradeIdx))];
            double b = brightnessPct / 100.0;
            ushort[] ramp = new ushort[768];
            double[] mul = new double[] { g.R, g.G, g.B };
            for (int c = 0; c < 3; c++)
            {
                for (int i = 0; i < 256; i++)
                {
                    double v = i / 255.0;
                    v = Math.Pow(v, g.Gamma);
                    v = (v - 0.5) * g.Contrast + 0.5;
                    if (v < 0) v = 0; if (v > 1) v = 1;
                    v *= mul[c];
                    if (b <= 1.0) v *= b;
                    else v = 1.0 - Math.Pow(1.0 - Math.Min(1.0, v), 1.0 / Math.Min(2.5, b * b));
                    if (v < 0) v = 0; if (v > 1) v = 1;
                    int val = (int)Math.Round(v * 65535.0);
                    ramp[c * 256 + i] = (ushort)val;
                }
            }
            return ramp;
        }

        private static void Push(ushort[] ramp)
        {
            try
            {
                IntPtr hdc = Native.GetDC(IntPtr.Zero);
                Native.SetDeviceGammaRamp(hdc, ramp);
                Native.ReleaseDC(IntPtr.Zero, hdc);
            }
            catch { }
        }

        public static void Restore()
        {
            CaptureOriginal();
            if (hasOriginal) Push(originalRamp);
            lastKey = "";
        }

        // called on the UI timer
        public static void Sync()
        {
            bool active = Enabled && (!OnlyRoblox || Native.IsRobloxForeground());
            if (!active)
            {
                if (lastKey != "idle")
                {
                    Restore();
                    lastKey = "idle";
                }
                return;
            }
            string key = GradeIndex + ":" + BrightnessPct + ":" + (OnlyRoblox ? "1" : "0");
            if (key == lastKey) return;
            lastKey = key;
            CaptureOriginal();
            Push(Build(GradeIndex, BrightnessPct));
        }

        public static void ForceRefresh() { lastKey = ""; Sync(); }
    }

    // ── game mode ────────────────────────────────────────────────────────────

    public static class GameModeService
    {
        public static volatile bool Active;
        public static int SlowedApps;
        public static long FreedMb;
        private static readonly List<int> lowered = new List<int>();
        private static readonly List<int> raised = new List<int>();
        private static string previousPlan = "";

        private static readonly string[] Keep = new string[]
        {
            "explorer", "dwm", "csrss", "winlogon", "wininit", "services", "lsass", "smss", "svchost", "system", "idle",
            "fontdrvhost", "ctfmon", "sihost", "taskhostw", "startmenuexperiencehost", "searchhost", "textinputhost",
            "shellexperiencehost", "applicationframehost", "systemsettings", "lockapp", "pulseautoclicker", "conhost",
            "windowsterminal", "openconsole", "robloxplayerbeta", "robloxplayerlauncher", "robloxcrashhandler", "froststrap"
        };

        private static bool IsProtected(string name)
        {
            string n = name.ToLowerInvariant();
            for (int i = 0; i < Keep.Length; i++) if (n == Keep[i]) return true;
            return n.IndexOf("roblox") >= 0;
        }

        private static string RunPowercfg(string args)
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
                    return o;
                }
            }
            catch { return ""; }
        }

        public static void Enable()
        {
            if (Active) return;
            Active = true;
            SlowedApps = 0;
            FreedMb = 0;

            // 1. Roblox processes get high priority
            try
            {
                foreach (Process p in Process.GetProcesses())
                {
                    string n = p.ProcessName.ToLowerInvariant();
                    if (n.IndexOf("roblox") < 0 && n.IndexOf("froststrap") < 0 && n.IndexOf("bloxstrap") < 0) continue;
                    try
                    {
                        p.PriorityClass = ProcessPriorityClass.High;
                        raised.Add(p.Id);
                    }
                    catch { }
                }
            }
            catch { }

            // 2. Background apps: calm + trim working set
            try
            {
                Process self = Process.GetCurrentProcess();
                foreach (Process p in Process.GetProcesses())
                {
                    try
                    {
                        if (p.Id == self.Id) continue;
                        if (p.MainWindowHandle == IntPtr.Zero) continue;
                        if (IsProtected(p.ProcessName)) continue;
                        long before = p.WorkingSet64;
                        IntPtr h = Native.OpenProcess(0x0100 | 0x0400 | 0x0200, false, p.Id);
                        if (h != IntPtr.Zero)
                        {
                            Native.EmptyWorkingSet(h);
                            Native.CloseHandle(h);
                        }
                        try { p.PriorityClass = ProcessPriorityClass.BelowNormal; } catch { }
                        p.Refresh();
                        long after = p.WorkingSet64;
                        if (before > after) FreedMb += (before - after) / 1048576;
                        SlowedApps++;
                        lowered.Add(p.Id);
                    }
                    catch { }
                }
            }
            catch { }

            // 3. Power plan -> High performance (GUID works in every locale)
            string cur = RunPowercfg("/getactivescheme");
            int gi = cur.IndexOf("GUID");
            if (gi >= 0 && cur.Length >= gi + 40)
            {
                previousPlan = cur.Substring(gi + 4, 36).Trim();
                RunPowercfg("/setactive 8c5e7fda-e8bf-4a96-9a85-a6e23a8c635c");
            }
        }

        public static void Disable()
        {
            if (!Active) return;
            Active = false;
            foreach (int pid in lowered)
            {
                try
                {
                    Process p = Process.GetProcessById(pid);
                    p.PriorityClass = ProcessPriorityClass.Normal;
                }
                catch { }
            }
            lowered.Clear();
            foreach (int pid in raised)
            {
                try
                {
                    Process p = Process.GetProcessById(pid);
                    p.PriorityClass = ProcessPriorityClass.Normal;
                }
                catch { }
            }
            raised.Clear();
            if (previousPlan.Length == 36) RunPowercfg("/setactive " + previousPlan);
            previousPlan = "";
        }

        public static void BoostRobloxOnce()
        {
            try
            {
                foreach (Process p in Process.GetProcesses())
                {
                    string n = p.ProcessName.ToLowerInvariant();
                    if (n.IndexOf("roblox") < 0) continue;
                    try { p.PriorityClass = ProcessPriorityClass.High; } catch { }
                }
            }
            catch { }
        }

        public static int SlowBackgroundOnce()
        {
            int count = 0;
            try
            {
                Process self = Process.GetCurrentProcess();
                foreach (Process p in Process.GetProcesses())
                {
                    try
                    {
                        if (p.Id == self.Id) continue;
                        if (p.MainWindowHandle == IntPtr.Zero) continue;
                        if (IsProtected(p.ProcessName)) continue;
                        IntPtr h = Native.OpenProcess(0x0100 | 0x0400, false, p.Id);
                        if (h != IntPtr.Zero) { Native.EmptyWorkingSet(h); Native.CloseHandle(h); }
                        try { p.PriorityClass = ProcessPriorityClass.BelowNormal; } catch { }
                        count++;
                    }
                    catch { }
                }
            }
            catch { }
            return count;
        }
    }

    // ── registry helpers ─────────────────────────────────────────────────────

    public static class Reg
    {
        public static RegistryKey Open(string hive, string sub, bool write)
        {
            RegistryKey root = hive == "HKLM" ? Registry.LocalMachine : Registry.CurrentUser;
            return root.OpenSubKey(sub, write);
        }

        public static string ReadStr(string hive, string sub, string name, string def)
        {
            try
            {
                using (RegistryKey k = Open(hive, sub, false))
                {
                    if (k == null) return def;
                    object v = k.GetValue(name);
                    if (v == null) return def;
                    return v.ToString();
                }
            }
            catch { return def; }
        }

        public static bool ReadDword(string hive, string sub, string name, out int val)
        {
            val = 0;
            try
            {
                using (RegistryKey k = Open(hive, sub, false))
                {
                    if (k == null) return false;
                    object v = k.GetValue(name);
                    if (v == null) return false;
                    val = Convert.ToInt32(v);
                    return true;
                }
            }
            catch { return false; }
        }

        public static bool Write(string hive, string sub, string name, object value, RegistryValueKind kind)
        {
            try
            {
                using (RegistryKey k = Open(hive, sub, true))
                {
                    if (k == null) return false;
                    if (value == null) { k.DeleteValue(name, false); return true; }
                    k.SetValue(name, value, kind);
                    return true;
                }
            }
            catch { return false; }
        }

        public static bool Delete(string hive, string sub, string name)
        {
            try
            {
                using (RegistryKey k = Open(hive, sub, true))
                {
                    if (k == null) return false;
                    k.DeleteValue(name, false);
                    return true;
                }
            }
            catch { return false; }
        }
    }

    public static class Shell
    {
        public static void Open(string target)
        {
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo(target);
                psi.UseShellExecute = true;
                Process.Start(psi);
            }
            catch { }
        }
    }
}
