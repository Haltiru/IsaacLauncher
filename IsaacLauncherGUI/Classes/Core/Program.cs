//Program.cs

namespace IsaacLauncherGUI
{
    public class Launcher
    {
        public enum LaunchMode { Steam, Custom, Portable }
        public LaunchMode CurrentMode { get; set; }
        public bool AreModsEnabled { get; set; }
        public bool IsRepentogonEnabled { get; set; }
        public string GamePath { get; set; }
        public string RepentogonPath { get; set; }
        public string IniPath { get; set; }
        public string MyGames { get; set; }
        public string RepPlus { get; set; }
        public bool DoesMyGamesExist { get; set; }
        public bool DoesRepPlusExist { get; set; }
        public bool IsSmartStart { get; set; }


        public Launcher(LaunchMode currentMode, bool areModsEnabled, string gamePath, bool isRepentogonEnabled, string repentogonPath, bool isSmartStart)
        {
            string user = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            string correctPath = Path.Combine(user, "My Games", "Binding of Isaac Repentance+", "options.ini");
            AreModsEnabled = areModsEnabled;
            IsSmartStart = isSmartStart;
            GamePath = gamePath;
            IniPath = correctPath;
            CurrentMode = currentMode;
            IsRepentogonEnabled = isRepentogonEnabled;
            RepentogonPath = repentogonPath;
            MyGames = Path.Combine(user, "My Games");
            RepPlus = Path.Combine(MyGames, "Binding of Isaac Repentance+");
            DoesMyGamesExist = Directory.Exists(MyGames);
            DoesRepPlusExist = Directory.Exists(RepPlus);
        }

        public bool IsSteamProcessRunning()
        {
            Process[] steamProcesses = Process.GetProcessesByName("steam");
            return steamProcesses.Length > 0;
        }

        private bool IsSteamReady()
        {
            object pidObj = Registry.GetValue(@"HKEY_CURRENT_USER\Software\Valve\Steam\ActiveProcess", "pid", 0);
            object activeUserObj = Registry.GetValue(@"HKEY_CURRENT_USER\Software\Valve\Steam\ActiveProcess", "ActiveUser", 0);

            int regPid = 0;
            int activeUser = 0;

            if (pidObj != null) int.TryParse(pidObj.ToString(), out regPid);
            if (activeUserObj != null) int.TryParse(activeUserObj.ToString(), out activeUser);

            if (regPid <= 0 || activeUser == 0) return false;

            Process[] steamProcesses = Process.GetProcessesByName("steam");
            try
            {
                foreach (Process p in steamProcesses) if (p.Id == regPid) return true;
                return false;
            }
            finally
            {
                foreach (Process p in steamProcesses) p.Dispose();
            }
        }


        public async Task<string> EnsureSteamRunning()
        {
            Stopwatch timer = Stopwatch.StartNew();
            StartupLog.Write($"Steam check START | Running={IsSteamProcessRunning()} | Ready={IsSteamReady()}");

            if (IsSteamReady())
            {
                StartupLog.Write("Steam already READY.");
                return null;
            }

            if (!IsSteamProcessRunning())
            {
                string steamPath = Registry.GetValue(@"HKEY_CURRENT_USER\Software\Valve\Steam", "SteamExe", null) as string;

                if (string.IsNullOrEmpty(steamPath) || !File.Exists(steamPath))
                {
                    StartupLog.Write("ERROR: Steam executable not found.");
                    return "Steam executable not found!";
                }

                ProcessStartInfo startInfo = new ProcessStartInfo
                {
                    FileName = Path.GetFullPath(steamPath),
                    Arguments = "-silent",
                    UseShellExecute = true
                };

                Process process = Process.Start(startInfo);
                StartupLog.Write($"Steam start requested | PID={process?.Id}");
            }

            try
            {
                Stopwatch waitTimer = Stopwatch.StartNew();
                Stopwatch stableTimer = new Stopwatch();
                bool ready = false;

                while (waitTimer.ElapsedMilliseconds < 60000)
                {
                    if (IsSteamReady())
                    {
                        if (!stableTimer.IsRunning) stableTimer.Start();
                        if (stableTimer.ElapsedMilliseconds >= 2000)
                        {
                            ready = true;
                            break;
                        }
                    }
                    else stableTimer.Reset();
                    await Task.Delay(250);
                }

                object regPid = Registry.GetValue(@"HKEY_CURRENT_USER\Software\Valve\Steam\ActiveProcess", "pid", 0);
                object activeUser = Registry.GetValue(@"HKEY_CURRENT_USER\Software\Valve\Steam\ActiveProcess", "ActiveUser", 0);

                StartupLog.Write($"Steam check END | Ready={ready} | RegPid={regPid} | ActiveUser={activeUser} | Wait={waitTimer.ElapsedMilliseconds}ms | Total={timer.ElapsedMilliseconds}ms");
                if (!ready) return "Timeout: Steam didn't start in time!";

                StartupLog.Write("Steam ready. Waiting 3 seconds...");
                await Task.Delay(3000);
                StartupLog.Write("Steam initialization delay finished.");
            }
            catch (Exception ex)
            {
                StartupLog.Write($"Steam ERROR: {ex}");
                return "Timeout: Steam didn't start in time!";
            }
            return null;
        }

