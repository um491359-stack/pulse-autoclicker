// language: C#, file: GamingPagePing.cs, target: Windows 10/11 (.NET Framework 4.8, csc)
// Gaming page partial: ping burst test + Game Mode toggle.
using System;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;

namespace Pulse
{
    public sealed partial class GamingPage
    {
        private void BuildPing()
        {
            CardPanel ping = Ui.Card(this, 20, 492, 900, 250);
            On(ping, "Ping", 18, 12, 200, 22, 10.5f, true, Palette.Text);
            On(ping, "Roblox servers are far away — this checks the extra delay your PC adds.", 18, 34, 520, 16, 8f, false, Palette.Sub);
            FlatButton btnTest = Ui.Button(ping, "Test ping", 760, 18, 120, 36, 9.5f, Palette.Card2, Palette.Text);
            btnTest.Click += delegate
            {
                if (burstRunning) return;
                burstRunning = true;
                btnTest.Text = "Testing…";
                string hostName = PingService.Host;
                ThreadPool.QueueUserWorkItem(delegate
                {
                    double[] r = PingService.Burst(10);
                    try
                    {
                        BeginInvoke((Action)delegate
                        {
                            lblAvg.Text = r[0] < 0 ? "-" : r[0].ToString("0") + " ms";
                            lblMin.Text = r[1] < 0 ? "-" : r[1].ToString("0") + " ms";
                            lblMax.Text = r[2] < 0 ? "-" : r[2].ToString("0") + " ms";
                            lblJitter.Text = r[3] < 0 ? "-" : r[3].ToString("0") + " ms";
                            lblLoss.Text = r[4].ToString("0") + " %";
                            btnTest.Text = "Test again";
                            burstRunning = false;
                        });
                    }
                    catch { burstRunning = false; }
                });
            };

            string[] caps = new string[] { "AVERAGE", "LOWEST", "HIGHEST", "JITTER", "LOST" };
            Label[] vals = new Label[5];
            for (int i = 0; i < 5; i++)
            {
                int x = 18 + i * 172;
                On(ping, caps[i], x, 84, 160, 14, 7f, true, Palette.Sub);
                vals[i] = On(ping, "-", x, 102, 160, 30, 15f, true, Palette.Text);
            }
            lblAvg = vals[0]; lblMin = vals[1]; lblMax = vals[2]; lblJitter = vals[3]; lblLoss = vals[4];

            lblNet = On(ping, "Connection: checking…", 18, 150, 860, 18, 8f, false, Palette.Sub);
            On(ping, "A cable helps more than anything here. If you must use Wi-Fi, sit close to the router and use its 5 GHz network.", 18, 178, 860, 32, 8f, false, Palette.Sub);

            // populate connection info once
            try
            {
                foreach (System.Net.NetworkInformation.NetworkInterface ni in System.Net.NetworkInformation.NetworkInterface.GetAllNetworkInterfaces())
                {
                    if (ni.OperationalStatus != System.Net.NetworkInformation.OperationalStatus.Up) continue;
                    if (ni.NetworkInterfaceType == System.Net.NetworkInformation.NetworkInterfaceType.Loopback) continue;
                    string kind = ni.NetworkInterfaceType == System.Net.NetworkInformation.NetworkInterfaceType.Wireless80211 ? "Wi-Fi" : "Ethernet";
                    lblNet.Text = "Your connection: " + kind + " · " + ni.Name;
                    break;
                }
            }
            catch { lblNet.Text = "Your connection: unknown"; }
        }

        private void ToggleMode()
        {
            if (GameModeService.Active)
            {
                GameModeService.Disable();
                lastOn = false;
            }
            else
            {
                GameModeService.Enable();
                lastOn = true;
            }
        }

        public void Tick()
        {
            bool on = GameModeService.Active;
            if (on != lastOn || btnPower.Text.IndexOf("Tap") >= 0 || lblMode.Text == "not running")
            {
                lastOn = on;
                if (on)
                {
                    btnPower.Text = "ON\nTap to stop";
                    btnPower.Style(Palette.Accent, Color.White, 11f, true);
                    btnPower.FlatAppearance.BorderSize = 1;
                    btnPower.FlatAppearance.BorderColor = Palette.Accent;
                }
                else
                {
                    btnPower.Text = "OFF\nTap to start";
                    btnPower.Style(Palette.Card2, Palette.Text, 11f, true);
                    btnPower.FlatAppearance.BorderSize = 1;
                    btnPower.FlatAppearance.BorderColor = Palette.Line;
                }
                Draw.RoundControl(btnPower, 90);
            }
            bool rbx = System.Diagnostics.Process.GetProcessesByName("RobloxPlayerBeta").Length > 0;
            lblMode.Text = rbx ? "running" : "not running";
            lblMode.ForeColor = rbx ? Palette.Green : Palette.Sub;
            lblSlowed.Text = on ? GameModeService.SlowedApps.ToString() : "-";
            lblFreed.Text = on ? GameModeService.FreedMb + " MB" : "-";
        }
    }
}
