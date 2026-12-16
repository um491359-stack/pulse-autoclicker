// language: C#, file: CombatPageLower.cs, target: Windows 10/11 (.NET Framework 4.8, csc)
// v3 Combat partial: helpers, button/range/duty wiring, presets card.
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Pulse
{
    public sealed partial class CombatPage
    {
        private Label AddOnR(Control c, string text, int x, int y, float size, bool bold, Color fore)
        {
            Label l = Draw.LabelOn(text, x, y, 360, (int)(size * 2.6f), size, bold, fore, c.BackColor);
            c.Controls.Add(l);
            return l;
        }

        private void SetButton(int idx)
        {
            buttonSel = idx;
            host.Click.Engine.Button = idx;
            FlatButton[] arr = new FlatButton[] { btnLeft, btnRight, btnMiddle };
            for (int i = 0; i < 3; i++)
            {
                if (i == idx) arr[i].SetGradient(Palette.Accent, Palette.Accent2, Color.White, 9f, true);
                else arr[i].Style(Palette.Card2, Palette.Text, 9f, true);
                arr[i].Radius = 9;
                arr[i].Invalidate();
            }
        }

        private void UpdateRange()
        {
            double mn = (double)numMin.Value, mx = (double)numMax.Value;
            host.Click.Engine.CpsMin = mn;
            host.Click.Engine.CpsMax = mx;
            rangeMode = true;
            host.Click.Engine.Randomize = true;
            host.Click.Engine.CpsMax = mx;
            if (segMode.Index != 1) segMode.SetIndex(1, false);
            hostExact.Visible = false;
            hostRange.Visible = true;
            lblSpeedVal.Text = mn.ToString("0") + "–" + mx.ToString("0");
            UpdateDutyCaption();
        }

        private void SetRange(bool on)
        {
            rangeMode = on;
            hostExact.Visible = !on;
            hostRange.Visible = on;
            host.Click.Engine.Randomize = on;
            if (on)
            {
                host.Click.Engine.CpsMin = (double)numMin.Value;
                host.Click.Engine.CpsMax = (double)numMax.Value;
                lblSpeedVal.Text = ((double)numMin.Value).ToString("0") + "–" + ((double)numMax.Value).ToString("0");
                segMode.SetIndex(1, false);
            }
            else
            {
                host.Click.Engine.CpsMin = cpsValue;
                host.Click.Engine.CpsMax = cpsValue;
                lblSpeedVal.Text = cpsValue >= 100 ? cpsValue.ToString("0") : cpsValue.ToString("0.##");
                numExact.Value = (decimal)Math.Max(1, Math.Min(500, cpsValue));
                segMode.SetIndex(0, false);
            }
            UpdateDutyCaption();
        }

        private void UpdateDutyCaption()
        {
            double cps = rangeMode ? (double)numMax.Value : cpsValue;
            if (cps < 0.5) cps = 0.5;
            double period = 1000.0 / cps;
            double down = period * dutyValue / 100.0;
            lblDutyCap.Text = "down " + down.ToString("0.0") + " ms  ·  up " + (period - down).ToString("0.0") + " ms";
            lblDutyCap.ForeColor = down < 2.0 && cps > 40 ? Palette.Orange : Palette.Sub;
            if (lblHint != null) lblHint.Text = host.Click.HotkeyName + " · " + (host.Click.HoldMode ? "Hold" : "Toggle");
        }

        private void UpdateHint()
        {
            lblHint.Text = host.Click.HotkeyName + " · " + (host.Click.HoldMode ? "Hold" : "Toggle");
            btnHotkey.Text = host.Click.HotkeyName + " — change";
        }

        private void BuildPresets()
        {
            CardPanel pre = Ui.Card(this, 20, 616, 900, 150);
            Label pt = Draw.LabelOn("Presets", 20, 12, 200, 22, 11f, true, Palette.Text, Palette.Card);
            pre.Controls.Add(pt);
            Label pd = Draw.LabelOn("Save your clicker setups — stored locally in presets.txt", 90, 15, 460, 18, 8f, false, Palette.Faint, Palette.Card);
            pre.Controls.Add(pd);

            cbPresets = new ComboBox();
            cbPresets.DropDownStyle = ComboBoxStyle.DropDownList;
            cbPresets.FlatStyle = FlatStyle.Flat;
            cbPresets.BackColor = Palette.Card2;
            cbPresets.ForeColor = Palette.Text;
            cbPresets.Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);
            cbPresets.SetBounds(20, 52, 300, 30);
            pre.Controls.Add(cbPresets);

            Ui.Button(pre, "Load", 332, 50, 86, 32, 9f, Palette.Accent, Color.White).Click += delegate { LoadPreset(); };
            Ui.Button(pre, "Delete", 424, 50, 86, 32, 9f, Palette.Card2, Palette.Red).Click += delegate { DeletePreset(); };

            txtName = new TextBox();
            txtName.BackColor = Palette.Card2;
            txtName.ForeColor = Palette.Text;
            txtName.BorderStyle = BorderStyle.FixedSingle;
            txtName.Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);
            txtName.SetBounds(540, 52, 220, 30);
            pre.Controls.Add(txtName);
            Ui.Button(pre, "Save preset", 770, 50, 110, 32, 9f, Palette.Card2, Palette.Text).Click += delegate { SavePreset(); };
            Label pn = Draw.LabelOn("Leave the name blank to overwrite the selected preset.", 540, 90, 340, 16, 7.5f, false, Palette.Faint, Palette.Card);
            pre.Controls.Add(pn);
            Label pr = Draw.LabelOn("Presets keep: speed mode, CPS, range limits, duty, mouse button, activation, hotkey.", 20, 94, 500, 16, 7.5f, false, Palette.Faint, Palette.Card);
            pre.Controls.Add(pr);
        }
    }
}
