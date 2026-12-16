// language: C#, file: CombatPageLower.cs, target: Windows 10/11 (.NET Framework 4.8, csc)
// CombatPage partial: mouse button + activation cards.
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Pulse
{
    public sealed partial class CombatPage
    {
        private void AddOn(Control c, string text, int x, int y, float size, bool bold, Color fore)
        {
            Label l = Draw.Label(text, x, y, 360, (int)(size * 2.6f), size, bold, fore);
            l.BackColor = c.BackColor;
            c.Controls.Add(l);
        }

        private Label AddOnR(Control c, string text, int x, int y, float size, bool bold, Color fore)
        {
            Label l = Draw.Label(text, x, y, 360, (int)(size * 2.6f), size, bold, fore);
            l.BackColor = c.BackColor;
            c.Controls.Add(l);
            return l;
        }

        private NumericUpDown Num(int x, int y, int w, int h, int lo, int hi, int val)
        {
            NumericUpDown n = new NumericUpDown();
            n.Minimum = lo; n.Maximum = hi; n.DecimalPlaces = 0; n.Value = val;
            n.BackColor = Palette.Card2; n.ForeColor = Palette.Text;
            n.BorderStyle = BorderStyle.FixedSingle;
            n.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            n.SetBounds(x, y, w, h);
            n.TextAlign = HorizontalAlignment.Center;
            return n;
        }

        private FlatButton MakeMouseBtn(Control parent, string text, int x, int y, int w, int h)
        {
            FlatButton b = new FlatButton();
            b.Text = text;
            b.SetBounds(x, y, w, h);
            b.Style(Palette.Card2, Palette.Text, 9f, true);
            Draw.RoundControl(b, 8);
            parent.Controls.Add(b);
            return b;
        }

        private void BuildRight()
        {
            CardPanel mouse = Ui.Card(this, 472, 176, 448, 168);
            AddOn(mouse, "Mouse button", 18, 12, 10f, true, Palette.Text);
            AddOn(mouse, "which button the clicker presses", 18, 32, 8f, false, Palette.Sub);
            btnLeft = MakeMouseBtn(mouse, "Left\nPrimary", 18, 62, 130, 78);
            btnRight = MakeMouseBtn(mouse, "Right\nSecondary", 156, 62, 130, 78);
            btnMiddle = MakeMouseBtn(mouse, "Middle\nWheel", 294, 62, 130, 78);
            btnLeft.Click += delegate { SetButton(0); };
            btnRight.Click += delegate { SetButton(1); };
            btnMiddle.Click += delegate { SetButton(2); };

            CardPanel act = Ui.Card(this, 472, 354, 448, 168);
            AddOn(act, "Activation", 18, 12, 10f, true, Palette.Text);
            AddOn(act, "how your hotkey starts and stops clicking", 18, 32, 8f, false, Palette.Sub);
            segAct = new Segmented("Toggle", "Hold", 410, 32);
            segAct.SetBounds(18, 56, 410, 32);
            segAct.Changed += delegate
            {
                host.Click.HoldMode = segAct.Index == 1;
                host.Click.Engine.Run = false;
                UpdateHint();
            };
            act.Controls.Add(segAct);
            AddOn(act, "Hotkey", 18, 102, 8.5f, false, Palette.Sub);
            btnHotkey = Ui.Button(act, "Mouse 5 â€” change", 110, 98, 320, 32, 9f, Palette.Card2, Palette.Text);
            btnHotkey.Click += delegate
            {
                host.Click.Capturing = !host.Click.Capturing;
                host.Click.JustCaptured = false;
                btnHotkey.Text = host.Click.Capturing ? "press a key or mouse buttonâ€¦  (Esc cancels)" : host.Click.HotkeyName + " â€” change";
            };
            AddOn(act, "hotkey works in every app", 18, 138, 7.5f, false, Palette.Sub);
        }

        private void BuildLower()
        {
            CardPanel duty = Ui.Card(this, 20, 354, 440, 168);
            AddOn(duty, "Click duty cycle", 18, 12, 10f, true, Palette.Text);
            AddOn(duty, "how long each click holds the button down", 18, 32, 8f, false, Palette.Sub);
            lblDutyVal = AddOnR(duty, "20.0%", 18, 48, 22f, true, Palette.Text);
            sldDuty = new PulseSlider();
            sldDuty.Min = 1; sldDuty.Max = 95; sldDuty.Value = 20; sldDuty.Accent = Palette.Accent2;
            sldDuty.SetBounds(18, 96, 404, 28);
            sldDuty.ValueChanged += delegate
            {
                dutyValue = Math.Round(sldDuty.Value, 1);
                host.Click.Engine.Duty = dutyValue;
                lblDutyVal.Text = dutyValue.ToString("0.0") + "%";
                UpdateDutyCaption();
            };
            duty.Controls.Add(sldDuty);
            lblDutyCap = AddOnR(duty, "down 16.7 ms Â· up 66.7 ms", 18, 138, 8f, false, Palette.Sub);

            // presets
            CardPanel pre = Ui.Card(this, 20, 532, 900, 150);
            AddOn(pre, "Presets", 18, 10, 10f, true, Palette.Text);
            AddOn(pre, "Save and load clicker setups. Stored in %APPDATA%\\PulseAutoclicker\\presets.txt", 18, 30, 8f, false, Palette.Sub);
            cbPresets = new ComboBox();
            cbPresets.DropDownStyle = ComboBoxStyle.DropDownList;
            cbPresets.FlatStyle = FlatStyle.Flat;
            cbPresets.BackColor = Palette.Card2;
            cbPresets.ForeColor = Palette.Text;
            cbPresets.Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);
            cbPresets.SetBounds(18, 60, 420, 30);
            pre.Controls.Add(cbPresets);
            txtName = new TextBox();
            txtName.BackColor = Palette.Card2;
            txtName.ForeColor = Palette.Text;
            txtName.BorderStyle = BorderStyle.FixedSingle;
            txtName.Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);
            txtName.SetBounds(448, 60, 240, 30);
            pre.Controls.Add(txtName);
            AddOn(pre, "Name this setup (e.g. PvP 18 cps)", 448, 96, 7.5f, false, Palette.Sub);

            Ui.Button(pre, "Save", 700, 58, 60, 32, 9f, Palette.Accent, Color.White).Click += delegate { SavePreset(); };
            Ui.Button(pre, "Load", 766, 58, 60, 32, 9f, Palette.Card2, Palette.Text).Click += delegate { LoadPreset(); };
            Ui.Button(pre, "Delete", 832, 58, 60, 32, 9f, Palette.Card2, Palette.Red).Click += delegate { DeletePreset(); };
        }
    }
}