        public string LaunchGame()
        {
            string portableDir = Path.Combine(Application.StartupPath, "portable-saac");
            switch (CurrentMode)
            {
                case LaunchMode.Steam:
                    if (IsRepentogonEnabled)
                    {
                        string isaacExe = Path.Combine(GamePath, "isaac-ng.exe");

                        if (!File.Exists(RepentogonPath)) return "RepentogonLauncher.exe not found!";
                        if (!File.Exists(isaacExe)) return "isaac-ng.exe not found in game folder!";

                        StartupLog.Write("REPENTOGON: Steam check passed.");
                        ProcessStartInfo AdminStart = new ProcessStartInfo
                        {
                            FileName = $"{RepentogonPath}",
                            Arguments = $"--basement-renovator --isaac=\"{isaacExe}\"",
                            UseShellExecute = true,
                            WorkingDirectory = Path.GetDirectoryName(RepentogonPath)
                        };

                        StartupLog.Write("REPENTOGON: Starting launcher...");
                        Process process = Process.Start(AdminStart);
                        StartupLog.Write($"REPENTOGON: Launch requested | PID={process?.Id}");
                    }
                    else
                    {
                        ProcessStartInfo AdminStart = new ProcessStartInfo
                        {
                            FileName = "steam://rungameid/250900",
                            UseShellExecute = true,
                        };
                        Process.Start(AdminStart);
                    }
                    break;
                case LaunchMode.Custom:
                    ProcessStartInfo AdminStartCustom = new ProcessStartInfo
                    {
                        FileName = Path.Combine(GamePath, "isaac-ng.exe"),
                        WorkingDirectory = GamePath,
                        UseShellExecute = true,
                    };
                    Process.Start(AdminStartCustom);
                    break;
                case LaunchMode.Portable:
                    ProcessStartInfo AdminStartPortable = new ProcessStartInfo
                    {
                        FileName = Path.Combine(portableDir, "isaac-ng.exe"),
                        WorkingDirectory = portableDir,
                        UseShellExecute = true,
                    };
                    Process.Start(AdminStartPortable);
                    break;
                default: return "Unknown launch mode selected!";
            }
            return null;
        }

        public bool DeleteNotExistedFolders()
        {
            string portableDir = Path.Combine(Application.StartupPath, "portable-saac");
            if (CurrentMode == LaunchMode.Portable && File.Exists(Path.Combine(portableDir, ".isaaclauncher-marker")))
            {
                try
                {
                    if (!DoesRepPlusExist && Directory.Exists(RepPlus)) Directory.Delete(RepPlus, true);
                    if (!DoesMyGamesExist && Directory.Exists(MyGames) && Directory.GetFileSystemEntries(MyGames).Length == 0) Directory.Delete(MyGames, false);
                    return true;
                }
                catch (IOException ex)
                {
                    Debug.WriteLine($"Ghost Mode IO error: {ex}");
                    return false;
                }
                catch (UnauthorizedAccessException ex)
                {
                    Debug.WriteLine($"Ghost Mode access denied: {ex}");
                    return false;
                }
            }
            return false;
        }



