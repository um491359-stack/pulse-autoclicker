// language: C#, file: Music.cs, target: Windows 10/11 (.NET Framework 4.8, csc)
// MCI audio player for the Music page: play/pause/resume/stop/volume over local mp3/wav files.
using System;
using System.IO;
using System.Text;

namespace Pulse
{
    public static class Music
    {
        public static string CurrentFile = "";
        public static bool Paused;
        public static int VolumePct = 60;

        private static string Alias { get { return "pulse_track"; } }

        private static string Cmd(string c)
        {
            StringBuilder sb = new StringBuilder(512);
            try { Native.mciSendString(c, sb, sb.Capacity, IntPtr.Zero); } catch { }
            return sb.ToString();
        }

        public static bool Play(string path)
        {
            Stop();
            if (!File.Exists(path)) return false;
            CurrentFile = path;
            Paused = false;
            Cmd("open \"" + path + "\" type mpegvideo alias " + Alias);
            Cmd("play " + Alias);
            SetVolume(VolumePct);
            return true;
        }

        public static void Pause()
        {
            if (CurrentFile.Length == 0) return;
            Paused = true;
            Cmd("pause " + Alias);
        }

        public static void Resume()
        {
            if (CurrentFile.Length == 0) return;
            Paused = false;
            Cmd("resume " + Alias);
        }

        public static void Stop()
        {
            Cmd("stop " + Alias);
            Cmd("close " + Alias);
            CurrentFile = "";
            Paused = false;
        }

        public static void SetVolume(int pct)
        {
            VolumePct = Math.Max(0, Math.Min(100, pct));
            Cmd("setaudio " + Alias + " volume to " + VolumePct * 10);
        }

        public static long PositionMs()
        {
            string s = Cmd("status " + Alias + " position");
            long v; long.TryParse(s.Trim(), out v);
            return v;
        }

        public static bool Playing()
        {
            string s = Cmd("status " + Alias + " mode");
            return s.IndexOf("playing", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        public static bool Ended()
        {
            string s = Cmd("status " + Alias + " mode");
            return s.IndexOf("stopped", StringComparison.OrdinalIgnoreCase) >= 0 && !Paused && CurrentFile.Length > 0;
        }
    }
}
