
using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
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
                string output = p.StandardOutput.ReadToEnd()
                    + p.StandardError.ReadToEnd();

                p.WaitForExit();

                if (p.ExitCode != 0)
                {
                    if (!enabled)
                    {
                        if (TryGetTaskExists(
                            out bool taskExists,
                            out string verificationError)
                            && !taskExists)
                        {
                            return true;
                        }

                        error = output.Trim();

                        if (!string.IsNullOrWhiteSpace(verificationError))
                        {
                            error += Environment.NewLine + verificationError;
                        }

                        return false;
                    }

                    error = output.Trim();
                    return false;
                }
            }

            return true;
        }

        private static bool TryGetTaskExists(
            out bool exists,
            out string error)
        {
            exists = false;
            error = null;

            object service = null;
            object folder = null;
            object task = null;

            try
            {
                Type schedulerType = Type.GetTypeFromProgID("Schedule.Service");

                if (schedulerType == null)
                {
                    error = "Task Scheduler COM service is unavailable.";
                    return false;
                }

                service = Activator.CreateInstance(schedulerType);

                dynamic scheduler = service;
                scheduler.Connect(null, null, null, null);

                folder = scheduler.GetFolder("\\");

                dynamic rootFolder = folder;
                task = rootFolder.GetTask(TaskName);

                exists = true;
                return true;
            }
            catch (Exception ex)
            {
                if (IsTaskNotFound(ex))
                {
                    exists = false;
                    return true;
                }

                error = $"Could not verify the scheduled task: {ex.Message}";

                if (ex is COMException comException)
                {
                    error += $" (HRESULT: 0x{comException.ErrorCode:X8})";
                }

                return false;
            }
            finally
            {
                ReleaseComObject(task);
                ReleaseComObject(folder);
                ReleaseComObject(service);
            }
        }

        private static bool IsTaskNotFound(Exception ex)
        {
            while (ex != null)
            {
                if (unchecked((uint)ex.HResult) == 0x80070002u)
                {
                    return true;
                }

                ex = ex.InnerException;
            }

            return false;
        }

        private static void ReleaseComObject(object instance)
        {
            if (instance != null && Marshal.IsComObject(instance))
            {
                try
                {
                    Marshal.FinalReleaseComObject(instance);
                }
                catch (InvalidComObjectException)
                {
                    // The COM object has already been released.
                }
            }
        }
    }
}
