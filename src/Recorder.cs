// language: C#, file: Recorder.cs, target: Windows 10/11 (.NET Framework 4.8, csc)
// Screen recorder: JPEG frame capture -> MJPEG AVI. Continuous recording + ring buffer instant replay.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;

namespace Pulse
{
    public static class ScreenGrab
    {
        [StructLayout(LayoutKind.Sequential)]
        private struct POINT { public int X, Y; }
        [StructLayout(LayoutKind.Sequential)]
        private struct CURSORINFO { public int cbSize; public int flags; public IntPtr hCursor; public POINT pt; }
        [DllImport("user32.dll")] private static extern bool GetCursorInfo(out CURSORINFO pci);
        [DllImport("user32.dll")] private static extern bool DrawIconEx(IntPtr hdc, int x, int y, IntPtr hIcon, int cx, int cy, int istep, IntPtr hbr, int flags);

        public static byte[] CaptureJpeg(int x, int y, int w, int h, bool drawCursor, long quality)
        {
            using (Bitmap bmp = new Bitmap(w, h, PixelFormat.Format24bppRgb))
            {
                using (Graphics g = Graphics.FromImage(bmp))
                {
                    g.CopyFromScreen(x, y, 0, 0, new Size(w, h), CopyPixelOperation.SourceCopy);
                    if (drawCursor)
                    {
                        try
                        {
                            CURSORINFO ci = new CURSORINFO();
                            ci.cbSize = Marshal.SizeOf(typeof(CURSORINFO));
                            if (GetCursorInfo(out ci) && ci.flags == 1 && ci.hCursor != IntPtr.Zero)
                            {
                                IntPtr hdc = g.GetHdc();
                                DrawIconEx(hdc, ci.pt.X - x, ci.pt.Y - y, ci.hCursor, 0, 0, 0, IntPtr.Zero, 3);
                                g.ReleaseHdc(hdc);
                            }
                        }
                        catch { }
                    }
                }
                using (MemoryStream ms = new MemoryStream())
                {
                    ImageCodecInfo codec = FindJpeg();
                    EncoderParameters ep = new EncoderParameters(1);
                    ep.Param[0] = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, quality);
                    if (codec != null) bmp.Save(ms, codec, ep);
                    else bmp.Save(ms, ImageFormat.Jpeg);
                    return ms.ToArray();
                }
            }
        }

        private static ImageCodecInfo FindJpeg()
        {
            ImageCodecInfo[] all = ImageCodecInfo.GetImageEncoders();
            for (int i = 0; i < all.Length; i++)
                if (all[i].FormatID == ImageFormat.Jpeg.Guid) return all[i];
            return null;
        }
    }

    public sealed class Recorder
    {
        public int Fps = 30;
        public int MaxRingSeconds = 30;
        public bool Recording, RingEnabled;
        public volatile int RingCount;
        public string LastClipPath = "";
        public DateTime RecordStart;
        public readonly object sync = new object();

        private Thread thread;
        private volatile bool stopping;
        private AviWriter writer;
        private readonly Queue<byte[]> ring = new Queue<byte[]>();
        private readonly Queue<DateTime> ringTime = new Queue<DateTime>();
        private string pendingPath;
        private long totalBytes;
        private static readonly int W = 0, H = 0;

        private static int ScreenW() { return Math.Max(640, Native.GetSystemMetrics(0)); }
        private static int ScreenH() { return Math.Max(480, Native.GetSystemMetrics(1)); }

        public void StartThread()
        {
            if (thread != null) return;
            stopping = false;
            thread = new Thread(Loop);
            thread.IsBackground = true;
            thread.Start();
        }

        public void StopThread() { stopping = true; }

        public void StartRecording(int fps, string path)
        {
            lock (sync)
            {
                Fps = Math.Max(5, Math.Min(60, fps));
                pendingPath = path;
                writer = null;
                Recording = true;
                RecordStart = DateTime.Now;
            }
        }

        public void StopRecording()
        {
            lock (sync)
            {
                Recording = false;
                if (writer != null)
                {
                    LastClipPath = writer.PathOut;
                    writer.Dispose();
                    writer = null;
                }
            }
        }

        public void SetRing(bool on, int seconds)
        {
            lock (sync)
            {
                RingEnabled = on;
                MaxRingSeconds = Math.Max(5, Math.Min(120, seconds));
                if (!on) { ring.Clear(); ringTime.Clear(); RingCount = 0; totalBytes = 0; }
            }
        }

        public string SaveClip()
        {
            lock (sync)
            {
                if (ring.Count == 0) return "";
                string path = Path.Combine(AppPaths.Recordings, "Pulse_Clip_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".avi");
                try
                {
                    AppPaths.Ensure();
                    Directory.CreateDirectory(AppPaths.Recordings);
                    int w = ScreenW(), h = ScreenH();
                    using (AviWriter aw = new AviWriter(path, w, h, Fps))
                    {
                        foreach (byte[] fr in ring) aw.AddFrame(fr);
                    }
                    LastClipPath = path;
                    return path;
                }
                catch { return ""; }
            }
        }

        private void Loop()
        {
            Native.timeBeginPeriod(1);
            DateTime next = DateTime.Now;
            try
            {
                while (!stopping)
                {
                    bool wantRing, wantRec;
                    int fps;
                    lock (sync) { wantRing = RingEnabled; wantRec = Recording; fps = Fps; }

                    if (!wantRing && !wantRec && writer == null)
                    {
                        Thread.Sleep(40);
                        next = DateTime.Now;
                        continue;
                    }

                    next = next.AddMilliseconds(1000.0 / fps);
                    double wait = (next - DateTime.Now).TotalMilliseconds;
                    if (wait > 0) Thread.Sleep((int)Math.Min(50, wait));
                    else next = DateTime.Now;

                    int sw = ScreenW(), sh = ScreenH();
                    byte[] jpg;
                    try { jpg = ScreenGrab.CaptureJpeg(0, 0, sw, sh, true, 62L); }
                    catch { Thread.Sleep(50); continue; }

                    lock (sync)
                    {
                        if (Recording)
                        {
                            if (writer == null)
                            {
                                string dir = Path.Combine(AppPaths.Recordings);
                                Directory.CreateDirectory(dir);
                                string p = string.IsNullOrEmpty(pendingPath) ? Path.Combine(AppPaths.Recordings, "Pulse_Rec_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".avi") : pendingPath;
                                writer = new AviWriter(p, sw, sh, fps);
                                RecordStart = DateTime.Now;
                            }
                            writer.AddFrame(jpg);
                        }

                        if (RingEnabled)
                        {
                            ring.Enqueue(jpg);
                            ringTime.Enqueue(DateTime.Now);
                            totalBytes += jpg.Length;
                            // keep ring bounded by time AND by 220 MB memory
                            while (ringTime.Count > 0 && (DateTime.Now - ringTime.Peek()).TotalSeconds > MaxRingSeconds)
                            {
                                byte[] old = ring.Dequeue();
                                ringTime.Dequeue();
                                totalBytes -= old.Length;
                            }
                            while (totalBytes > 220L * 1024 * 1024 && ring.Count > 1)
                            {
                                byte[] old = ring.Dequeue();
                                ringTime.Dequeue();
                                totalBytes -= old.Length;
                            }
                            RingCount = ring.Count;
                        }
                    }
                }
            }
            finally
            {
                Native.timeEndPeriod(1);
                lock (sync)
                {
                    if (writer != null) { LastClipPath = writer.PathOut; writer.Dispose(); writer = null; }
                }
            }
        }
    }
}
