// language: C#, file: MacrosPage.cs, target: Windows 10/11 (.NET Framework 4.8, csc)
// Macros page: record global keyboard/mouse, save, play back; Auto Kit cards.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Pulse
{
    public sealed partial class MacrosPage : UserControl, IPage
    {
        private readonly MainForm host;
        private ListBox list;
        private Label lblRec, lblStatus;
        private FlatButton btnRecord, btnPlay;
        private TextBox txtName;
        private int capturedCount;

        public MacrosPage(MainForm host)
        {
            this.host = host;
            BackColor = Palette.Bg;
            SetBounds(0, 0, 940, 900);
            Build();
            BuildKits();
        }

        private void Build()
        {
            Ui.Header(this, "Macros", "Record keys and mouse, then play them back on loop. Input uses SendInput.", 20, 10);
            CardPanel card = Ui.Card(this, 20, 68, 900, 300);
            Label t = Draw.LabelOn("Macro recorder", 18, 12, 300, 22, 10.5f, true, Palette.Text, Palette.Card);
            card.Controls.Add(t);
            lblRec = Draw.LabelOn("Idle — not recording", 18, 44, 500, 24, 11f, true, Palette.Text, Palette.Card);
            card.Controls.Add(lblRec);

            btnRecord = Ui.Button(card, "●  Record macro", 18, 82, 170, 40, 10f, Palette.Accent, Color.White);
            btnRecord.Click += delegate { ToggleRecord(); };
            txtName = new TextBox();
            txtName.SetBounds(198, 88, 260, 28);
            txtName.BackColor = Palette.Card2; txtName.ForeColor = Palette.Text;
            txtName.BorderStyle = BorderStyle.FixedSingle;
            txtName.Font = new Font("Segoe UI", 9.5f);
            txtName.Text = "macro";
            card.Controls.Add(txtName);
            Ui.Button(card, "Save", 468, 85, 90, 34, 9f, Palette.Card2, Palette.Text).Click += delegate { SaveCapture(); };
            lblStatus = Draw.LabelOn("Nothing captured yet. Recording captures keys and mouse buttons globally.", 18, 134, 860, 18, 8f, false, Palette.Sub, Palette.Card);
            card.Controls.Add(lblStatus);

            list = new ListBox();
            list.SetBounds(18, 170, 320, 108);
            list.BackColor = Palette.Card2; list.ForeColor = Palette.Text;
            list.BorderStyle = BorderStyle.FixedSingle;
            list.Font = new Font("Segoe UI", 9.5f);
            card.Controls.Add(list);
            btnPlay = Ui.Button(card, "▶  Play selected", 350, 170, 150, 36, 9f, Palette.Card2, Palette.Text);
            btnPlay.Click += delegate { TogglePlay(); };
            Ui.Button(card, "Stop playback", 508, 170, 150, 36, 9f, Palette.Card2, Palette.Text).Click += delegate { MacroPlayer.Stop(); lblStatus.Text = "Playback stopped"; };
            Ui.Button(card, "Delete", 666, 170, 90, 36, 9f, Palette.Card2, Palette.Red).Click += delegate { DeleteSelected(); };
            Ui.Button(card, "Open folder", 764, 170, 118, 36, 9f, Palette.Card2, Palette.Text).Click += delegate { AppPaths.Ensure(); Shell.Open(AppPaths.Macros); };

            Reload();
        }

        private void Reload()
        {
            list.Items.Clear();
            foreach (string n in MacroStore.ListNames()) list.Items.Add(n);
            if (list.Items.Count > 0) list.SelectedIndex = 0;
        }

        private void ToggleRecord()
        {
            if (GlobalInput.MacroCapture)
            {
                GlobalInput.MacroCapture = false;
                capturedCount = GlobalInput.Captured.Count;
                btnRecord.Text = "●  Record macro";
                lblRec.Text = "Captured " + capturedCount + " event(s) — name it and press Save";
                lblRec.ForeColor = Palette.Text;
            }
            else
            {
                MacroEvent dump;
                while (GlobalInput.Captured.TryDequeue(out dump)) { }
                GlobalInput.ResetClock();
                GlobalInput.MacroCapture = true;
                btnRecord.Text = "■  Stop recording";
                lblRec.Text = "● REC — every key and mouse button is being logged";
                lblRec.ForeColor = Palette.Red;
            }
        }

        private void SaveCapture()
        {
            if (GlobalInput.MacroCapture) { ToggleRecord(); return; }
            List<MacroEvent> ev = new List<MacroEvent>(GlobalInput.Captured.ToArray());
            if (ev.Count == 0) { lblStatus.Text = "Nothing captured — record a macro first"; return; }
            string name = txtName.Text.Trim();
            if (name.Length == 0) name = "macro";
            MacroStore.Save(name, ev.ToArray());
            capturedCount = 0;
            lblRec.Text = "Idle — not recording";
            lblStatus.Text = "Saved '" + name + "' (" + ev.Count + " events, " + Math.Round(ev[ev.Count - 1].DelayMs / 100.0) / 10.0 + " s tail)";
            Reload();
        }

        private void TogglePlay()
        {
            if (list.SelectedItem == null) { lblStatus.Text = "No macro selected"; return; }
            MacroEvent[] ev = MacroStore.Load(list.SelectedItem.ToString());
            if (ev.Length == 0) { lblStatus.Text = "Macro file is empty"; return; }
            MacroPlayer.Play(ev);
            lblStatus.Text = "Playing '" + list.SelectedItem + "' (" + ev.Length + " events)";
        }

        private void DeleteSelected()
        {
            if (list.SelectedItem == null) return;
            string n = list.SelectedItem.ToString();
            MacroStore.Delete(n);
            lblStatus.Text = "Deleted '" + n + "'";
            Reload();
        }

        public void Tick()
        {
            if (GlobalInput.MacroCapture && capturedCount != GlobalInput.Captured.Count)
            {
                capturedCount = GlobalInput.Captured.Count;
                lblRec.Text = "● REC — " + capturedCount + " event(s) captured";
            }
            KitTick();
        }
    }
}
