// language: C#, file: ModsPage.cs, target: Windows 10/11 (.NET Framework 4.8, csc)
// Mods page: Roblox install detection + FastFlags editor (ClientAppSettings.json) with presets.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Pulse
{
    public sealed partial class ModsPage : UserControl, IPage
    {
        private readonly MainForm host;
        private TextBox txtFlags;
        private Label lblInstall, lblCount, lblStatus;
        private List<RobloxInstall> installs = new List<RobloxInstall>();

        private static readonly string[][] Presets = new string[][]
        {
            new string[] { "Potato PC (Max FPS)", "{\n  \"DFIntTaskSchedulerTargetFps\": 9999,\n  \"FFlagDebugGraphicsPreferD3D11\": true,\n  \"FIntRenderShadowIntensity\": 0,\n  \"DFFlagDisableDPIScale\": true\n}" },
            new string[] { "Uncap FPS (240 Hz)", "{\n  \"DFIntTaskSchedulerTargetFps\": 240\n}" },
            new string[] { "Disable Shadows", "{\n  \"FIntRenderShadowIntensity\": 0,\n  \"FFlagRenderShadowIntensityGuarantee\": false\n}" },
            new string[] { "Low RAM Textures", "{\n  \"DFIntTextureQualityOverride\": 0,\n  \"FIntTextureCompositorLowResFactor\": 4\n}" },
        };

        public ModsPage(MainForm host)
        {
            this.host = host;
            BackColor = Palette.Bg;
            SetBounds(0, 0, 940, 900);
            Build();
        }

        private void Build()
        {
            Ui.Header(this, "Mods", "FastFlags — engine flags written into Roblox's own settings file. Everything is backed up.", 20, 10);

            CardPanel inst = Ui.Card(this, 20, 68, 900, 132);
            Label t = Draw.Label("Roblox install", 18, 12, 300, 22, 10.5f, true, Palette.Text);
            t.BackColor = Palette.Card; inst.Controls.Add(t);
            Label sub = Draw.Label("Pulse finds every Roblox, Froststrap, Bloxstrap and Voidstrap version folder on this PC.", 18, 34, 700, 16, 8f, false, Palette.Sub);
            sub.BackColor = Palette.Card; inst.Controls.Add(sub);
            lblInstall = Draw.Label("searching…", 18, 62, 660, 22, 9f, true, Palette.Text);
            lblInstall.BackColor = Palette.Card; inst.Controls.Add(lblInstall);
            FlatButton btnFind = Ui.Button(inst, "Find again", 740, 58, 140, 32, 9f, Palette.Card2, Palette.Text);
            btnFind.Click += delegate { Rescan(); };
            lblCount = Draw.Label("", 18, 98, 860, 18, 8f, false, Palette.Sub);
            lblCount.BackColor = Palette.Card; inst.Controls.Add(lblCount);

            CardPanel ed = Ui.Card(this, 20, 212, 900, 440);
            Label eh = Draw.Label("FFlag Editor", 18, 12, 300, 22, 10.5f, true, Palette.Text);
            eh.BackColor = Palette.Card; ed.Controls.Add(eh);
            Label es = Draw.Label("Paste or import a flag manifest (JSON), then write it into the selected install's ClientSettings\\ClientAppSettings.json.", 18, 34, 800, 16, 8f, false, Palette.Sub);
            es.BackColor = Palette.Card; ed.Controls.Add(es);

            txtFlags = new TextBox();
            txtFlags.Multiline = true;
            txtFlags.AcceptsReturn = true;
            txtFlags.ScrollBars = ScrollBars.Vertical;
            txtFlags.BackColor = Palette.Card2;
            txtFlags.ForeColor = Palette.Text;
            txtFlags.BorderStyle = BorderStyle.FixedSingle;
            txtFlags.Font = new Font("Consolas", 10f);
            txtFlags.SetBounds(18, 62, 862, 240);
            txtFlags.Text = "{\n  \"DFIntTaskSchedulerTargetFps\": 9999\n}";
            ed.Controls.Add(txtFlags);

            FlatButton btnApply = Ui.Button(ed, "Apply to Roblox", 18, 314, 150, 36, 9f, Palette.Accent, Color.White);
            btnApply.Click += delegate { ApplyFlags(); };
            FlatButton btnReload = Ui.Button(ed, "Reload from disk", 176, 314, 140, 36, 9f, Palette.Card2, Palette.Text);
            btnReload.Click += delegate { ReloadFlags(); };
            FlatButton btnRestore = Ui.Button(ed, "Restore original", 324, 314, 130, 36, 9f, Palette.Card2, Palette.Text);
            btnRestore.Click += delegate { RestoreFlags(); };
            FlatButton btnExport = Ui.Button(ed, "Export .json", 620, 314, 122, 36, 9f, Palette.Card2, Palette.Text);
            btnExport.Click += delegate { ExportFlags(); };
            FlatButton btnImport = Ui.Button(ed, "Import .json", 750, 314, 130, 36, 9f, Palette.Card2, Palette.Text);
            btnImport.Click += delegate { ImportFlags(); };

            lblStatus = Draw.Label("Nothing applied yet. Changes take effect next time Roblox starts.", 18, 364, 862, 18, 8f, false, Palette.Sub);
            lblStatus.BackColor = Palette.Card; ed.Controls.Add(lblStatus);
            Label note = Draw.Label("Quick presets", 18, 392, 300, 16, 7.5f, true, Palette.Sub);
            note.BackColor = Palette.Card; ed.Controls.Add(note);
            for (int i = 0; i < Presets.Length; i++)
            {
                int idx = i;
                FlatButton pb = Ui.Button(ed, Presets[i][0], 18 + i * 222, 414, 212, 30, 8f, Palette.Card2, Palette.Text);
                pb.Click += delegate { txtFlags.Text = Presets[idx][1]; lblStatus.Text = "Preset loaded: " + Presets[idx][0] + " — press Apply to Roblox"; };
            }

            Rescan();
        }

        private void Rescan()
        {
            installs = RobloxLocator.Detect();
            if (installs.Count == 0)
            {
                lblInstall.Text = "No Roblox install found — install Roblox (or Froststrap/Bloxstrap) and press Find again";
                lblInstall.ForeColor = Palette.Orange;
                lblCount.Text = "";
                return;
            }
            RobloxLocator.Selected = installs[0];
            lblInstall.Text = "Selected: " + RobloxLocator.Selected.ToString();
            lblInstall.ForeColor = Palette.Green;
            lblCount.Text = "Found " + installs.Count + " version folder(s); using the newest — " + RobloxLocator.Selected.VersionDir;
            ReloadFlags();
        }

        public void Tick() { }
    }
}
