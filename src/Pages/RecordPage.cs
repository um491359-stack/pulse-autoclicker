// language: C#, file: RecordPage.cs, target: Windows 10/11 (.NET Framework 4.8, csc)
// Record page: instant replay ring buffer, clip saving, continuous recording, FPS selector.
using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace Pulse
{
    public sealed partial class RecordPage : UserControl, IPage
    {
        private readonly MainForm host;
        private Label lblReplay, lblRec, lblFrames, lblLast;
        private PulseToggle tglReplay;
        private PulseSlider sldSeconds;
        private FlatButton btnRec, btnSave;
        private int ticks;

        public RecordPage(MainForm host)
        {
            this.host = host;
            BackColor = Palette.Bg;
            SetBounds(0, 0, 940, 900);
            Build();
        }

        private Label On(Control c, string text, int x, int y, int w, int h, float sz, bool bold, Color fore)
        {
            Label l = Draw.LabelOn(text, x, y, w, h, sz, bold, fore, c.BackColor);
            c.Controls.Add(l);
            return l;
        }

        private void Build()
        {
            Ui.Header(this, "Record", "Clips with one key, or whole sessions.", 20, 10);
            Label hot = Draw.Label("Hotkeys (work anywhere):  F9  replay on/off  ·  Alt+F10  save clip  ·  F8 / Alt+F9  start/stop recording", 20, 58, 900, 18, 8f, false, Palette.Sub);
            Controls.Add(hot);

            CardPanel rp = Ui.Card(this, 20, 86, 900, 230);
            On(rp, "Instant Replay", 18, 12, 240, 22, 10.5f, true, Palette.Text);
            On(rp, "Keeps the last moments in memory as JPEG frames, ready to save with one key.", 18, 34, 700, 16, 8f, false, Palette.Sub);
            tglReplay = Ui.Toggle(rp, 840, 14, host.Rec.RingEnabled, delegate
            {
                host.Rec.SetRing(tglReplay.On, (int)sldSeconds.Value);
                lblReplay.Text = tglReplay.On ? "Instant Replay is ON · " + (int)sldSeconds.Value + " s ring" : "Instant Replay is off";
                lblReplay.ForeColor = tglReplay.On ? Palette.Green : Palette.Text;
            });
            lblReplay = On(rp, "Instant Replay is off", 18, 62, 600, 24, 11f, true, Palette.Text);

            On(rp, "Ring length", 18, 104, 120, 18, 8f, false, Palette.Sub);
            sldSeconds = new PulseSlider();
            sldSeconds.Min = 5; sldSeconds.Max = 120; sldSeconds.Value = 30;
            sldSeconds.SetBounds(120, 98, 400, 28);
            Label secs = On(rp, "30 s", 530, 104, 80, 18, 9f, true, Palette.Text);
            sldSeconds.ValueChanged += delegate
            {
                int s = (int)Math.Round(sldSeconds.Value);
                secs.Text = s + " s";
                if (host.Rec.RingEnabled) host.Rec.MaxRingSeconds = s;
                host.Rec.MaxRingSeconds = s;
            };
            rp.Controls.Add(sldSeconds);

            btnSave = Ui.Button(rp, "Save clip  (Alt+F10)", 18, 148, 170, 38, 9f, Palette.Accent, Color.White);
            btnSave.Click += delegate { SaveClip(); };
            btnRec = Ui.Button(rp, "●  Start recording  (F8)", 196, 148, 200, 38, 9f, Palette.Card2, Palette.Text);
            btnRec.Click += delegate { ToggleRecord(); };
            Ui.Button(rp, "Open folder", 404, 148, 120, 38, 9f, Palette.Card2, Palette.Text).Click += delegate { AppPaths.Ensure(); Shell.Open(AppPaths.Recordings); };
            lblFrames = On(rp, "0 frames buffered", 18, 196, 400, 18, 8f, false, Palette.Sub);
            lblLast = On(rp, "", 420, 196, 460, 18, 8f, false, Palette.Sub);
            lblLast.TextAlign = ContentAlignment.MiddleRight;

            CardPanel rc = Ui.Card(this, 20, 328, 900, 180);
            On(rc, "Recording", 18, 12, 240, 22, 10.5f, true, Palette.Text);
            lblRec = On(rc, "Not recording", 18, 44, 600, 24, 11f, true, Palette.Text);
            On(rc, "Whole-session capture: 1920×1080-class full screen, MJPEG AVI at 30 fps, saved to Documents\\Pulse\\Recordings.", 18, 78, 860, 18, 8f, false, Palette.Sub);
            On(rc, "AVI plays in VLC, Media Player, and every editor. Instant replay uses the same files from the in-memory ring.", 18, 104, 860, 18, 8f, false, Palette.Sub);
            On(rc, "Recording writes real frames to disk — close idle clips when done.", 18, 130, 860, 18, 7.5f, false, Palette.Sub);
        }

        private void SaveClip()
        {
            string path = host.Rec.SaveClip();
            if (path.Length == 0) { lblLast.Text = "Ring buffer empty — turn Instant Replay on first"; return; }
            lblLast.Text = "Saved: " + System.IO.Path.GetFileName(path);
        }

        private void ToggleRecord()
        {
            if (host.Rec.Recording) { host.Rec.StopRecording(); }
            else { host.Rec.StartRecording(30, null); }
        }

        public void Tick()
        {
            ticks++;
            if (host.Rec.Recording)
            {
                lblRec.Text = "● Recording — " + (DateTime.Now - host.Rec.RecordStart).TotalSeconds.ToString("0") + " s";
                lblRec.ForeColor = Palette.Red;
                btnRec.Text = "■  Stop recording  (F8)";
            }
            else
            {
                lblRec.Text = "Not recording";
                lblRec.ForeColor = Palette.Text;
                btnRec.Text = "●  Start recording  (F8)";
            }
            if (ticks % 5 == 0)
            {
                lblFrames.Text = host.Rec.RingCount + " frames buffered" + (tglReplay.On ? " · " + (int)(host.Rec.RingCount / Math.Max(1, host.Rec.Fps)) + " s replay" : "");
                if (host.Rec.LastClipPath.Length > 0 && lblLast.Text.Length == 0)
                    lblLast.Text = "Last clip: " + System.IO.Path.GetFileName(host.Rec.LastClipPath);
            }
        }
    }
}
