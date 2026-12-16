// language: C#, file: MusicPage.cs, target: Windows 10/11 (.NET Framework 4.8, csc)
// Music page: local audio player (mp3/wav via MCI) with playlist from Documents\Pulse\Music.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Pulse
{
    public sealed partial class MusicPage : UserControl, IPage
    {
        private readonly MainForm host;
        private ListBox list;
        private Label lblNow, lblMode;
        private FlatButton btnPlay;
        private static readonly string MusicDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Pulse", "Music");

        public MusicPage(MainForm host)
        {
            this.host = host;
            BackColor = Palette.Bg;
            SetBounds(0, 0, 940, 900);
            Build();
        }

        private void Build()
        {
            Ui.Header(this, "Music", "Play local tracks while you click. MP3 / WAV / WMA via Windows MCI.", 20, 10);
            CardPanel card = Ui.Card(this, 20, 68, 900, 430);
            Label t = Draw.LabelOn("Your library", 18, 12, 300, 22, 10.5f, true, Palette.Text, Palette.Card);
            card.Controls.Add(t);
            Label d = Draw.LabelOn(MusicDir, 18, 34, 860, 16, 7.5f, false, Palette.Sub, Palette.Card);
            card.Controls.Add(d);

            list = new ListBox();
            list.SetBounds(18, 62, 520, 340);
            list.BackColor = Palette.Card2;
            list.ForeColor = Palette.Text;
            list.BorderStyle = BorderStyle.FixedSingle;
            list.Font = new Font("Segoe UI", 9.5f);
            list.DoubleClick += delegate { PlaySelected(); };
            card.Controls.Add(list);

            Ui.Button(card, "Add files…", 556, 62, 150, 34, 9f, Palette.Card2, Palette.Text).Click += delegate { AddFiles(); };
            Ui.Button(card, "Reload folder", 716, 62, 160, 34, 9f, Palette.Card2, Palette.Text).Click += delegate { Reload(); };
            Ui.Button(card, "Open folder", 556, 104, 150, 34, 9f, Palette.Card2, Palette.Text).Click += delegate { Directory.CreateDirectory(MusicDir); Shell.Open(MusicDir); };

            btnPlay = Ui.Button(card, "▶  Play", 556, 156, 150, 44, 11f, Palette.Accent, Color.White);
            btnPlay.Click += delegate { TogglePlay(); };
            Ui.Button(card, "Stop", 716, 156, 160, 44, 11f, Palette.Card2, Palette.Text).Click += delegate { Music.Stop(); lblNow.Text = "Nothing playing"; btnPlay.Text = "▶  Play"; };

            Label vc = Draw.LabelOn("Volume", 556, 220, 100, 18, 8f, false, Palette.Sub, Palette.Card);
            card.Controls.Add(vc);
            PulseSlider vol = new PulseSlider();
            vol.Min = 0; vol.Max = 100; vol.Value = 60;
            vol.SetBounds(556, 240, 320, 28);
            vol.ValueChanged += delegate { Music.SetVolume((int)Math.Round(vol.Value)); };
            card.Controls.Add(vol);
            Label vn = Draw.LabelOn("60%", 884, 244, 50, 18, 8.5f, true, Palette.Text, Palette.Card);
            vn.TextAlign = ContentAlignment.MiddleRight;
            card.Controls.Add(vn);
            vol.ValueChanged += delegate { vn.Text = ((int)Math.Round(vol.Value)) + "%"; };

            lblNow = Draw.LabelOn("Nothing playing", 18, 410, 520, 18, 9f, true, Palette.Text, Palette.Card);
            card.Controls.Add(lblNow);
            lblMode = Draw.LabelOn("Ready", 556, 300, 320, 18, 8f, false, Palette.Sub, Palette.Card);
            card.Controls.Add(lblMode);

            Reload();
        }

        private void Reload()
        {
            list.Items.Clear();
            try
            {
                Directory.CreateDirectory(MusicDir);
                foreach (string f in Directory.GetFiles(MusicDir))
                {
                    string ext = Path.GetExtension(f).ToLowerInvariant();
                    if (ext == ".mp3" || ext == ".wav" || ext == ".wma") list.Items.Add(Path.GetFileName(f));
                }
            }
            catch { }
            if (list.Items.Count > 0) list.SelectedIndex = 0;
        }

        private void AddFiles()
        {
            using (OpenFileDialog dlg = new OpenFileDialog())
            {
                dlg.Multiselect = true;
                dlg.Filter = "Audio files|*.mp3;*.wav;*.wma|All files|*.*";
                if (dlg.ShowDialog() != DialogResult.OK) return;
                Directory.CreateDirectory(MusicDir);
                foreach (string src in dlg.FileNames)
                {
                    try
                    {
                        string dst = Path.Combine(MusicDir, Path.GetFileName(src));
                        if (!string.Equals(src, dst, StringComparison.OrdinalIgnoreCase)) File.Copy(src, dst, true);
                    }
                    catch { }
                }
                Reload();
            }
        }

        private void PlaySelected()
        {
            if (list.SelectedItem == null) return;
            string path = Path.Combine(MusicDir, list.SelectedItem.ToString());
            if (Music.Play(path))
            {
                lblNow.Text = "Playing: " + Path.GetFileNameWithoutExtension(path);
                btnPlay.Text = "⏸  Pause";
            }
        }

        private void TogglePlay()
        {
            if (Music.CurrentFile.Length == 0 || Music.Ended()) { PlaySelected(); return; }
            if (Music.Paused) { Music.Resume(); btnPlay.Text = "⏸  Pause"; }
            else { Music.Pause(); btnPlay.Text = "▶  Resume"; }
        }

        public void Tick()
        {
            if (Music.CurrentFile.Length == 0) { lblMode.Text = "Ready · " + list.Items.Count + " track(s)"; return; }
            long ms = Music.PositionMs();
            lblMode.Text = (ms / 1000 / 60).ToString("00") + ":" + (ms / 1000 % 60).ToString("00") + (Music.Paused ? "  paused" : "  playing");
            if (Music.Ended()) { lblNow.Text = "Finished: " + Path.GetFileNameWithoutExtension(Music.CurrentFile); btnPlay.Text = "▶  Play"; }
        }
    }
}
