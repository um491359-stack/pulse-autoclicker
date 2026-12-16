// language: C#, file: ModsPageLogic.cs, target: Windows 10/11 (.NET Framework 4.8, csc)
// ModsPage partial: flag file actions.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace Pulse
{
    public sealed partial class ModsPage
    {
        private void ReloadFlags()
        {
            RobloxInstall ri = RobloxLocator.Selected;
            if (ri == null) return;
            try
            {
                if (File.Exists(ri.FFlagsPath))
                {
                    txtFlags.Text = File.ReadAllText(ri.FFlagsPath);
                    lblStatus.Text = "Loaded existing ClientAppSettings.json (" + txtFlags.Text.Length + " chars)";
                }
                else lblStatus.Text = "No ClientAppSettings.json yet — Apply will create it";
                lblStatus.ForeColor = Palette.Sub;
            }
            catch (Exception ex) { lblStatus.Text = "read failed: " + ex.Message; lblStatus.ForeColor = Palette.Red; }
        }

        private bool Validate(out Dictionary<string, object> parsed, out string error)
        {
            parsed = null; error = "";
            try
            {
                System.Web.Script.Serialization.JavaScriptSerializer ser = new System.Web.Script.Serialization.JavaScriptSerializer();
                parsed = ser.Deserialize<Dictionary<string, object>>(txtFlags.Text);
                if (parsed == null) { error = "not a JSON object"; return false; }
                return true;
            }
            catch (Exception ex) { error = ex.Message; return false; }
        }

        private void ApplyFlags()
        {
            if (RobloxLocator.Selected == null) { lblStatus.Text = "No Roblox install found"; lblStatus.ForeColor = Palette.Red; return; }
            Dictionary<string, object> parsed; string err;
            if (!Validate(out parsed, out err)) { lblStatus.Text = "Invalid JSON: " + err; lblStatus.ForeColor = Palette.Red; return; }
            string res = RobloxLocator.WriteFFlags(RobloxLocator.Selected, txtFlags.Text);
            lblStatus.Text = res.IndexOf("written", StringComparison.OrdinalIgnoreCase) >= 0
                ? "Applied " + parsed.Count + " flag(s). Restart Roblox to load them. Original backed up."
                : res;
            lblStatus.ForeColor = lblStatus.Text.IndexOf("Applied") >= 0 ? Palette.Green : Palette.Red;
        }

        private void RestoreFlags()
        {
            if (RobloxLocator.Selected == null) return;
            lblStatus.Text = RobloxLocator.RestoreFFlags(RobloxLocator.Selected);
            lblStatus.ForeColor = Palette.Green;
            ReloadFlags();
        }

        private void ExportFlags()
        {
            try
            {
                AppPaths.Ensure();
                string p = Path.Combine(AppPaths.Exports, "fflags_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".json");
                File.WriteAllText(p, txtFlags.Text, new UTF8Encoding(false));
                lblStatus.Text = "Exported to " + p;
                lblStatus.ForeColor = Palette.Green;
            }
            catch (Exception ex) { lblStatus.Text = "export failed: " + ex.Message; lblStatus.ForeColor = Palette.Red; }
        }

        private void ImportFlags()
        {
            using (OpenFileDialog dlg = new OpenFileDialog())
            {
                dlg.Filter = "JSON files|*.json|All files|*.*";
                dlg.Title = "Import FFlag manifest";
                if (dlg.ShowDialog() != DialogResult.OK) return;
                try
                {
                    txtFlags.Text = File.ReadAllText(dlg.FileName);
                    lblStatus.Text = "Imported " + Path.GetFileName(dlg.FileName) + " — press Apply to Roblox";
                    lblStatus.ForeColor = Palette.Sub;
                }
                catch (Exception ex) { lblStatus.Text = "import failed: " + ex.Message; lblStatus.ForeColor = Palette.Red; }
            }
        }
    }
}
