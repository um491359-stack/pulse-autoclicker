// language: C#, file: UtilityPage.cs, target: Windows 10/11 (.NET Framework 4.8, csc)
// Utility page: resolution presets + custom size + fit Roblox + brightness/grades.
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Pulse
{
    public sealed partial class UtilityPage : UserControl, IPage
    {
        private readonly MainForm host;
        private int selW, selH, selHz = 60;
        private Label lblStatus, lblBright, lblGradeInfo;
        private NumericUpDown numW, numH;
        private FlatButton[] presetBtns;
        private static readonly int[][] Picks = new int[][]
        {
            new int[] { 1920, 1080 }, new int[] { 1440, 1080 }, new int[] { 1280, 960 },
            new int[] { 1280, 1024 }, new int[] { 1600, 900 }, new int[] { 1280, 720 },
        };
        private static readonly string[] PickNames = new string[] { "Native\n1920 × 1080", "4:3 stretched\n1440 × 1080", "4:3 low\n1280 × 960", "5:4 stretched\n1280 × 1024", "16:9 lower\n1600 × 900", "16:9 low\n1280 × 720" };

        public UtilityPage(MainForm host)
        {
            this.host = host;
            BackColor = Palette.Bg;
            SetBounds(0, 0, 940, 900);
            BuildRes();
            BuildBright();
        }

        private Label On(Control c, string text, int x, int y, int w, int h, float sz, bool bold, Color fore)
        {
            Label l = Draw.LabelOn(text, x, y, w, h, sz, bold, fore, c.BackColor);
            c.Controls.Add(l);
            return l;
        }

        private string ScreenNow()
        {
            return DisplayService.CurrentHz() + " Hz · current " + Native.GetSystemMetrics(0) + " × " + Native.GetSystemMetrics(1);
        }

        private void BuildRes()
        {
            Ui.Header(this, "Utility", "Resolution, brightness and colour grade tools.", 20, 10);
            CardPanel res = Ui.Card(this, 20, 68, 900, 372);
            On(res, "Resolution", 18, 12, 300, 22, 10.5f, true, Palette.Text);
            On(res, "Stretched resolutions and custom sizes for Roblox. Pulse switches your screen and puts it back after.", 18, 34, 800, 16, 8f, false, Palette.Sub);
            On(res, "ROBLOX RUNS AT", 18, 62, 200, 14, 7f, true, Palette.Sub);
            On(res, ScreenNow(), 18, 80, 500, 26, 14f, true, Palette.Text);

            On(res, "QUICK PICKS", 18, 118, 200, 14, 7f, true, Palette.Sub);
            presetBtns = new FlatButton[Picks.Length];
            for (int i = 0; i < Picks.Length; i++)
            {
                int idx = i;
                FlatButton b = Ui.Button(res, PickNames[i], 18 + i * 146, 138, 138, 56, 8.5f, Palette.Card2, Palette.Text);
                b.Click += delegate { PickPreset(idx); };
                presetBtns[i] = b;
            }

            On(res, "Size", 18, 210, 120, 18, 8.5f, false, Palette.Sub);
            numW = Num(res, 18, 236, 90, 28, 640, 3840, selW == 0 ? 1440 : selW);
            numH = Num(res, 118, 236, 90, 28, 480, 2400, selH == 0 ? 1080 : selH);
            FlatButton btnUse = Ui.Button(res, "Use size", 220, 236, 90, 28, 8.5f, Palette.Accent, Color.White);
            btnUse.Click += delegate { selW = (int)numW.Value; selH = (int)numH.Value; lblStatus.Text = "Selected " + selW + " × " + selH; };
            FlatButton btnApply = Ui.Button(res, "Apply resolution", 320, 236, 130, 28, 8.5f, Palette.Accent, Color.White);
            btnApply.Click += delegate { ApplyResolution(); };
            FlatButton btnNormal = Ui.Button(res, "Back to normal", 460, 236, 130, 28, 8.5f, Palette.Card2, Palette.Text);
            btnNormal.Click += delegate { DisplayService.Restore(); lblStatus.Text = "Restored your original resolution"; };
            FlatButton btnFit = Ui.Button(res, "Fit Roblox to screen", 600, 236, 160, 28, 8.5f, Palette.Card2, Palette.Text);
            btnFit.Click += delegate { lblStatus.Text = DisplayService.FitRobloxToScreen() ? "Roblox window fitted to the screen" : "Roblox window not found"; };

            lblStatus = On(res, "Pick a size. Restored automatically when you leave Pulse.", 18, 286, 800, 18, 8f, false, Palette.Sub);
            On(res, "Black bars still there? Set your GPU scaling to full screen in the NVIDIA / AMD driver, then run Roblox in fullscreen (F11).", 18, 312, 860, 32, 8f, false, Palette.Sub);
        }

        private NumericUpDown Num(Control p, int x, int y, int w, int h, int lo, int hi, int val)
        {
            NumericUpDown n = new NumericUpDown();
            n.Minimum = lo; n.Maximum = hi; n.Value = Math.Max(lo, Math.Min(hi, val));
            n.BackColor = Palette.Card2; n.ForeColor = Palette.Text;
            n.BorderStyle = BorderStyle.FixedSingle;
            n.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            n.SetBounds(x, y, w, h);
            n.TextAlign = HorizontalAlignment.Center;
            p.Controls.Add(n);
            return n;
        }

        private void PickPreset(int i)
        {
            selW = Picks[i][0]; selH = Picks[i][1];
            numW.Value = selW; numH.Value = selH;
            for (int k = 0; k < presetBtns.Length; k++)
            {
                if (k == i) presetBtns[k].Style(Palette.Accent, Color.White, 8.5f, true);
                else presetBtns[k].Style(Palette.Card2, Palette.Text, 8.5f, true);
                presetBtns[k].Invalidate();
            }
            lblStatus.Text = "Selected " + selW + " × " + selH + " — press Apply resolution";
        }

        private void ApplyResolution()
        {
            int w = (int)numW.Value, h = (int)numH.Value;
            int rc = DisplayService.Apply(w, h, DisplayService.CurrentHz());
            lblStatus.Text = rc == 0 ? "Applied " + w + " × " + h + " — will restore when you close Pulse" : "Windows refused the mode (code " + rc + ")";
        }

        public void Tick() { }
    }
}
