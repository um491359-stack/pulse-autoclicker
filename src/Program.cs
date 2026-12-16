// language: C#, file: Program.cs, target: Windows 10/11 (.NET Framework 4.8, csc)
// Entry point for Pulse Autoclicker + Toolkit.
using System;
using System.Windows.Forms;

namespace Pulse
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            AppDomain.CurrentDomain.UnhandledException += delegate(object sender, UnhandledExceptionEventArgs e)
            {
                try
                {
                    System.IO.File.AppendAllText(System.IO.Path.Combine(AppPaths.Root, "crash.log"),
                        DateTime.Now + " " + e.ExceptionObject + Environment.NewLine);
                }
                catch { }
            };
            Application.ThreadException += delegate(object sender, System.Threading.ThreadExceptionEventArgs e)
            {
                try
                {
                    System.IO.File.AppendAllText(System.IO.Path.Combine(AppPaths.Root, "crash.log"),
                        DateTime.Now + " " + e.Exception + Environment.NewLine);
                }
                catch { }
            };
            Application.Run(new MainForm());
        }
    }
}
