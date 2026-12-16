// language: C#, file: MacrosPageKits.cs, target: Windows 10/11 (NET Framework 4.8, csc)
// Macros page partial: Auto Kit cards — one active at a time, acts only while Roblox is in front.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Pulse
{
    public sealed partial class MacrosPage
    {
        private readonly List<PulseToggle> kitToggles = new List<PulseToggle>();
        private Label lblKitStatus;
        private bool kitRefreshing;

        private void BuildKits()
        {
            CardPanel kits = Ui.Card(this, 20, 380, 900, 500);
            Label t = Draw.LabelOn("Auto Kit", 18, 12, 260, 22, 10.5f, true, Palette.Text, Palette.Card);
            kits.Controls.Add(t);
            Label d = Draw.LabelOn("Turn on the kit you play. It presses your own number keys on a loop while Roblox is in front. One kit at a time.", 18, 34, 800, 16, 8f, false, Palette.Sub, Palette.Card);
            kits.Controls.Add(d);
            lblKitStatus = Draw.LabelOn("No kit active", 560, 14, 320, 20, 8.5f, true, Palette.Sub, Palette.Card);
            lblKitStatus.TextAlign = ContentAlignment.MiddleRight;
            kits.Controls.Add(lblKitStatus);

            for (int i = 0; i < KitEngine.Kits.Count; i++)
            {
                KitDef k = KitEngine.Kits[i];
                int col = i % 4, row = i / 4;
                CardPanel c = new CardPanel();
                c.Radius = 10;
                c.Fill = Palette.Card2;
                c.SetBounds(18 + col * 216, 64 + row * 104, 206, 92);
                Label n = Draw.LabelOn(k.Name, 14, 10, 150, 20, 9f, true, Palette.Text, Palette.Card2);
                c.Controls.Add(n);
                Label r = Draw.LabelOn(k.Role.ToUpperInvariant() + " · keys " + KeyList(k.Keys), 14, 32, 180, 16, 7f, false, Palette.Sub, Palette.Card2);
                c.Controls.Add(r);
                PulseToggle tg = Ui.Toggle(c, 150, 58, false, null);
                tg.On = false;
                int idx = i;
                tg.Changed += delegate
                {
                    if (kitRefreshing) return;
                    KitDef def = KitEngine.Kits[idx];
                    if (tg.On)
                    {
                        KitEngine.SetActive(def);
                        SyncKitToggles();
                    }
                    else
                    {
                        def.On = false;
                        def.Enabled = false;
                        SyncKitToggles();
                    }
                    KitDef active = KitEngine.Active();
                    if (active == null)
                    {
                        lblKitStatus.Text = "No kit active";
                        lblKitStatus.ForeColor = Palette.Sub;
                    }
                    else
                    {
                        lblKitStatus.Text = "Active: " + active.Name + " — " + active.Role;
                        lblKitStatus.ForeColor = Palette.Green;
                    }
                };
                c.Controls.Add(tg);
                kitToggles.Add(tg);
                kits.Controls.Add(c);
            }

            Label note = Draw.LabelOn("Keys are sent with SendInput — Roblox must be the foreground window. It stops the moment you tab out.", 18, 460, 860, 18, 7.5f, false, Palette.Sub, Palette.Card);
            kits.Controls.Add(note);
        }

        private string KeyList(int[] keys)
        {
            string s = "";
            for (int i = 0; i < keys.Length; i++)
            {
                if (i > 0) s += ",";
                s += (char)keys[i];
            }
            return s;
        }

        private void SyncKitToggles()
        {
            kitRefreshing = true;
            for (int i = 0; i < kitToggles.Count; i++) kitToggles[i].On = KitEngine.Kits[i].On && KitEngine.Kits[i].Enabled;
            kitRefreshing = false;
        }

        private void KitTick()
        {
            if (lblKitStatus == null) return;
            KitDef a = KitEngine.Active();
            if (a != null && !Native.IsRobloxForeground())
            {
                lblKitStatus.Text = "Active: " + a.Name + " — waiting for Roblox";
                lblKitStatus.ForeColor = Palette.Orange;
            }
            else if (a != null)
            {
                lblKitStatus.Text = "Active: " + a.Name + " — " + a.Role;
                lblKitStatus.ForeColor = Palette.Green;
            }
        }
    }
}
