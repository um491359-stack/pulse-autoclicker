// language: C#, file: TweaksPage.cs, target: Windows 10/11 (.NET Framework 4.8, csc)
// Tweaks page: Windows/Roblox tweaks by section with real toggle state from registry + full restore.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Pulse
{
    public sealed class TweaksPage : UserControl, IPage
    {
        private readonly MainForm host;
        private readonly Dictionary<string, PulseToggle> toggles = new Dictionary<string, PulseToggle>();
        private readonly List<Label> sectionLabels = new List<Label>();
        private readonly List<string> sectionOrder = new List<string>();
        private Panel body;
        private Label lblChanges, lblAdmin;
        private string current = "FPS";

        public TweaksPage(MainForm host)
        {
            this.host = host;
            BackColor = Palette.Bg;
            SetBounds(0, 0, 940, 900);
            Build();
        }

        private void Build()
        {
            Ui.Header(this, "Tweaks", "Fixes that help Roblox and Windows, with a real backup. Restore puts every changed value back.", 20, 10);

            CardPanel side = Ui.Card(this, 20, 68, 200, 470);
            int y = 12;
            foreach (TweakDef t in host.Tweaks)
            {
                if (sectionOrder.Contains(t.Section)) continue;
                sectionOrder.Add(t.Section);
                string sec = t.Section;
                FlatButton b = Ui.Button(side, sec, 10, y, 180, 34, 9f, sec == current ? Palette.Accent : Palette.Card2, sec == current ? Color.White : Palette.Text);
                b.Click += delegate { ShowSection(sec); };
                sectionLabels.Add(new Label());
                sectionLabels[sectionLabels.Count - 1].Tag = b;
                sectionLabels[sectionLabels.Count - 1].Text = sec;
                y += 38;
            }

            body = new Panel();
            body.SetBounds(236, 68, 700, 520);
            body.BackColor = Palette.Bg;
            body.AutoScroll = true;
            Controls.Add(body);

            CardPanel foot = Ui.Card(this, 20, 552, 900, 110);
            lblAdmin = Draw.LabelOn("", 18, 12, 860, 20, 8.5f, false, Palette.Sub, Palette.Card);
            foot.Controls.Add(lblAdmin);
            lblAdmin.Text = Native.IsAdmin()
                ? "Running as administrator — locked switches (registry, power plan) work."
                : "Some switches need admin: relaunch Pulse as administrator to use them.";
            lblAdmin.ForeColor = Native.IsAdmin() ? Palette.Green : Palette.Orange;
            lblChanges = Draw.LabelOn("Nothing changed yet", 18, 42, 500, 20, 9f, true, Palette.Text, Palette.Card);
            foot.Controls.Add(lblChanges);
            Ui.Button(foot, "Restore changes", 660, 36, 150, 36, 9f, Palette.Card2, Palette.Text).Click += delegate { RestoreAll(); };
            Ui.Button(foot, "Open backup file", 18, 70, 150, 30, 8.5f, Palette.Card2, Palette.Text).Click += delegate { Shell.Open(AppPaths.Root); };

            ShowSection(current);
        }

        private void ShowSection(string sec)
        {
            current = sec;
            body.Controls.Clear();
            toggles.Clear();
            int y = 6;
            foreach (TweakDef t in host.Tweaks)
            {
                if (t.Section != sec) continue;
                CardPanel row = new CardPanel();
                row.Fill = Palette.Card;
                row.Radius = 10;
                row.SetBounds(0, y, 684, 74);
                Label n = Draw.LabelOn(t.Name + (t.NeedsAdmin ? "  · admin" : ""), 16, 8, 520, 22, 9.5f, true, Palette.Text, Palette.Card);
                row.Controls.Add(n);
                Label d = Draw.LabelOn(t.Desc.Replace("\n", " "), 16, 32, 590, 36, 7.5f, false, Palette.Sub, Palette.Card);
                row.Controls.Add(d);
                bool state = false;
                try { state = t.Check != null && t.Check(); } catch { }
                PulseToggle tg = Ui.Toggle(row, 628, 24, state, null);
                TweaksPage page = this;
                TweakDef def = t;
                tg.Changed += delegate
                {
                    try
                    {
                        if (tg.On)
                        {
                            if (def.NeedsAdmin && !Native.IsAdmin())
                            {
                                tg.On = false;
                                lblChanges.Text = "'" + def.Name + "' needs Pulse running as administrator";
                                lblChanges.ForeColor = Palette.Orange;
                                return;
                            }
                            def.Apply();
                            if (def.Check != null && !def.Check())
                            {
                                tg.On = false;
                                lblChanges.Text = "'" + def.Name + "' could not be applied on this PC";
                                lblChanges.ForeColor = Palette.Orange;
                            }
                            else lblChanges.Text = "Applied: " + def.Name;
                        }
                        else
                        {
                            def.Revert();
                            lblChanges.Text = "Reverted: " + def.Name;
                        }
                    }
                    catch (Exception ex)
                    {
                        lblChanges.Text = "Tweak failed: " + ex.Message;
                        lblChanges.ForeColor = Palette.Red;
                    }
                };
                row.Controls.Add(tg);
                toggles[t.Id] = tg;
                body.Controls.Add(row);
                y += 82;
            }
            foreach (Label l in sectionLabels)
            {
                FlatButton b = l.Tag as FlatButton;
                if (b != null) b.Style(b.Text == sec ? Palette.Accent : Palette.Card2, b.Text == sec ? Color.White : Palette.Text, 9f, true);
            }
        }

        private void RestoreAll()
        {
            int n = TweakStore.RestoreAll();
            try { GameModeExtra.RestoreBackgroundOnce(); GameModeExtra.ResetPriority("Roblox"); PowerCfg.RestoreOriginal(); GameModeService.Disable(); GammaService.Restore(); } catch { }
            lblChanges.Text = n > 0 ? "Restored " + n + " registry value(s) to their original state" : "Nothing in the registry backup — toggles reset";
            lblChanges.ForeColor = Palette.Green;
            ShowSection(current);
        }

        public void Tick() { }
    }
}
