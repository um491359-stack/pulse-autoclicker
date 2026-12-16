// language: C#, file: CombatPageLogic.cs, target: Windows 10/11 (.NET Framework 4.8, csc)
// v3 CombatPage partial: initial state + live tick.
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Pulse
{
    public sealed partial class CombatPage
    {
        private ComboBox cbPresets;
        private TextBox txtName;

        private void ApplyInitial()
        {
            SetButton(0);
            SetRange(false);
            segMode.SetIndex(0, false);
            segAct.SetIndex(0, false);
            segAct.Changed += delegate
            {
                host.Click.HoldMode = segAct.Index == 1;
                if (!host.Click.HoldMode) host.Click.Engine.Run = false;
                UpdateHint();
            };
            host.Click.Engine.CpsMin = cpsValue;
            host.Click.Engine.CpsMax = cpsValue;
            host.Click.Engine.Duty = dutyValue;
            host.Click.Engine.Button = 0;
            host.Click.Engine.RobloxOnly = tglRoblox.On;
            lblDutyVal.Text = dutyValue.ToString("0.0") + "%";
            tglRoblox.On = host.Click.Engine.RobloxOnly;
            UpdateDutyCaption();
            UpdateHint();
            LoadPresetList();
        }

        public void Tick()
        {
            if (host.Click.JustCaptured)
            {
                host.Click.JustCaptured = false;
                UpdateHint();
            }
            if (host.Click.Capturing)
            {
                if (btnHotkey.Text.IndexOf("press a key") < 0) btnHotkey.Text = "press a key or mouse button…  (Esc cancels)";
            }
            else if (btnHotkey.Text.IndexOf("press a key") >= 0)
            {
                UpdateHint();
            }

            bool run = host.Click.Engine.Run;
            if (run)
            {
                double m = host.Click.Engine.Measured;
                lblCps.Text = m > 0 ? m.ToString("0.00") : (rangeMode ? ((double)numMin.Value + (double)numMax.Value) / 2.0 : cpsValue).ToString("0.00");
                lblState.Text = "CLICKING";
                lblState.BackColor = Color.FromArgb(14, 54, 40);
                lblState.ForeColor = Palette.Green;
            }
            else
            {
                lblCps.Text = (rangeMode ? ((double)numMin.Value + (double)numMax.Value) / 2.0 : cpsValue).ToString("0.00");
                lblState.Text = "IDLE";
                lblState.BackColor = Palette.Card2;
                lblState.ForeColor = Palette.Sub;
            }
            lblState.Invalidate();
            lblClicks.Text = host.Click.Engine.Clicks.ToString("N0") + (host.Click.Engine.Clicks == 1 ? " click" : " clicks");

            string btnText = run ? "■  Stop clicking" : "▶  Start clicking";
            if (btnText != lastBtn)
            {
                lastBtn = btnText;
                btnStart.Text = btnText;
                btnStart.Radius = 9;
                if (run) btnStart.SetGradient(Color.FromArgb(220, 72, 100), Palette.Red, Color.White, 10f, true);
                else btnStart.UseAccent(Color.White, 10f, true);
                btnStart.Invalidate();
            }
        }
    }
}