        public void ChangeIni(LaunchMode startMode, bool forceWindowed, AppSettings settings)
        {
            string user = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            string correctPath = Path.Combine(user, "My Games", "Binding of Isaac Repentance+");
            string portableDir = Path.Combine(Application.StartupPath, "portable-saac");
            if (!Directory.Exists(correctPath)) Directory.CreateDirectory(correctPath);
            switch (startMode)
            {
                case LaunchMode.Portable:
                    string portableIniPath = Path.Combine(portableDir, "options.ini");
                    if (File.Exists(portableIniPath) && !File.Exists(IniPath))
                    {
                        File.Copy(portableIniPath, IniPath, true);
                    }
                    break;
                default: break;
            }
            if (!File.Exists(IniPath))
            {
                File.WriteAllBytes(IniPath, Properties.Resources.iniOptions);
            }
            string[] Inilines = File.ReadAllLines(IniPath);
            string originalFullscreen = settings.OriginalFullscreen;
            if (forceWindowed)
            {
                if (string.IsNullOrWhiteSpace(settings.OriginalFullscreen))
                {
                    foreach (string line in Inilines)
                    {
                        if (line.StartsWith("Fullscreen="))
                        {
                            originalFullscreen = line.Split('=')[1];
                            settings.OriginalFullscreen = originalFullscreen;
                            AppConfig.Save(settings);
                            break;
                        }
                    }
                }
                else
                {
                    originalFullscreen = settings.OriginalFullscreen;
                }
            }
            else
            {
                if (!string.IsNullOrWhiteSpace(settings.OriginalFullscreen))
                {
                    originalFullscreen = settings.OriginalFullscreen;
                    settings.OriginalFullscreen = string.Empty;
                    AppConfig.Save(settings);

                }
            }

            for (int i = 0; i < Inilines.Length; i++)
            {
                if (Inilines[i].StartsWith("EnableMods="))
                {
                    if (AreModsEnabled == true) Inilines[i] = "EnableMods=1";
                    else Inilines[i] = "EnableMods=0";
                }
                if (Inilines[i].StartsWith("Fullscreen="))

                {
                    if (forceWindowed == true) Inilines[i] = "Fullscreen=0";
                    else if (forceWindowed == false && !string.IsNullOrWhiteSpace(originalFullscreen))
                    {
                        Inilines[i] = $"Fullscreen={originalFullscreen}";
                    }
                }
            }

            File.WriteAllLines(IniPath, Inilines);
        }

        public void StreakChecker(AppSettings settings)
        {
            DateTime now = DateTime.Now;
            bool hasValidLastRun = DateTime.TryParse(settings.LastRun,null,DateTimeStyles.RoundtripKind,out DateTime lastRun);
            DateTime today = now.Date;
            DateTime yesterday = today.AddDays(-1);
            if (!hasValidLastRun) settings.Streak = 1;
            else
            {
                DateTime lastRunDate = lastRun.ToLocalTime().Date;
                if (lastRunDate == yesterday) settings.Streak++;
                else if (lastRunDate < yesterday) settings.Streak = 1;
            }
            settings.LastRun = now.ToString("o");
            AppConfig.Save(settings);
        }

        public void SmartStart(bool areModsEnabled, bool isRepentogonEnabled, AppSettings settings)
        {
            DateTime utcNow = DateTime.UtcNow;
            DateTime lastReset = utcNow.Hour >= 10 ? new DateTime(utcNow.Year, utcNow.Month, utcNow.Day, 10, 0, 0, DateTimeKind.Utc) : new DateTime(utcNow.Year, utcNow.Month, utcNow.Day, 10, 0, 0, DateTimeKind.Utc).AddDays(-1);
            if (!string.IsNullOrWhiteSpace(settings.LastDailyRun) && DateTime.TryParse(settings.LastDailyRun, null, DateTimeStyles.RoundtripKind, out DateTime content))
            {
                if (content.ToUniversalTime() < lastReset)
                {
                    // If the last run was before today, disable mods and launch the game
                    AreModsEnabled = false;
                    IsRepentogonEnabled = false;

                    settings.DailyStreak++;
                    AppConfig.Save(settings);
                }
                // If the last run was today, enable mods and launch the game
                else
                {
                    AreModsEnabled = areModsEnabled;
                    IsRepentogonEnabled = isRepentogonEnabled;
                }
            }
            else
            {
                settings.DailyStreak = 1;
                AppConfig.Save(settings);
                AreModsEnabled = false;
                IsRepentogonEnabled = false;
            }
        }

        public async Task<string> InitializeAndLaunch(bool fullscreenEnabled, bool areModsEnabled, bool isRepentogonEnabled, AppSettings settings)
        {
            if (CurrentMode == LaunchMode.Steam)
            {
                string steamErr = await EnsureSteamRunning();
                if (steamErr != null) return steamErr;
            }
            if (IsSmartStart) SmartStart(AreModsEnabled, IsRepentogonEnabled, settings);
            StreakChecker(settings);
            ChangeIni(CurrentMode, fullscreenEnabled, settings);
            return LaunchGame();
        }
    }

    internal static class Program
    {
        private static void CleanupLegacyFiles()
        {
            if (!string.IsNullOrEmpty(typeof(Program).Assembly.Location)) return;
            string installDir = AppDomain.CurrentDomain.BaseDirectory;

            string[] obsoleteFiles =
            {
                "IsaacLauncherGUI.exe.old",
                "IsaacLauncherGUI.exe.config",
                "IsaacLauncherGUI.exe.config.old",
                "Microsoft.Bcl.AsyncInterfaces.dll",
                "Microsoft.WindowsAPICodePack.dll",
                "Microsoft.WindowsAPICodePack.Shell.dll",
                "NuGet.Versioning.dll",
                "ReaLTaiizor.dll",
                "System.Buffers.dll",
                "System.IO.Pipelines.dll",
                "System.Memory.dll",
                "System.Numerics.Vectors.dll",
                "System.Runtime.CompilerServices.Unsafe.dll",
                "System.Text.Encodings.Web.dll",
                "System.Text.Json.dll",
                "System.Threading.Tasks.Extensions.dll"
            };

            foreach (string file in obsoleteFiles)
            {
                TryDeleteFile(Path.Combine(installDir, file));

                if (!file.EndsWith(".old", StringComparison.OrdinalIgnoreCase)) TryDeleteFile(Path.Combine(installDir, file + ".old"));
            }
        }

