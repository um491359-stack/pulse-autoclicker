// language: C#, file: UtilityPageBright.cs, target: Windows 10/11 (.NET Framework 4.8, csc)
// Utility page partial: brightness slider, grade tiles, shader-style overlay gamma (all reversible).
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Pulse
{
    public sealed partial class UtilityPage
    {
        private PulseSlider sldBright;
        private PulseToggle tglGradeOn, tglOnlyRoblox;
        private static readonly Color[] GradeColors = new Color[]
        {
            Color.FromArgb(200, 200, 200), Color.FromArgb(230, 90, 160), Color.FromArgb(80, 200, 220),
            Color.FromArgb(240, 150, 60), Color.FromArgb(250, 190, 70), Color.FromArgb(90, 150, 240),
            Color.FromArgb(200, 140, 90), Color.FromArgb(120, 120, 120), Color.FromArgb(200, 160, 240),
        };

        private void BuildBright()
        {
            CardPanel br = Ui.Card(this, 20, 452, 900, 160);
            On(br, "Brightness", 18, 12, 300, 22, 10.5f, true, Palette.Text);
            On(br, "10% – 200%. Restores your normal level when you close Pulse.", 18, 34, 500, 16, 8f, false, Palette.Sub);
            lblBright = On(br, "100%", 18, 58, 120, 34, 18f, true, Palette.Text);
            sldBright = new PulseSlider();
            sldBright.Min = 10; sldBright.Max = 200; sldBright.Value = 100;
            sldBright.SetBounds(130, 62, 540, 28);
            sldBright.ValueChanged += delegate
            {
                GammaService.BrightnessPct = (int)Math.Round(sldBright.Value);
                GammaService.Enabled = true;
                lblBright.Text = GammaService.BrightnessPct + "%";
                GammaService.ForceRefresh();
            };
            br.Controls.Add(sldBright);
            On(br, "Applies over the whole display while Pulse runs.", 130, 96, 540, 16, 7.5f, false, Palette.Sub);
            On(br, "Gamma ramp is purely software — no monitor settings are changed.", 130, 118, 540, 16, 7.5f, false, Palette.Sub);

            CardPanel gr = Ui.Card(this, 20, 624, 900, 236);
            On(gr, "Colour grades", 18, 12, 300, 22, 10.5f, true, Palette.Text);
            On(gr, "Shader-style looks via display gamma. Every grade is undone when you switch it off.", 18, 34, 800, 16, 8f, false, Palette.Sub);
            tglGradeOn = Ui.Toggle(gr, 662, 26, false, delegate
            {
                GammaService.Enabled = tglGradeOn.On;
                if (!tglGradeOn.On) GammaService.Restore(); else GammaService.ForceRefresh();
                lblGradeInfo.Text = tglGradeOn.On ? "Grade active: " + GammaService.Grades[GammaService.GradeIndex].Name : "Grades off — normal display";
            });
            On(gr, "Turn on", 580, 28, 70, 20, 8.5f, false, Palette.Text);
            tglOnlyRoblox = Ui.Toggle(gr, 840, 26, true, delegate
            {
                GammaService.OnlyRoblox = tglOnlyRoblox.On;
                GammaService.ForceRefresh();
            });
            On(gr, "Only while Roblox is in front", 630, 76, 200, 20, 8.5f, false, Palette.Text);
            tglOnlyRoblox.Location = new Point(840, 74);

            for (int i = 0; i < GammaService.Grades.Length; i++)
            {
                int idx = i;
                GammaService.Grade g = GammaService.Grades[i];
                FlatButton b = new FlatButton();
                b.Text = g.Name + "\n" + g.Sub.Split(',')[0];
                b.SetBounds(18 + (i % 5) * 172, 92 + (i / 5) * 62, 164, 54);
                b.Style(Palette.Card2, Palette.Text, 8.5f, true);
                b.TextAlign = ContentAlignment.MiddleLeft;
                b.FlatAppearance.BorderSize = 1;
                b.FlatAppearance.BorderColor = GradeColors[i];
                Draw.RoundControl(b, 8);
                int slot = i;
                b.Click += delegate
                {
                    GammaService.GradeIndex = idx;
                    GammaService.Enabled = true;
                    tglGradeOn.On = true;
                    GammaService.ForceRefresh();
                    lblGradeInfo.Text = "Grade active: " + g.Name + " — " + g.Sub;
                    for (int k = 0; k < gr.Controls.Count; k++)
                    {
                        FlatButton fb = gr.Controls[k] as FlatButton;
                        if (fb != null) fb.FlatAppearance.BorderColor = slot == 0 ? Palette.Accent : Palette.Line;
                    }
                    b.FlatAppearance.BorderColor = Palette.Accent;
                };
                gr.Controls.Add(b);
            }
            lblGradeInfo = On(gr, "Grades off — normal display", 18, 196, 800, 18, 8f, false, Palette.Sub);
        }
    }
}
