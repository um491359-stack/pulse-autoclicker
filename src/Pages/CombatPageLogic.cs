// language: C#, file: CombatPageLogic.cs, target: Windows 10/11 (.NET Framework 4.8, csc)
// CombatPage partial: wiring state between controls and the engine, tick.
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
            host.Click.Engine.CpsMin = cpsValue;
            host.Click.Engine.CpsMax = cpsValue;
            host.Click.Engine.Duty = dutyValue;
            host.Click.Engine.Button = 0;
            lblDutyVal.Text = dutyValue.ToString("0.0") + "%";
            UpdateDutyCaption();
            UpdateHint();
            LoadPresetList();
        }

        private void SetButton(int idx)
        {
            buttonSel = idx;
            host.Click.Engine.Button = idx;
            FlatButton[] arr = new FlatButton[] { btnLeft, btnRight, btnMiddle };
            for (int i = 0; i < 3; i++)
            {
                if (i == idx) arr[i].Style(Palette.Accent, Color.White, 9f, true);
                else arr[i].Style(Palette.Card2, Palette.Text, 9f, true);
                arr[i].Invalidate();
            }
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
                lblSpeedVal.Text = cpsValue.ToString("0.00");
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
            lblDutyCap.Text = "down " + down.ToString("0.0") + " ms · up " + (period - down).ToString("0.0") + " ms";
            if (cbPresets != null) lblHint.Text = host.Click.HotkeyName + " · " + (host.Click.HoldMode ? "Hold" : "Toggle");
        }

        private void UpdateHint()
        {
            lblHint.Text = host.Click.HotkeyName + " · " + (host.Click.HoldMode ? "Hold" : "Toggle");
            btnHotkey.Text = host.Click.HotkeyName + " — change";
        }

        public void Tick()
        {
            if (host.Click.JustCaptured)
            {
                host.Click.JustCaptured = false;
                UpdateHint();
            }
            if (host.Click.Capturing && btnHotkey.Text.IndexOf("press a key") < 0)
                btnHotkey.Text = "press a key or mouse button…  (Esc cancels)";

            bool run = host.Click.Engine.Run;
            if (run)
            {
                lblCps.Text = host.Click.Engine.Measured.ToString("0.00");
                lblState.Text = "CLICKING";
                lblState.BackColor = Color.FromArgb(18, 74, 52);
                lblState.ForeColor = Palette.Green;
            }
            else
            {
                lblCps.Text = (rangeMode ? ((double)numMin.Value + (double)numMax.Value) / 2.0 : cpsValue).ToString("0.00");
                lblState.Text = "IDLE";
                lblState.BackColor = Palette.Card2;
                lblState.ForeColor = Palette.Sub;
            }
            lblClicks.Text = host.Click.Engine.Clicks + (host.Click.Engine.Clicks == 1 ? " click" : " clicks");

            string btnText = run ? "■  Stop clicking" : "▶  Start clicking";
            if (btnText != lastBtn)
            {
                lastBtn = btnText;
                btnStart.Text = btnText;
                if (run) btnStart.Style(Palette.Red, Color.White, 11f, true);
                else btnStart.Style(Palette.Accent, Color.White, 11f, true);
            }
        }
    }
}
