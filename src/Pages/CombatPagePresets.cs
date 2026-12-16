// language: C#, file: CombatPagePresets.cs, target: Windows 10/11 (.NET Framework 4.8, csc)
// CombatPage partial: preset file save/load/delete (name|button|range|cps|min|max|duty|hold|vk|keyname).
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace Pulse
{
    public sealed partial class CombatPage
    {
        private void LoadPresetList()
        {
            cbPresets.Items.Clear();
            foreach (string[] p in ReadPresets())
                if (!cbPresets.Items.Contains(p[0])) cbPresets.Items.Add(p[0]);
            if (cbPresets.Items.Count > 0) cbPresets.SelectedIndex = 0;
        }

        private List<string[]> ReadPresets()
        {
            List<string[]> res = new List<string[]>();
            try
            {
                if (!File.Exists(AppPaths.Presets)) return res;
                foreach (string ln in File.ReadAllLines(AppPaths.Presets))
                {
                    if (ln.Trim().Length == 0) continue;
                    string[] p = ln.Split('|');
                    if (p.Length >= 10) res.Add(p);
                }
            }
            catch { }
            return res;
        }

        private void WritePresets(List<string[]> rows)
        {
            try
            {
                AppPaths.Ensure();
                List<string> l = new List<string>();
                foreach (string[] p in rows) l.Add(string.Join("|", p));
                File.WriteAllLines(AppPaths.Presets, l.ToArray(), Encoding.UTF8);
            }
            catch { }
        }

        private void SavePreset()
        {
            string name = txtName.Text.Trim();
            if (name.Length == 0)
            {
                if (cbPresets.SelectedItem != null) name = cbPresets.SelectedItem.ToString();
                else name = "Preset " + (cbPresets.Items.Count + 1);
            }
            name = name.Replace("|", "-");
            CultureInfo ci = CultureInfo.InvariantCulture;
            string[] row = new string[]
            {
                name, buttonSel.ToString(), rangeMode ? "1" : "0",
                cpsValue.ToString("0.##", ci), ((double)numMin.Value).ToString("0.##", ci),
                ((double)numMax.Value).ToString("0.##", ci), dutyValue.ToString("0.##", ci),
                host.Click.HoldMode ? "1" : "0", host.Click.HotkeyVk.ToString(), host.Click.HotkeyName
            };
            List<string[]> rows = ReadPresets();
            bool replaced = false;
            for (int i = 0; i < rows.Count; i++)
            {
                if (rows[i][0] == name) { rows[i] = row; replaced = true; break; }
            }
            if (!replaced) rows.Add(row);
            WritePresets(rows);
            if (!cbPresets.Items.Contains(name)) cbPresets.Items.Add(name);
            cbPresets.SelectedItem = name;
            txtName.Text = "";
        }

        private void LoadPreset()
        {
            if (cbPresets.SelectedItem == null) return;
            string name = cbPresets.SelectedItem.ToString();
            foreach (string[] p in ReadPresets())
            {
                if (p[0] != name) continue;
                int btn; int.TryParse(p[1], out btn); SetButton(Math.Max(0, Math.Min(2, btn)));
                bool rng = p[2] == "1";
                double cps; double.TryParse(p[3], NumberStyles.Float, CultureInfo.InvariantCulture, out cps);
                cpsValue = Math.Max(1, Math.Min(500, cps == 0 ? 12 : cps));
                sldSpeed.Value = cpsValue;
                double mn, mx;
                double.TryParse(p[4], NumberStyles.Float, CultureInfo.InvariantCulture, out mn);
                double.TryParse(p[5], NumberStyles.Float, CultureInfo.InvariantCulture, out mx);
                numMin.Value = (decimal)Math.Max(1, Math.Min(500, mn == 0 ? 1 : mn));
                numMax.Value = (decimal)Math.Max(1, Math.Min(500, mx == 0 ? 1 : mx));
                double duty; double.TryParse(p[6], NumberStyles.Float, CultureInfo.InvariantCulture, out duty);
                dutyValue = Math.Max(1, Math.Min(95, duty == 0 ? 20 : duty));
                sldDuty.Value = dutyValue;
                lblDutyVal.Text = dutyValue.ToString("0.0") + "%";
                bool hold = p[7] == "1";
                host.Click.HoldMode = hold;
                segAct.SetIndex(hold ? 1 : 0, false);
                int vk; int.TryParse(p[8], out vk);
                if (vk > 0) { host.Click.HotkeyVk = vk; host.Click.HotkeyName = p[9]; }
                segMode.SetIndex(rng ? 1 : 0, false);
                SetRange(rng);
                UpdateHint();
                UpdateDutyCaption();
                break;
            }
        }

        private void DeletePreset()
        {
            if (cbPresets.SelectedItem == null) return;
            string name = cbPresets.SelectedItem.ToString();
            cbPresets.Items.Remove(name);
            List<string[]> rows = ReadPresets();
            rows.RemoveAll(delegate(string[] p) { return p[0] == name; });
            WritePresets(rows);
            if (cbPresets.Items.Count > 0) cbPresets.SelectedIndex = 0;
        }
    }
}
