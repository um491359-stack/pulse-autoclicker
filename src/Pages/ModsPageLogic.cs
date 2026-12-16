// language: C#, file: ModsPageLogic.cs, target: Windows 10/11 (.NET Framework 4.8, csc)
// v3 ModsPage partial: flag file actions across all Roblox ClientSettings locations.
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
            try
            {
                if (targetFile.Length > 0 && File.Exists(targetFile))
                {
                    txtFlags.Text = File.ReadAllText(targetFile, Encoding.UTF8);
                    lblStatus.Text = "Loaded ClientAppSettings.json (" + txtFlags.Text.Length + " chars)";
                    lblStatus.ForeColor = Palette.Sub;
                }
                else if (targetFile.Length > 0)
                {
                    lblStatus.Text = "No ClientAppSettings.json yet — Apply will create it";
                    lblStatus.ForeColor = Palette.Sub;
                }
            }
            catch (Exception ex) { lblStatus.Text = "read failed: " + ex.Message; lblStatus.ForeColor = Palette.Red; }
        }

        private void ApplyFlags()
        {
            int written; string err;
            RbxFlags.ApplyToAllRobloxFiles(txtFlags.Text, out written, out err);
            if (written > 0)
            {
                lblStatus.Text = "Applied to " + written + " Roblox settings file(s). Restart Roblox to load them. Originals backed up.";
                lblStatus.ForeColor = Palette.Green;
            }
            else
            {
                lblStatus.Text = err.Length > 0 ? "Apply failed: " + err : "No Roblox install found";
                lblStatus.ForeColor = Palette.Red;
            }
        }

        private void RestoreFlags()
        {
            int restored;
            lblStatus.Text = RbxFlags.RestoreAll(out restored);
            lblStatus.ForeColor = restored > 0 ? Palette.Green : Palette.Sub;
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