        private static void TryDeleteFile(string path)
        {
            try
            {
                if (File.Exists(path) && (File.GetAttributes(path) & FileAttributes.ReparsePoint) == 0)
                {
                    File.Delete(path);
                    Debug.WriteLine($"Removed legacy file: {Path.GetFileName(path)}");
                }
            }
            catch (IOException ex)
            {
                Debug.WriteLine($"Legacy cleanup IO error: {ex}");
            }
            catch (UnauthorizedAccessException ex)
            {
                Debug.WriteLine($"Legacy cleanup access denied: {ex}");
            }
        }
        
        [STAThread]
        static void Main(string[] args)
        {

            if (args.Length > 0 && args[0] == "--update")
            {
                try
                {
                    if (args.Length != 4 || !int.TryParse(args[1], out int originalPid) || originalPid <= 0)
                        throw new InvalidOperationException("Invalid updater arguments.\n" + "Received " + args.Length + " arguments:\n" + string.Join("\n", args));

                    try
                    {
                        using (Process original = Process.GetProcessById(originalPid))
                        {
                            if (!original.WaitForExit(60000)) throw new TimeoutException("The original launcher did not close within 60 seconds.");
                        }
                    }
                    catch (ArgumentException)
                    {
                        // Original process has already exited.
                    }

                    string installDirectory = Path.GetFullPath(args[2]);
                    string updateDirectory = Path.GetFullPath(args[3]);
                    new Updater(installDirectory, updateDirectory).FinishUpdateProcess().GetAwaiter().GetResult();

                    string updatedLauncher = Path.Combine(installDirectory, "IsaacLauncherGUI.exe");
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = updatedLauncher,
                        WorkingDirectory = installDirectory,
                        UseShellExecute = true
                    });
                }
                catch (Exception ex)
                {
                    MessageBox.Show("The update failed.\n\n" + ex, "IsaacLauncher updater", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                return;
            }

            if (args.Length > 0 && args[0] == "--reminder")
            {
                AppSettings settings = AppConfig.Load();

                bool hasValidLastRun = DateTime.TryParse(settings.LastRun, null, DateTimeStyles.RoundtripKind, out DateTime lastRun);
                bool playedToday = hasValidLastRun && lastRun.ToLocalTime().Date == DateTime.Today;
                bool isaacRunning = Process.GetProcessesByName("isaac-ng").Length > 0;

                if (!playedToday && settings.StreakReminder && !isaacRunning)
                {
                    Application.EnableVisualStyles();
                    Application.SetCompatibleTextRenderingDefault(false);
                    Application.Run(new StreakReminder(settings.Streak, settings));
                }

                return;
            }

            // Clean up old temporary updater copies; do not delete arbitrary .old files.
            if (SingleInstanceManager.NotifyExistingInstanceAsync().GetAwaiter().GetResult()) return;
            Updater.CleanupOldWork();

            if (!IsRunningAsAdmin())
            {
                try
                {
                    Process.Start(new ProcessStartInfo
                    {
                        UseShellExecute = true,
                        FileName = Application.ExecutablePath,
                        Verb = "runas"
                    });
                    return;
                }
                catch
                {
                    // User declined elevation; run normally.
                }
            }



            using (SingleInstanceManager manager = new SingleInstanceManager())
            {
                if (!manager.TryAcquire())
                {
                    SingleInstanceManager.NotifyExistingInstanceAsync().GetAwaiter().GetResult();
                    return;
                }

                CleanupLegacyFiles();
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);

                IsaacLauncher form = new IsaacLauncher();
                manager.ShowWindowRequested += () => { if (!form.IsDisposed && form.IsHandleCreated) form.BeginInvoke(new Action(() => form.ShowMainWindow())); };

                var handle = form.Handle;
                manager.StartListening();


                try
                {
                    Application.Run(form);
                }
                finally
                {
                    manager.StopListeningAsync().GetAwaiter().GetResult();
                }
            }
        }

        private static bool IsRunningAsAdmin()
        {
            using (WindowsIdentity identity = WindowsIdentity.GetCurrent())
            {
                WindowsPrincipal principal = new WindowsPrincipal(identity);
                return principal.IsInRole(WindowsBuiltInRole.Administrator);
            }
        }
    }
}
