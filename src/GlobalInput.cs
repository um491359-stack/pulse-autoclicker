// language: C#, file: GlobalInput.cs, target: Windows 10/11 (.NET Framework 4.8, csc)
// Global low-level keyboard+mouse hook thread: macro capture events, global hotkeys (F8/F9/Alt+F9/Alt+F10).
using System;
using System.Collections.Concurrent;
using System.Threading;
using System.Windows.Forms;

namespace Pulse
{
    public sealed class MacroEvent
    {
        public int DelayMs;
        public int Kind;   // 0 = key, 1 = mouse button
        public int Code;   // key: vk | (down ? 0x10000 : 0); mouse: btn(0/1/2) | (down ? 0x100 : 0)
    }

    public static class GlobalInput
    {
        public static volatile bool MacroCapture;
        public static volatile bool HotkeysOn = true;
        public static readonly ConcurrentQueue<MacroEvent> Captured = new ConcurrentQueue<MacroEvent>();
        public static event Action<string> HotkeyPressed;
        public static volatile bool Installed;

        private static IntPtr kbHook, msHook;
        private static Native.HookProc kbProc, msProc;
        private static Thread thread;
        private static long lastTick;
        private static readonly int[] ModVks = new int[] { 0x12, 0x11, 0x10 }; // alt ctrl shift

        public static void Start()
        {
            if (thread != null) return;
            thread = new Thread(HookThread);
            thread.IsBackground = true;
            thread.Start();
        }

        private static void HookThread()
        {
            kbProc = KbCallback;
            msProc = MsCallback;
            IntPtr mod = Native.GetModuleHandle(null);
            kbHook = Native.SetWindowsHookEx(Native.WH_KEYBOARD_LL, kbProc, mod, 0);
            msHook = Native.SetWindowsHookEx(Native.WH_MOUSE_LL, msProc, mod, 0);
            Installed = kbHook != IntPtr.Zero && msHook != IntPtr.Zero;
            Application.Run();
        }

        private static void Fire(string name)
        {
            Action<string> h = HotkeyPressed;
            if (h != null) h(name);
        }

        private static bool CtrlDown() { return Native.Down(0x11); }

        private static IntPtr KbCallback(int code, IntPtr w, IntPtr l)
        {
            try
            {
                if (code >= 0)
                {
                    Native.KBDLLHOOKSTRUCT k = (Native.KBDLLHOOKSTRUCT)System.Runtime.InteropServices.Marshal.PtrToStructure(l, typeof(Native.KBDLLHOOKSTRUCT));
                    bool injected = (k.flags & 0x10) != 0;
                    int msg = w.ToInt32();
                    bool down = msg == 0x100 || msg == 0x104;
                    bool up = msg == 0x101 || msg == 0x105;
                    if (!injected)
                    {
                        int vk = (int)k.vk;
                        if (down)
                        {
                            bool alt = Native.Down(0x12);
                            if (HotkeysOn)
                            {
                                if (alt && vk == 0x78) Fire("AltF9");
                                else if (alt && vk == 0x79) Fire("AltF10");
                                else if (vk == 0x77 && !alt) Fire("F8");
                                else if (vk == 0x78 && !alt) Fire("F9");
                            }
                            if (MacroCapture) Enqueue(0, vk | 0x10000);
                        }
                        else if (up && MacroCapture)
                        {
                            Enqueue(0, vk);
                        }
                    }
                }
            }
            catch { }
            return Native.CallNextHookEx(kbHook, code, w, l);
        }

        private static void Enqueue(int kind, int code)
        {
            long now = Environment.TickCount;
            MacroEvent e = new MacroEvent();
            e.DelayMs = lastTick == 0 ? 0 : (int)Math.Min(60000, Math.Max(0, now - lastTick));
            e.Kind = kind;
            e.Code = code;
            lastTick = now;
            Captured.Enqueue(e);
        }

        private static IntPtr MsCallback(int code, IntPtr w, IntPtr l)
        {
            try
            {
                if (code >= 0 && MacroCapture)
                {
                    Native.MSLLHOOKSTRUCT m = (Native.MSLLHOOKSTRUCT)System.Runtime.InteropServices.Marshal.PtrToStructure(l, typeof(Native.MSLLHOOKSTRUCT));
                    bool injected = (m.flags & 0x01) != 0;
                    if (!injected)
                    {
                        int msg = w.ToInt32();
                        int btn = -1; bool down = false;
                        if (msg == 0x0201) { btn = 0; down = true; }
                        else if (msg == 0x0202) { btn = 0; down = false; }
                        else if (msg == 0x0204) { btn = 1; down = true; }
                        else if (msg == 0x0205) { btn = 1; down = false; }
                        else if (msg == 0x0207) { btn = 2; down = true; }
                        else if (msg == 0x0208) { btn = 2; down = false; }
                        if (btn >= 0) Enqueue(1, btn | (down ? 0x100 : 0));
                    }
                }
            }
            catch { }
            return Native.CallNextHookEx(msHook, code, w, l);
        }

        public static void ResetClock() { lastTick = 0; }

        public static void Stop()
        {
            try
            {
                if (kbHook != IntPtr.Zero) Native.UnhookWindowsHookEx(kbHook);
                if (msHook != IntPtr.Zero) Native.UnhookWindowsHookEx(msHook);
            }
            catch { }
        }
    }

    public static class MacroPlayer
    {
        private static Thread worker;
        private static volatile bool playing;

        public static bool Playing { get { return playing; } }

        public static void Play(MacroEvent[] events)
        {
            if (playing || events == null || events.Length == 0) return;
            playing = true;
            worker = new Thread(delegate()
            {
                Native.timeBeginPeriod(1);
                try
                {
                    for (int i = 0; i < events.Length; i++)
                    {
                        if (!playing) break;
                        MacroEvent e = events[i];
                        if (e.DelayMs > 0) Thread.Sleep(Math.Min(60000, e.DelayMs));
                        if (e.Kind == 0)
                        {
                            int vk = e.Code & 0xFFFF;
                            bool down = (e.Code & 0x10000) != 0;
                            Native.KeyEvent(vk, down);
                        }
                        else
                        {
                            int btn = e.Code & 0xFF;
                            bool down = (e.Code & 0x100) != 0;
                            Native.MouseEvent(btn, down);
                        }
                    }
                }
                catch { }
                finally
                {
                    playing = false;
                    Native.timeEndPeriod(1);
                }
            });
            worker.IsBackground = true;
            worker.Start();
        }

        public static void Stop() { playing = false; }
    }
}
