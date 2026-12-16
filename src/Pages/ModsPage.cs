// language: C#, file: ModsPage.cs, target: Windows 10/11 (.NET Framework 4.8, csc)
// v3 Mods page: Roblox FastFlags editor (ClientAppSettings.json) with presets — finds every install.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Pulse
{
    public sealed partial class ModsPage : UserControl, IPage
    {
        private readonly MainForm host;
        private TextBox txtFlags;
        private Label lblInstall, lblPath, lblStatus;
        private string targetFile = "";
        private readonly List<RobloxInstall> installs = new List<RobloxInstall>();

        private static readonly string[][] Presets = new string[][]
        {
            new string[] { "Potato PC — max FPS", "{\n  \"DFIntTaskSchedulerTargetFps\": 9999,\n  \"FFlagDebugGraphicsPreferD3D11\": true,\n  \"FIntRenderShadowIntensity\": 0,\n  \"DFFlagDisableDPIScale\": true\n}" },
            new string[] { "Uncap FPS — 240 Hz", "{\n  \"DFIntTaskSchedulerTargetFps\": 240\n}" },
            new string[] { "Disable shadows", "{\n  \"FIntRenderShadowIntensity\": 0,\n  \"FFlagRenderShadowIntensityGuarantee\": false\n}" },
            new string[] { "Low RAM textures", "{\n  \"DFIntTextureQualityOverride\": 0,\n  \"FIntTextureCompositorLowResFactor\": 4\n}" },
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
            Ui.Header(this, "Mods", "FastFlags — engine flags written into Roblox's own settings file, with automatic backup.", 24, 12);

            CardPanel inst = Ui.Card(this, 20, 82, 900, 150);
            Label t = Draw.LabelOn("Roblox target", 20, 14, 300, 22, 11f, true, Palette.Text, Palette.Card);
            inst.Controls.Add(t);
            Label sub = Draw.LabelOn("Finds every Roblox, Froststrap, Bloxstrap and Voidstrap install — writes to the newest version plus the shared ClientSettings.", 20, 38, 820, 16, 8f, false, Palette.Sub, Palette.Card);
            inst.Controls.Add(sub);
            lblInstall = Draw.LabelOn("searching…", 20, 68, 620, 22, 9f, true, Palette.Text, Palette.Card);
            inst.Controls.Add(lblInstall);
            lblPath = Draw.LabelOn("", 20, 96, 620, 20, 7.5f, false, Palette.Faint, Palette.Card);
            lblPath.AutoEllipsis = true;
            inst.Controls.Add(lblPath);
            Ui.Button(inst, "Rescan", 750, 92, 130, 34, 9f, Palette.Card2, Palette.Text).Click += delegate { Rescan(); };
            Label note = Draw.LabelOn("Restart Roblox after applying flags.", 20, 122, 500, 16, 7.5f, false, Palette.Faint, Palette.Card);
            inst.Controls.Add(note);

            CardPanel ed = Ui.Card(this, 20, 246, 900, 450);
            Label eh = Draw.LabelOn("FFlag editor", 20, 14, 300, 22, 11f, true, Palette.Text, Palette.Card);
            ed.Controls.Add(eh);
            Label es = Draw.LabelOn("JSON object — each key is a flag name, each value is the flag value.", 20, 38, 700, 16, 8f, false, Palette.Sub, Palette.Card);
            ed.Controls.Add(es);

            txtFlags = new TextBox();
            txtFlags.Multiline = true;
            txtFlags.AcceptsReturn = true;
            txtFlags.ScrollBars = ScrollBars.Vertical;
            txtFlags.BackColor = Color.FromArgb(10, 15, 25);
            txtFlags.ForeColor = Palette.Text;
            txtFlags.BorderStyle = BorderStyle.None;
            txtFlags.Font = new Font("Consolas", 10.5f);
            txtFlags.SetBounds(20, 66, 860, 232);
            txtFlags.Text = "{\n  \"DFIntTaskSchedulerTargetFps\": 9999\n}";
            ed.Controls.Add(txtFlags);

            Ui.Button(ed, "Apply to Roblox", 20, 314, 170, 38, 9.5f, Palette.Accent, Color.White).Click += delegate { ApplyFlags(); };
            Ui.Button(ed, "Reload from disk", 200, 314, 150, 38, 9.5f, Palette.Card2, Palette.Text).Click += delegate { ReloadFlags(); };
            Ui.Button(ed, "Restore original", 360, 314, 150, 38, 9.5f, Palette.Card2, Palette.Text).Click += delegate { RestoreFlags(); };
            Ui.Button(ed, "Import .json", 640, 314, 116, 38, 9.5f, Palette.Card2, Palette.Text).Click += delegate { ImportFlags(); };
            Ui.Button(ed, "Export .json", 764, 314, 116, 38, 9.5f, Palette.Card2, Palette.Text).Click += delegate { ExportFlags(); };

            lblStatus = Draw.LabelOn("Nothing applied yet — changes take effect next time Roblox starts.", 20, 362, 860, 18, 8f, false, Palette.Sub, Palette.Card);
            ed.Controls.Add(lblStatus);

            Label qp = Draw.LabelOn("Quick presets", 20, 392, 200, 16, 7.4f, true, Palette.Faint, Palette.Card);
            ed.Controls.Add(qp);
            for (int i = 0; i < Presets.Length; i++)
            {
                int idx = i;
                FlatButton pb = Ui.Button(ed, Presets[i][0], 20 + i * 217, 412, 207, 30, 8f, Palette.Card2, Palette.Text);
                pb.Click += delegate
                {
                    txtFlags.Text = Presets[idx][1];
                    lblStatus.Text = "Preset loaded: " + Presets[idx][0] + " — press Apply to Roblox";
                    lblStatus.ForeColor = Palette.Accent2;
                };
            }

            Rescan();
        }

        private void Rescan()
        {
            installs.Clear();
            try { installs.AddRange(RobloxLocator.Detect()); } catch { }
            targetFile = RbxPaths.TargetFile();
            bool exists = targetFile.Length > 0 && File.Exists(targetFile);
            if (installs.Count == 0 && !Directory.Exists(Path.GetDirectoryName(targetFile)))
            {
                lblInstall.Text = "Roblox not found — install Roblox (or Froststrap/Bloxstrap) and press Rescan";
                lblInstall.ForeColor = Palette.Orange;
                lblPath.Text = "Expected under: " + RbxPaths.LocalRoot() + "\\Roblox";
                return;
            }
            if (installs.Count > 0) RobloxLocator.Selected = installs[0];
            lblInstall.Text = "● " + (installs.Count > 0 ? (installs.Count + " install(s) found — " + RobloxLocator.Selected) : "Roblox folder found");
            lblInstall.ForeColor = Palette.Green;
            lblPath.Text = (exists ? "Existing file: " : "Will create: ") + targetFile;
            ReloadFlags();
        }

        public void Tick() { }
    }
}
