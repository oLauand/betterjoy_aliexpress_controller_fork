using Nefarius.ViGEm.Client;
using System;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Windows.Forms;

namespace BetterJoyForCemu {
    // Installs the bundled ViGEmBus driver (Drivers\ViGEmBusSetup_x64/x86.msi) when it is missing,
    // so users don't have to find and install it themselves. Nothing is downloaded.
    static class ViGEmSetup {
        public static ViGEmClient InstallAndConnect(MainForm form) {
            string dir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Drivers");
            string msi = Path.Combine(dir, Environment.Is64BitOperatingSystem ? "ViGEmBusSetup_x64.msi" : "ViGEmBusSetup_x86.msi");

            if (!File.Exists(msi)) {
                form.console.AppendText("Could not start ViGEmBus and the installer is missing. Install ViGEmBus from https://github.com/nefarius/ViGEmBus/releases\r\n");
                return null;
            }

            DialogResult answer = MessageBox.Show(
                "The ViGEmBus driver is not installed. BetterJoy needs it to show your controllers as Xbox 360 / DS4 controllers.\n\n" +
                "Without it your controllers will NOT work in games or emulators.\n\n" +
                "Install it now? (Windows will ask for administrator permission.)\n\n" +
                "If you click No, BetterJoy will ask again the next time you start it.",
                "BetterJoy - driver missing", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes) {
                form.console.AppendText("ViGEmBus NOT installed - controllers will not work in games. Close and start BetterJoy again to install it.\r\n");
                return null;
            }

            try {
                var psi = new ProcessStartInfo("msiexec.exe", "/i \"" + msi + "\" /passive /norestart") {
                    UseShellExecute = true,
                    Verb = "runas" // UAC prompt
                };
                using (Process p = Process.Start(psi)) {
                    p.WaitForExit();
                    // 0 = ok, 3010 = ok but reboot required, 1641 = reboot started
                    if (p.ExitCode != 0 && p.ExitCode != 3010 && p.ExitCode != 1641) {
                        form.console.AppendText("ViGEmBus installer failed (code " + p.ExitCode + ").\r\n");
                        return null;
                    }
                }
            } catch (System.ComponentModel.Win32Exception) {
                form.console.AppendText("ViGEmBus installation was cancelled.\r\n");
                return null;
            }

            // The driver usually starts right away; give it a few seconds.
            for (int i = 0; i < 10; i++) {
                try {
                    var client = new ViGEmClient();
                    form.console.AppendText("ViGEmBus installed and running.\r\n");
                    return client;
                } catch (Nefarius.ViGEm.Client.Exceptions.VigemBusNotFoundException) {
                    Thread.Sleep(500);
                }
            }
            form.console.AppendText("ViGEmBus installed - please restart your PC, then start BetterJoy again.\r\n");
            return null;
        }
    }
}
