using System;
using System.Diagnostics;
using System.Windows.Forms;

namespace IsaacLauncherGUI
{
    internal static class ReminderScheduler
    {
        private const string TaskName = "IsaacLauncherStreakReminder";

        public static bool Apply(bool enabled, out string error)
        {
            error = null;

            var psi = new ProcessStartInfo
            {
                FileName = "schtasks",
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true
            };

            if (enabled)
            {
                psi.ArgumentList.Add("/create");
                psi.ArgumentList.Add("/tn");
                psi.ArgumentList.Add(TaskName);
                psi.ArgumentList.Add("/tr");
                psi.ArgumentList.Add($"\"{Application.ExecutablePath}\" --reminder");
                psi.ArgumentList.Add("/sc");
                psi.ArgumentList.Add("daily");
                psi.ArgumentList.Add("/st");
                psi.ArgumentList.Add("20:00");
                psi.ArgumentList.Add("/rl");
                psi.ArgumentList.Add("highest");
                psi.ArgumentList.Add("/f");
            }
            else
            {
                psi.ArgumentList.Add("/delete");
                psi.ArgumentList.Add("/tn");
                psi.ArgumentList.Add(TaskName);
                psi.ArgumentList.Add("/f");
            }

            using (Process p = Process.Start(psi))
            {
                string output = p.StandardOutput.ReadToEnd() + p.StandardError.ReadToEnd();
                p.WaitForExit();

                if (p.ExitCode != 0)
                {
                    if (!enabled) return true;
                    error = output.Trim();
                    return false;
                }
            }
            return true;
        }
    }
}