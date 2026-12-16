// language: C#, file: CombatPage.cs, target: Windows 10/11 (.NET Framework 4.8, csc)
// Combat page: the autoclicker — speed, duty, button, activation, hotkey, presets.
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Pulse
{
    public sealed partial class CombatPage : UserControl, IPage
    {
        private readonly MainForm host;
        private Label lblCps, lblState, lblClicks, lblSpeedVal, lblDutyVal, lblDutyCap, lblHint;
        private PulseSlider sldSpeed, sldDuty;
        private NumericUpDown numMin, numMax;
        private Panel hostExact, hostRange;
        private Segmented segMode, segAct;
        private FlatButton btnLeft, btnRight, btnMiddle, btnHotkey;
        private FlatButton btnStart;
        private bool rangeMode;
        private int buttonSel;
        private double cpsValue = 12.0, dutyValue = 20.0;
        private string lastBtn = "";

        public CombatPage(MainForm host)
        {
            this.host = host;
            SetBounds(0, 0, 940, 900);
            BackColor = Palette.Bg;
            Build();
        }

        private void Build()
        {
            Ui.Header(this, "Combat", "Set it up, then start with your hotkey.", 20, 10);
            lblHint = Draw.Label("Mouse 5 · Toggle", 660, 18, 250, 20, 9f, false, Palette.Sub);
            lblHint.TextAlign = ContentAlignment.MiddleRight;
            Controls.Add(lblHint);

            CardPanel status = Ui.Card(this, 20, 68, 900, 96);
            lblCps = Draw.Label("12.00", 18, 14, 240, 44, 26f, true, Palette.Text);
            lblCps.BackColor = Palette.Card;
            status.Controls.Add(lblCps);
            Label cap = Draw.Label("measured clicks per second", 18, 58, 240, 16, 8f, false, Palette.Sub);
            cap.BackColor = Palette.Card;
            status.Controls.Add(cap);
            lblState = Draw.LabelOn("IDLE", 18, 14, 110, 24, 8f, true, Palette.Sub, Palette.Card2);
            lblState.TextAlign = ContentAlignment.MiddleCenter;
            status.Controls.Add(lblState);
            lblClicks = Draw.LabelOn("0 clicks", 18, 44, 110, 20, 8.5f, false, Palette.Text, Palette.Card);
            status.Controls.Add(lblClicks);
            btnStart = Ui.Button(status, "▶  Start clicking", 690, 20, 190, 56, 11f, Palette.Accent, Color.White);
            btnStart.Click += delegate { host.Click.Engine.Run = !host.Click.Engine.Run; };

            // speed
            CardPanel speed = Ui.Card(this, 20, 176, 440, 168);
            AddOn(speed, "Click speed", 18, 12, 10f, true, Palette.Text);
            AddOn(speed, "clicks per second", 18, 32, 8f, false, Palette.Sub);
            lblSpeedVal = AddOnR(speed, "12.00", 18, 48, 22f, true, Palette.Text);
            AddOn(speed, "CPS", 128, 62, 8f, true, Palette.Sub);
            segMode = new Segmented("Exact", "Range", 130, 28);
            segMode.SetBounds(292, 54, 130, 28);
            segMode.Changed += delegate { SetRange(segMode.Index == 1); };
            speed.Controls.Add(segMode);

            hostExact = new Panel();
            hostExact.SetBounds(18, 96, 404, 56);
            hostExact.BackColor = Palette.Card;
            sldSpeed = new PulseSlider();
            sldSpeed.Min = 1; sldSpeed.Max = 500; sldSpeed.Value = 12;
            sldSpeed.SetBounds(0, 2, 404, 28);
            sldSpeed.ValueChanged += delegate
            {
                cpsValue = Math.Round(sldSpeed.Value, 2);
                host.Click.Engine.CpsMin = cpsValue;
                host.Click.Engine.CpsMax = cpsValue;
                lblSpeedVal.Text = cpsValue.ToString("0.00");
                UpdateDutyCaption();
            };
            hostExact.Controls.Add(sldSpeed);
            speed.Controls.Add(hostExact);

            hostRange = new Panel();
            hostRange.SetBounds(18, 96, 404, 56);
            hostRange.BackColor = Palette.Card;
            hostRange.Visible = false;
            numMin = Num(0, 4, 196, 30, 1, 500, 8);
            numMax = Num(204, 4, 196, 30, 1, 500, 18);
            numMin.ValueChanged += delegate
            {
                if (numMax.Value < numMin.Value) numMax.Value = numMin.Value;
                host.Click.Engine.CpsMin = (double)numMin.Value;
                host.Click.Engine.CpsMax = (double)numMax.Value;
                host.Click.Engine.Randomize = true;
                lblSpeedVal.Text = ((double)numMin.Value).ToString("0") + "–" + ((double)numMax.Value).ToString("0");
                UpdateDutyCaption();
            };
            numMax.ValueChanged += delegate
            {
                if (numMin.Value > numMax.Value) numMin.Value = numMax.Value;
                host.Click.Engine.CpsMin = (double)numMin.Value;
                host.Click.Engine.CpsMax = (double)numMax.Value;
                lblSpeedVal.Text = ((double)numMin.Value).ToString("0") + "–" + ((double)numMax.Value).ToString("0");
                UpdateDutyCaption();
            };
            hostRange.Controls.Add(numMin);
            hostRange.Controls.Add(numMax);
            speed.Controls.Add(hostRange);

            BuildRight();
            BuildLower();
            ApplyInitial();
        }
    }
}
