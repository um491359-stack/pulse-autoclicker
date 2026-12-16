// language: C#, file: CombatPage.cs, target: Windows 10/11 (.NET Framework 4.8, csc)
// v3 Combat page: Roblox-ready autoclicker — speed, duty, button, activation, hotkey, presets.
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
        private NumericUpDown numExact, numMin, numMax;
        private Panel hostExact, hostRange;
        private Segmented segMode, segAct;
        private FlatButton btnLeft, btnRight, btnMiddle, btnHotkey, btnStart;
        private PulseToggle tglRoblox;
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
            ApplyInitial();
        }

        private NumericUpDown Num(int x, int y, int w, decimal min, decimal max, decimal val)
        {
            NumericUpDown n = new NumericUpDown();
            n.Minimum = min; n.Maximum = max; n.Value = val;
            n.SetBounds(x, y, w, 30);
            n.BackColor = Palette.Card2;
            n.ForeColor = Palette.Text;
            n.BorderStyle = BorderStyle.FixedSingle;
            n.Font = new Font("Segoe UI", 11f, FontStyle.Bold);
            n.TextAlign = HorizontalAlignment.Center;
            return n;
        }

        private void Build()
        {
            Ui.Header(this, "Combat", "Autoclicker tuned for Roblox — exact or ranged CPS, duty cycle, mouse button, hotkey, presets.", 24, 12);

            // status strip
            CardPanel strip = Ui.Card(this, 20, 82, 900, 76);
            lblState = Draw.LabelOn("IDLE", 18, 24, 86, 28, 8.5f, true, Palette.Sub, Palette.Card2);
            lblState.TextAlign = ContentAlignment.MiddleCenter;
            Draw.RoundControl(lblState, 14);
            strip.Controls.Add(lblState);
            lblCps = Draw.LabelOn("12.00", 122, 8, 150, 40, 22f, true, Palette.Text, Palette.Card);
            strip.Controls.Add(lblCps);
            Label cap = Draw.LabelOn("clicks per second", 124, 46, 180, 18, 7.6f, false, Palette.Faint, Palette.Card);
            strip.Controls.Add(cap);
            lblClicks = Draw.LabelOn("0 clicks", 380, 22, 200, 32, 11f, true, Palette.Sub, Palette.Card);
            lblClicks.TextAlign = ContentAlignment.MiddleRight;
            strip.Controls.Add(lblClicks);
            btnStart = Ui.Button(strip, "▶  Start clicking", 640, 16, 242, 44, 10f, Palette.Accent, Color.White);
            btnStart.Click += delegate { host.SetClickRun(!host.Click.Engine.Run); };

            // speed
            CardPanel speed = Ui.Card(this, 20, 172, 440, 216);
            Label st = Draw.LabelOn("Click speed", 20, 14, 300, 22, 11f, true, Palette.Text, Palette.Card);
            speed.Controls.Add(st);
            lblSpeedVal = Draw.LabelOn("12.00", 20, 38, 180, 44, 25f, true, Palette.Text, Palette.Card);
            speed.Controls.Add(lblSpeedVal);
            Label unit = Draw.LabelOn("CPS", 168, 58, 60, 18, 8.5f, true, Palette.Sub, Palette.Card);
            speed.Controls.Add(unit);
            sldSpeed = new PulseSlider();
            sldSpeed.Min = 1; sldSpeed.Max = 500; sldSpeed.Value = 12;
            sldSpeed.SetBounds(20, 92, 400, 28);
            sldSpeed.ValueChanged += delegate
            {
                cpsValue = sldSpeed.Value;
                if (!rangeMode)
                {
                    host.Click.Engine.CpsMin = cpsValue;
                    host.Click.Engine.CpsMax = cpsValue;
                    lblSpeedVal.Text = cpsValue >= 100 ? cpsValue.ToString("0") : cpsValue.ToString("0.##");
                }
                UpdateDutyCaption();
            };
            speed.Controls.Add(sldSpeed);

            segMode = new Segmented("Exact", "Range", 230, 30);
            segMode.SetBounds(20, 128, 230, 30);
            segMode.Changed += delegate { SetRange(segMode.Index == 1); };
            speed.Controls.Add(segMode);

            hostExact = new Panel();
            hostExact.SetBounds(266, 124, 150, 36);
            hostExact.BackColor = Palette.Card;
            numExact = Num(26, 2, 100, 1, 500, 12);
            numExact.ValueChanged += delegate
            {
                cpsValue = (double)numExact.Value;
                sldSpeed.Value = cpsValue;
                host.Click.Engine.CpsMin = cpsValue;
                host.Click.Engine.CpsMax = cpsValue;
                lblSpeedVal.Text = cpsValue >= 100 ? cpsValue.ToString("0") : cpsValue.ToString("0.##");
                UpdateDutyCaption();
            };
            hostExact.Controls.Add(numExact);
            speed.Controls.Add(hostExact);

            hostRange = new Panel();
            hostRange.SetBounds(266, 124, 150, 36);
            hostRange.BackColor = Palette.Card;
            numMin = Num(0, 2, 62, 1, 500, 5);
            numMax = Num(78, 2, 62, 1, 500, 20);
            numMin.ValueChanged += delegate { UpdateRange(); };
            numMax.ValueChanged += delegate
            {
                if (numMax.Value <= numMin.Value) numMax.Value = Math.Min(500, numMin.Value + 1);
                UpdateRange();
            };
            Label dash = Draw.LabelOn("–", 63, 4, 14, 26, 11f, true, Palette.Sub, Palette.Card);
            dash.TextAlign = ContentAlignment.MiddleCenter;
            hostRange.Controls.Add(numMin); hostRange.Controls.Add(dash); hostRange.Controls.Add(numMax);
            hostRange.Visible = false;
            speed.Controls.Add(hostRange);
            Label sn = Draw.LabelOn("Speed follows your slider in exact mode. Range randomizes every click.", 20, 178, 400, 16, 7.5f, false, Palette.Faint, Palette.Card);
            speed.Controls.Add(sn);

            // duty
            CardPanel duty = Ui.Card(this, 472, 172, 448, 216);
            Label dt = Draw.LabelOn("Duty cycle", 20, 14, 300, 22, 11f, true, Palette.Text, Palette.Card);
            duty.Controls.Add(dt);
            lblDutyVal = Draw.LabelOn("20.0%", 20, 38, 160, 44, 25f, true, Palette.Text, Palette.Card);
            duty.Controls.Add(lblDutyVal);
            Label dd = Draw.LabelOn("portion of each cycle the mouse button is held down", 20, 82, 400, 16, 7.6f, false, Palette.Faint, Palette.Card);
            duty.Controls.Add(dd);
            sldDuty = new PulseSlider();
            sldDuty.Min = 1; sldDuty.Max = 95; sldDuty.Value = 20;
            sldDuty.Accent = Palette.Teal; sldDuty.Accent2 = Palette.Green;
            sldDuty.SetBounds(20, 108, 408, 28);
            sldDuty.ValueChanged += delegate
            {
                dutyValue = sldDuty.Value;
                host.Click.Engine.Duty = dutyValue;
                lblDutyVal.Text = dutyValue.ToString("0.0") + "%";
                UpdateDutyCaption();
            };
            duty.Controls.Add(sldDuty);
            lblDutyCap = AddOnR(duty, "down 16.7 ms · up 66.7 ms", 20, 144, 8.5f, true, Palette.Sub);
            Label dn = Draw.LabelOn("Roblox registers faster with a clean press/release. 15–30% works best for 10–20 CPS.", 20, 174, 408, 16, 7.5f, false, Palette.Faint, Palette.Card);
            duty.Controls.Add(dn);

            // setup
            CardPanel act = Ui.Card(this, 20, 404, 900, 200);
            Label at = Draw.LabelOn("Click setup", 20, 14, 300, 22, 11f, true, Palette.Text, Palette.Card);
            act.Controls.Add(at);

            Label b1 = Draw.LabelOn("Mouse button", 20, 54, 130, 22, 9f, true, Palette.Sub, Palette.Card);
            act.Controls.Add(b1);
            btnLeft = Ui.Button(act, "Left", 20, 82, 120, 34, 9f, Palette.Card2, Palette.Text);
            btnRight = Ui.Button(act, "Right", 146, 82, 120, 34, 9f, Palette.Card2, Palette.Text);
            btnMiddle = Ui.Button(act, "Middle", 272, 82, 120, 34, 9f, Palette.Card2, Palette.Text);
            btnLeft.Click += delegate { SetButton(0); };
            btnRight.Click += delegate { SetButton(1); };
            btnMiddle.Click += delegate { SetButton(2); };

            Label a1 = Draw.LabelOn("Activation", 450, 54, 130, 22, 9f, true, Palette.Sub, Palette.Card);
            act.Controls.Add(a1);
            segAct = new Segmented("Toggle", "Hold", 200, 30);
            segAct.SetBounds(450, 86, 200, 30);
            segAct.Changed += delegate
            {
                host.Click.HoldMode = segAct.Index == 1;
                if (!host.Click.HoldMode) host.Click.Engine.Run = false;
                UpdateHint();
            };
            act.Controls.Add(segAct);

            Label h1 = Draw.LabelOn("Hotkey", 20, 140, 130, 22, 9f, true, Palette.Sub, Palette.Card);
            act.Controls.Add(h1);
            btnHotkey = Ui.Button(act, "Mouse 5 — change", 20, 162, 230, 32, 9f, Palette.Card2, Palette.Text);
            btnHotkey.Click += delegate
            {
                host.Click.Engine.Run = false;
                host.Click.Capturing = true;
                btnHotkey.Text = "press a key…";
            };
            lblHint = AddOnR(act, host.Click.HotkeyName + " · Toggle", 264, 166, 8.5f, false, Palette.Sub);

            tglRoblox = Ui.Toggle(act, 762, 156, host.Click.Engine.RobloxOnly, null);
            tglRoblox.Changed += delegate { host.Click.Engine.RobloxOnly = tglRoblox.On; };
            Label r1 = Draw.LabelOn("Only while Roblox is in front", 450, 140, 300, 22, 9f, true, Palette.Text, Palette.Card);
            act.Controls.Add(r1);
            Label r2 = Draw.LabelOn("Clicks pause the instant you alt-tab.", 450, 162, 300, 16, 7.5f, false, Palette.Faint, Palette.Card);
            act.Controls.Add(r2);

            BuildPresets();
        }
    }
}
