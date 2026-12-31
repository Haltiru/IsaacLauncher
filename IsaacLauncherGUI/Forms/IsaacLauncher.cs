//Form1.cs
using IsaacLauncherGUI.Properties;
using System.Runtime.InteropServices;
using static IsaacLauncherGUI.Launcher;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace IsaacLauncherGUI
{
    public partial class IsaacLauncher : Form
    {
        [DllImport("user32.dll")]
        private static extern bool SetForegroundWindow(IntPtr hWnd);

        [DllImport("user32.dll")]
        private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

        private const int SW_RESTORE = 9;
        private bool _loadingSettings = false;
        private bool _isUpdatingProfileComboBox = false;
        private ProfileManager _profileManager = new ProfileManager();
        private Profile _activeProfile = null;
        private ModmanagerForm _modManagerForm = null;
        private ModManager _modManager;
        private bool _updatingModeUI = false;
        private int _lastProfileIndex = 0;
        private UpdateManager _updateManager;
        private Dictionary<Button, TabPage> buttonTabPages = new Dictionary<Button, TabPage>();
        ToolTip mainToolTip = new ToolTip();
        private readonly Timer _sessionTimer = new Timer();
        private readonly Stopwatch _sessionStopwatch = new Stopwatch();
        private readonly Timer _dailyRunTimer = new Timer();
        private enum PlayButtonState { Play, Stop, Starting }
        private enum GameStatus { Stopped, Starting, Running, Stopping }
        private GameStatus _currentGameStatus = GameStatus.Stopped;
        private static readonly Color DisabledColor = Color.FromArgb(110, 110, 110);
        public IsaacLauncher()
        {
            InitializeComponent();

            _sessionTimer.Interval = 1000;
            _sessionTimer.Tick += SessionTimer_Tick;

            _dailyRunTimer.Tick += DailyRunTimer_Tick;

            buttonTabPages.Add(launcherButton, launcherPage);
            buttonTabPages.Add(settingsButton, settingsPage);
            buttonTabPages.Add(toolsButton, toolsPage);
            buttonTabPages.Add(aboutButton, aboutPage);

#if !DEBUG
            label6.Visible = false;
            portableCreate.Visible = false;
            label6.Dispose();
            portableCreate.Dispose();

#elif DEBUG
            label6.Visible = true;
            portableCreate.Visible = true;
            portableCreate.Click += StartPortable;
#endif
            this.SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint, true);
            this.UpdateStyles();

            FontManager.ApplyFont(this);
            UIHelper.ApplyHoverEffects(this);
            this.Icon = Properties.Resources.IsaacLauncher_Icon;
        }


#if DEBUG

        private async void StartPortable(object sender, EventArgs e)
        {
            portableCreate.Enabled = false;
            if (string.IsNullOrWhiteSpace(pathText.Text) || !Directory.Exists(pathText.Text))
            {
                await PopupManager.ShowAsync(this, "INVALID PATH", "Please select a valid Isaac game folder before creating a portable version.", "OK", null, null, SystemSounds.Hand);
                portableCreate.Enabled = true;
                return;
            }
            PortableIsaacLauncher startPortable = new PortableIsaacLauncher(pathText.Text);
            string err = await Task.Run(() => startPortable.MakeIsaacPortable());

            if (string.IsNullOrEmpty(err))
            {
                await PopupManager.ShowAsync(this, "SUCCESS", "Portable version created successfully!", "OK", null, null, SystemSounds.Asterisk);

            }
            else
            {
                await PopupManager.ShowAsync(this, "PORTABLE CREATION ERROR", err, "OK", null, null, SystemSounds.Hand);
            }
            portableCreate.Enabled = true;

        }

#endif
        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);

            if (OperatingSystem.IsWindowsVersionAtLeast(10, 0, 22000))
            {
                int captionColor = ColorTranslator.ToWin32(Color.FromArgb(95, 58, 48));
                int textColor = ColorTranslator.ToWin32(Color.White);
                int borderColor = ColorTranslator.ToWin32(Color.FromArgb(60, 60, 70));

                _ = DwmSetWindowAttribute(Handle, 35, ref captionColor, sizeof(int));
                _ = DwmSetWindowAttribute(Handle, 36, ref textColor, sizeof(int));
                _ = DwmSetWindowAttribute(Handle, 34, ref borderColor, sizeof(int));
            }
            else if (OperatingSystem.IsWindowsVersionAtLeast(10, 0, 17763)) // Windows 10
            {
                object value = Registry.GetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize", "AppsUseLightTheme", 1);

                int useDark = (value is int i && i == 0) ? 1 : 0;
                int attr = OperatingSystem.IsWindowsVersionAtLeast(10, 0, 18985) ? 20 : 19;
                _ = DwmSetWindowAttribute(Handle, attr, ref useDark, sizeof(int));
            }
        }
        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= 0x02000000;
                return cp;
            }
        }
        private void ShowAndFocusWindow()
        {
            if (InvokeRequired)
            {
                BeginInvoke(ShowAndFocusWindow);
                return;
            }

            if (!Visible) Show();
            if (WindowState == FormWindowState.Minimized) ShowWindow(Handle, SW_RESTORE);

            SetForegroundWindow(Handle);
            Activate();
        }

        private int GetRealSeconds()
        {
            return 1000 - (int)(DateTime.UtcNow.Ticks % TimeSpan.TicksPerSecond / TimeSpan.TicksPerMillisecond);
        }

        private async void EnsureModManager()
        {
            string targetPath = portable.Checked ? Path.Combine(Application.StartupPath, "portable-saac") : pathText.Text;

            if (string.IsNullOrWhiteSpace(targetPath) || !Directory.Exists(targetPath)) return;
            bool needsReload = _modManager == null || !string.Equals(_modManager.GamePath, targetPath, StringComparison.OrdinalIgnoreCase);
            if (needsReload)
            {
                _modManager = new ModManager(targetPath);
                _modManager.SortMods(out string message);
                if (message != null) await PopupManager.ShowAsync(this, "MOD MANAGER ERROR", message, "OK", null, null, SystemSounds.Hand);
            }
        }

        private string GetUniqueProfileName(string baseName)
        {
            if (_profileManager.GetProfile(baseName) == null) return baseName;

            int n = 2;
            while (_profileManager.GetProfile($"{baseName} ({n})") != null) n++;
            return $"{baseName} ({n})";
        }
        private void SessionTimer_Tick(object sender, EventArgs e)
        {
            PlaytimeTracker.UpdateSessionTime(_sessionStopwatch, sessionTime);
            PlaytimeTracker.UpdateTotalPlaytime(_sessionStopwatch, totalTime, _settings);
        }
        private void InitializeToolTips()
        {
            var tooltips = new Dictionary<Control, string>
        {
            { modsToolTip, "If checked, Isaac starts with mods enabled.\nSmart Start can override this setting while a Daily Run is available." },
            { smartStartTooltip, "While IsaacLauncher has not recorded a completed Daily Run for the current cycle (resets at 10:00 UTC), Smart Start launches Isaac without mods and REPENTOGON.\nAfter you complete a Daily Run in a monitored session, IsaacLauncher checks your save data when the game closes.\nOnce the completion is detected, your normal launch settings are restored until the next reset.\nIsaacLauncher must remain running while you play." },
            { borderlessFullscreenTooltip, "If checked, Isaac starts in borderless fullscreen mode." },
            { customToolTip, "If checked, the launcher starts Isaac from the game folder specified below.\n(Custom installation)" },
            { portableToolTip, "If checked, the launcher starts the portable copy of Isaac from the portable-saac folder next to the launcher." },
            { instantLaunchToolTip, "If checked, Isaac starts automatically when the launcher opens.\nIf the game is already running, no additional instance is started." },
            { ghostModeTooltip, "If checked, Ghost Mode automatically deletes the My Games\\Binding of Isaac Repentance+ folder after the portable game closes, but only if the folder did not exist before the session.\nALL contents of this folder will be deleted, including save files, backups, logs, and options.ini.\nThe My Games folder itself is deleted only if it was created during the session and is empty.\nOnly works with a supported portable installation." },
            { systemTrayToolTip, "If checked, the launcher minimizes to the system tray instead of closing." },
            { startInSystemTrayToolTip, "If checked, the launcher starts minimized to the system tray." },
            { repentogonToolTip, "If checked, the launcher attempts to start REPENTOGON.\n(Steam launch mode only)" },
            { repentogonPathToolTip, "The path to REPENTOGONLauncher.exe.\nOnly used in Steam launch mode." },
            { gamePathToolTip, "The path to the Isaac game folder.\nThe folder must contain isaac-ng.exe.\nUsed by the Mod Manager, Custom launch mode, and REPENTOGON in Steam launch mode." },
            { backupBeforePlayToolip, "If checked, the launcher creates a backup of your save files before starting Isaac." },
            { StreakReminderToolTip, "If checked, a daily reminder is scheduled for 20:00 using Windows Task Scheduler.\nIt appears only if no launch request has been recorded by IsaacLauncher today and Isaac is not already running." }
        };
            UIHelper.SetToolTips(mainToolTip, tooltips);
        }

        private void SetCheckBoxEnabled(CheckBox box, bool enabled)
        {
            if (!enabled) box.Checked = false;
            box.AutoCheck = enabled;
            box.ForeColor = enabled ? Color.White : DisabledColor;
        }

        private void UpdateLaunchModeUI()
        {
            SetCheckBoxEnabled(portable, !custom.Checked);
            SetCheckBoxEnabled(custom, !portable.Checked);

            bool isSteam = GetLaunchMode() == LaunchMode.Steam;

            SetCheckBoxEnabled(repentogonCheckbox, isSteam);
        }

        private void DailyRunTimer_Tick(object sender, EventArgs e)
        {
            _dailyRunTimer.Interval = GetRealSeconds();
            bool isDailyRunAvailable = DailyRunHelper.IsDailyRunAvailable(_settings);
            ChangeNextDailyRunTimeState(isDailyRunAvailable);
        }

        private void ChangeNextDailyRunTimeState(bool isDailyRunAvailable)
        {
            if (isDailyRunAvailable)
            {
                NextDailyRunTime.Text = "AVAILABLE!";
                NextDailyRunTime.ForeColor = Color.FromArgb(142, 170, 126);
                _dailyRunTimer.Stop();
                return;
            }
            else
            {
                string nextDailyRunTime = PlaytimeTracker.FormatTime(DailyRunHelper.GetTimeUntilNextReset(), true);
                NextDailyRunTime.ForeColor = Color.FromArgb(84, 76, 74);
                NextDailyRunTime.Text = nextDailyRunTime;
            }
        }

        private void UpdateDailyRunTimerUI()
        {
            bool isDailyRunAvailable = DailyRunHelper.IsDailyRunAvailable(_settings);
            ChangeNextDailyRunTimeState(isDailyRunAvailable);
            if (!isDailyRunAvailable)
            {
                _dailyRunTimer.Interval = GetRealSeconds();
                _dailyRunTimer.Start();
            }
        }

        private void UpdateStreakUI()
        {
            bool isSmart = smart.Checked;
            bool dedicationCompleted = _settings.DailyStreak >= 31;
            string dailyStreak = _settings.DailyStreak.ToString();
            string streak = _settings.Streak.ToString();
            int runsNeeded = Math.Max(0, 31 - _settings.DailyStreak);

            StreakCounterText.Text = isSmart ? "Daily Runs" : "Streak";

            if (isSmart && !dedicationCompleted)
            {
                panel9.Height = 228;
                DailyRunCounter.Text = $"{dailyStreak}/31";
                NextDailyRunCounterLabel.Location = new Point(17, 190);
                NextDailyRunTime.Location = new Point(139, 190);
                UpdateDailyRunTimerUI(); 
            }     
            else if (isSmart && dedicationCompleted) 
            {
                panel9.Height = 205;
                NextDailyRunCounterLabel.Location = new Point(17, 166);
                NextDailyRunTime.Location = new Point(139, 166);
                DailyRunCounter.Text = $"{dailyStreak}";
                UpdateDailyRunTimerUI();
            }
            else if (!isSmart)
            {
                panel9.Height = 180;
                _dailyRunTimer.Stop();
                NextDailyRunCounterLabel.Location = new Point(17, 190);
                NextDailyRunTime.Location = new Point(139, 190);
            }

            DailyRunCounter.Visible = isSmart;
            moreRuns.Visible = isSmart && !dedicationCompleted;
            Runs.Visible = isSmart && !dedicationCompleted;
            label9.Visible = isSmart && !dedicationCompleted;
            NextDailyRunTime.Visible = isSmart;
            NextDailyRunCounterLabel.Visible = isSmart;

            label10.Visible = !isSmart;

            if (isSmart) label26.Text = dailyStreak == "1" ? "Run" : "Runs";
            else label26.Text = streak == "1" ? "Day" : "Days";


            moreRuns.Text = $"{runsNeeded}";
            Runs.Text = runsNeeded == 1 ? "run" : "runs";
            label10.Text = streak;
        }

        private void UpdatePortableUI()
        {
            bool isPortable = portable.Checked;

            ghost.Visible = isPortable;
            ghostModeTooltip.Visible = isPortable;

            gamePathToolTip.Visible = !isPortable;
            pathText.Visible = !isPortable;
            pathLine.Visible = !isPortable;
            gameExeLabel.Visible = !isPortable;

            portableCreate.Enabled = !isPortable;

            if (!isPortable) ghost.Checked = false;
        }

        private void UpdateModeUI()
        {
            if (_updatingModeUI) return;

            _updatingModeUI = true;
            try
            {
                UpdateLaunchModeUI();
                UpdatePortableUI();
            }
            finally { _updatingModeUI = false; }
        }

        public void UpdateUI()
        {
            UpdateModeUI();
            UpdateStreakUI();
            UpdateGameInfo();
        }

        private void SetActiveButton(Button selectedButton) { UIHelper.SetActiveNavigationButton(selectedButton, tabControl1, buttonTabPages); }
        private void NavigationButton_Click(object sender, EventArgs e) { SetActiveButton(sender as Button); }
        private void SetPlayButtonState(PlayButtonState playButtonState)
        {
            switch (playButtonState)
            {
                case PlayButtonState.Play:
                    playButton.Text = "Play";
                    playButton.Enabled = true;
                    break;
                case PlayButtonState.Stop:
                    playButton.Text = "Stop";
                    playButton.Enabled = true;
                    playButton.BackgroundImage = Properties.Resources.redbutton;
                    playButton.ForeColor = Color.White;
                    break;
                case PlayButtonState.Starting:
                    playButton.Text = "Starting...";
                    playButton.Enabled = false;
                    break;
            }
            if (playButtonState != PlayButtonState.Stop)
            {
                playButton.BackgroundImage = Properties.Resources.button;
                playButton.ForeColor = Color.FromArgb(84, 76, 74);
            }
        }

        private void SetGameStatus(GameStatus gamestatus)
        {
            _currentGameStatus = gamestatus;
            switch (gamestatus)
            {
                case GameStatus.Stopped:
                    label17.Text = "Stopped";
                    label17.ForeColor = Color.FromArgb(84, 76, 74);
                    break;
                case GameStatus.Starting:
                    label17.Text = "Starting";
                    label17.ForeColor = Color.FromArgb(125, 72, 0);
                    break;
                case GameStatus.Running:
                    label17.Text = "Running";
                    label17.ForeColor = Color.Green;
                    break;
                case GameStatus.Stopping:
                    label17.Text = "Stopping";
                    label17.ForeColor = Color.Orange;
                    break;
            }
            if (_currentGameStatus == GameStatus.Stopped && _settings != null && !_loadingSettings) UpdateGameInfo();
        }

        //private void RefreshDailyRunFromSave(int slot)
        //{
        //    List<string> saves = SavePathFinder.GetSaveList(GetLaunchMode());

        //    MessageBox.Show(
        //        $"Launch mode: {GetLaunchMode()}\n" +
        //        $"Save count: {saves.Count}\n" +
        //        string.Join("\n", saves.Select((x, i) => $"Slot {i + 1}: {x ?? "NULL"}"))
        //    );

        //    if (slot < 1 || slot > saves.Count)
        //        return;

        //    string savePath = saves[slot - 1];

        //    if (savePath == null)
        //    {
        //        MessageBox.Show($"Save slot {slot} does not exist.");
        //        return;
        //    }

        //    int? dailyRunCount = SaveFileReader.GetDailyRunCount(savePath);

        //    if (dailyRunCount == null)
        //    {
        //        MessageBox.Show("Could not read the Daily Run counter from this save.");
        //        return;
        //    }

        //    _settings.DailyStreak = dailyRunCount.Value;
        //    DailyRunCounter.Text = dailyRunCount.Value.ToString();

        //    UpdateStreakUI();
        //}

        public async Task<string> FindIsaac(bool enableFullscreen, Launcher launcher, bool ghostMode)
        {
            Process isaac = null;
            bool isPortable = launcher.CurrentMode == LaunchMode.Portable;
            Dictionary<string, int> before = new Dictionary<string, int>();
            try
            {
                before = DailyRunTracker.GetSaveSnapshot(launcher.CurrentMode);

                StartupLog.Write($"GameStartupMonitor START | Repentogon={launcher.IsRepentogonEnabled}");
                GameStartupResult gameProcessResult = await Task.Run(() => GameStartupMonitor.WaitForGameStartupAsync(launcher.IsRepentogonEnabled));
                isaac = gameProcessResult.Process;

                if (isaac == null)
                {
                    StartupLog.Write($"GameStartupMonitor FAILED: {gameProcessResult.ErrorMessage}");
                    return gameProcessResult.ErrorMessage;
                }

                StartupLog.Write($"Isaac detected successfully | PID={isaac.Id}");

                if (enableFullscreen)
                {
                    bool result = GameWindowManager.ApplyBorderlessFullscreen(isaac);
                    if (!result) Debug.WriteLine("Failed to apply borderless fullscreen.");
                }

                if (!isaac.HasExited)
                {
                    SetPlayButtonState(PlayButtonState.Stop);
                    SetGameStatus(GameStatus.Running);
                    _sessionStopwatch.Restart();
                    PlaytimeTracker.UpdateSessionTime(_sessionStopwatch, sessionTime);
                    _sessionTimer.Start();
                }
                await GameProcessMonitor.WaitForExitAsync(isaac);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"FindIsaac error: {ex}");
                return $"Failed to monitor Isaac: {ex.Message}";
            }
            finally
            {
                _sessionTimer.Stop();

                if (_sessionStopwatch.IsRunning)
                {
                    _sessionStopwatch.Stop();
                    _settings.LastSessionSeconds = (long)_sessionStopwatch.Elapsed.TotalSeconds;
                    _settings.LauncherPlaytimeSeconds += (long)_sessionStopwatch.Elapsed.TotalSeconds;
                    AppConfig.Save(_settings);

                    PlaytimeTracker.UpdateSessionTime(_sessionStopwatch, sessionTime);
                    PlaytimeTracker.UpdateTotalPlaytime(_sessionStopwatch, totalTime, _settings);

                }
                SetPlayButtonState(PlayButtonState.Play);
                SetGameStatus(GameStatus.Stopped);

                bool hasExited = await GameSessionManager.FinalizeGameSessionAsync(isaac, before, launcher,_settings, this, ghostMode, isPortable);
                StartupLog.Write($"Game monitoring finished | GameExited={hasExited}");

                UpdateStreakUI();
            }
            return null;
        }

        public LaunchMode GetLaunchMode()
        {
            if (custom.Checked) return LaunchMode.Custom;
            if (portable.Checked) return LaunchMode.Portable;
            return LaunchMode.Steam;
        }

        private async Task<bool> CheckForErrors(string errorMessage)
        {
            if (string.IsNullOrEmpty(errorMessage)) return false;
            ShowMainWindow();
            await PopupManager.ShowAsync(this, "LAUNCH ERROR", errorMessage, "OK", null, null, SystemSounds.Hand);
            return true;
        }

        public async Task StartGame(Launcher launcher)
        {
            bool BorderlessEnabled = borderless.Checked;
            bool ModsEnabled = mods.Checked;
            bool RepentogonEnabled = repentogonCheckbox.Checked;
            bool isBackupBeforePlayEnabled = backupBeforePlayCheckbox.Checked;
            bool ghostMode = ghost.Checked;

            if (isBackupBeforePlayEnabled)
            {
                try
                {
                    SaveManager saveManager = new SaveManager(portable.Checked);
                    saveManager.Save(true);
                }
                catch (Exception ex)
                {
                    ShowMainWindow();
                    await PopupManager.ShowAsync(this, "BACKUP FAILED", $"An error occurred while backing up your saves: {ex.Message}", "OK", null, null, SystemSounds.Hand);
                    SetPlayButtonState(PlayButtonState.Play);
                    SetGameStatus(GameStatus.Stopped);
                    return;
                }
            }


            string hiba = await Task.Run(() => launcher.InitializeAndLaunch(BorderlessEnabled, ModsEnabled, RepentogonEnabled, _settings));
            UpdateStreakUI();
            if (await CheckForErrors(hiba))
            {
                SetPlayButtonState(PlayButtonState.Play);
                SetGameStatus(GameStatus.Stopped);
                return;
            }

            UpdateRunningGameInfo(launcher);
            hiba = await FindIsaac(BorderlessEnabled, launcher, ghostMode);
            if (await CheckForErrors(hiba)) return;
        }

        private async Task LaunchGameAsync(bool isInstantLaunch, bool isReminderLaunch = false)
        {
            try
            {

                StartupLog.Write("========== NEW GAME LAUNCH ==========");
                StartupLog.Write(
                    $"Mode={GetLaunchMode()} | Repentogon={repentogonCheckbox.Checked} | " +
                    $"SmartStart={smart.Checked} | Mods={mods.Checked}");

                Process[] Isaac = Process.GetProcessesByName("isaac-ng");
                if (Isaac.Length > 0)
                {
                    if (isInstantLaunch || isReminderLaunch) return;

                    try
                    {
                        Isaac[0].Kill();
                        return;
                    }
                    catch (Exception ex)
                    {
                        await PopupManager.ShowAsync(this, "ERROR", $"Failed to stop the game: {ex.Message}", "OK", null, null, SystemSounds.Hand);
                        return;
                    }
                }
                SetPlayButtonState(PlayButtonState.Starting);
                SetGameStatus(GameStatus.Starting);
                LaunchMode ModeRequested = GetLaunchMode();
                Launcher isaacLauncher = new Launcher(ModeRequested, mods.Checked, pathText.Text, repentogonCheckbox.Checked, repentogonPathText.Text, smart.Checked);
                await StartGame(isaacLauncher);

            }
            catch (Exception ex)
            {
                StartupLog.Write($"LAUNCH ERROR: {ex}");
                ShowMainWindow();
                await PopupManager.ShowAsync(this, "ERROR", $"An unexpected error occurred: {ex.Message}", "OK", null, null, SystemSounds.Hand);
                SetPlayButtonState(PlayButtonState.Play);
                SetGameStatus(GameStatus.Stopped);
            }
        }

        private async void PlayButton_Click(object sender, EventArgs e) { await LaunchGameAsync(false); }

        private async void BackupButton_Click(object sender, EventArgs e)
        {
            try
            {
                SaveManager saveManager = new SaveManager(portable.Checked);
                saveManager.Save();
                await PopupManager.ShowAsync(this, "BACKUP COMPLETE", "Your saves have been backed up successfully!", "OK", null, null, SystemSounds.Asterisk);
            }
            catch (Exception ex)
            {
                await PopupManager.ShowAsync(this, "BACKUP FAILED", $"An error occurred while backing up your saves: {ex.Message}", "OK", null, null, SystemSounds.Hand);
            }
        }

        private async void OpenBackupFolderButton(object sender, EventArgs e)
        {
            try
            {
                SaveManager saveManager = new SaveManager(portable.Checked);
                saveManager.OpenBackupFolder();
            }
            catch (Exception ex) { await PopupManager.ShowAsync(this, "ERROR", $"An error occurred while trying to open the backup folder: {ex.Message}", "OK", null, null, SystemSounds.Hand); }
        }

        private async void ghost_CheckedChanged(object sender, EventArgs e)
        {
            if (!ghost.Checked || _loadingSettings) return;

            var choice = await PopupManager.ShowAsync(
            this,
            "ENABLE GHOST MODE?",
            "Ghost Mode automatically deletes the My Games\\Binding of Isaac Repentance+ folder after the portable game closes, if the folder did not exist before the session.\n\n" +
            "IMPORTANT: ALL contents of this folder will be permanently deleted, including save files, backups, logs, and options.ini. Make sure you have backups of anything you want to keep!\n\n" +
            "Only use Ghost Mode with a supported portable installation.",
            "YES", "NO", null, SystemSounds.Exclamation);

            if (choice != PopupUserControl.PopupChoice.Primary) ghost.Checked = false;
        }

        private void UpdateGameInfo()
        {
            if (_currentGameStatus != GameStatus.Stopped) return;
            SetGameInfo(GetLaunchMode(), mods.Checked, repentogonCheckbox.Checked);
        }

        private void UpdateRunningGameInfo(Launcher launcher)
        {
            LaunchMode mode = launcher.CurrentMode;
            SetGameInfo(mode, launcher.AreModsEnabled, launcher.IsRepentogonEnabled);
        }

        private void SetGameInfo(LaunchMode mode, bool modsEnabled, bool repentogonEnabled)
        {
            label23.Text = mode.ToString();
            label25.Text = $"{(repentogonEnabled ? "ON" : "OFF")} / {(modsEnabled ? "ON" : "OFF")}";
        }

        private async void smart_CheckedChanged(object sender, EventArgs e)
        {
            if (_loadingSettings || _settings == null) return;

            if (sender == portable || sender == custom) UpdateModeUI();
            else if (sender == smart) UpdateStreakUI();

            if (smart.Checked && !_settings.DailyRunProgressInitialized)
            {
                await DailyRunTracker.StartDailyRunProgressInitializing(_settings, GetLaunchMode(), this);
                UpdateStreakUI();
            }

            UpdateGameInfo();
        }
        private async void BrowseGamePath(object sender, EventArgs e)
        {
            string selectedFolder = FileDialogHelper.SelectFolder("Select your Isaac game folder");
            if (selectedFolder == null) return;
            if (File.Exists(Path.Combine(selectedFolder, "isaac-ng.exe"))) pathText.Text = selectedFolder;
            else
            {
                await PopupManager.ShowAsync(this, "INVALID FOLDER", "The selected folder does not contain isaac-ng.exe. Please select the correct Isaac game folder.", "OK", null, null, SystemSounds.Hand);
                pathText.Text = _settings.GamePath;
            }
        }

        private async void BrowseRepentogonPath(object sender, EventArgs e)
        {
            string repentogonExePath = FileDialogHelper.SelectFile("Search for your Repentogon Launcher exe!", "Executable", "*.exe");
            if (repentogonExePath == null) return;
            if (Path.GetFileName(repentogonExePath).Equals("REPENTOGONLauncher.exe", StringComparison.OrdinalIgnoreCase)) repentogonPathText.Text = repentogonExePath;
            else
            {
                await PopupManager.ShowAsync(this, "INVALID FILE", "The selected file is not REPENTOGONLauncher.exe. Please select the correct Repentogon Launcher executable.", "OK", null, null, SystemSounds.Hand);
                repentogonPathText.Text = _settings.RepentogonPath;
            }
        }

        private void OpenLinkOnClick(object sender, EventArgs e)
        {
            if (sender is Button clickedbutton)
            {
                string url = clickedbutton.Tag as string;
                if (!string.IsNullOrWhiteSpace(url)) BrowserHelper.OpenUrl(url);
            }
        }

        private async void CheckForUpdatesButton_Click(object sender, EventArgs e)
        {
            checkForUpdatesButton.Enabled = false;
            try { await _updateManager.CheckForUpdateAsync(false); }
            catch (Exception ex) { await PopupManager.ShowAsync(this, "ERROR", $"An unexpected error occurred while checking for updates: {ex.Message}", "OK", null, null, SystemSounds.Hand); }
            finally { checkForUpdatesButton.Enabled = true; }
        }

        private void UpdateProfileButtons()
        {
            int i = ProfileSelection.SelectedIndex;
            deleteProfile.Visible = i > 0 && i < ProfileSelection.Items.Count - 1;
            exportButton.Visible = i > 0 && i < ProfileSelection.Items.Count - 1;
        }

        private async void ApplyProfile(Profile profile)
        {
            if (profile == null) return;
            mods.Checked = profile.ModsEnabled;
            smart.Checked = profile.SmartStartEnabled;

            if (profile.RepentogonEnabled && GetLaunchMode() == LaunchMode.Steam) repentogonCheckbox.Checked = true;
            else repentogonCheckbox.Checked = false;
            EnsureModManager();
            if (_modManager == null) return;
            string firstError = null;
            foreach (var mod in _modManager.Mods)
            {
                var savedMod = profile.ModList.FirstOrDefault(m => string.Equals(m.FolderName, mod.FolderName, StringComparison.OrdinalIgnoreCase));
                if (savedMod != null)
                {
                    _modManager.SetModState(mod, savedMod.IsEnabled, out string message);
                    firstError ??= message;
                }
                else
                {
                    _modManager.SetModState(mod, false, out string message);
                    firstError ??= message;
                }
            }
            if (_modManagerForm != null && !_modManagerForm.IsDisposed) _modManagerForm.RefreshLists();
            if (firstError != null) await PopupManager.ShowAsync(this, "MOD MANAGER ERROR", firstError, "OK", null, null, SystemSounds.Hand);
        }

        private void ProfileComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isUpdatingProfileComboBox) return;
            int selectedIndex = ProfileSelection.SelectedIndex;
            UpdateProfileButtons();
            if (selectedIndex == 0)
            {
                _lastProfileIndex = 0;
                _activeProfile = null;
                return;
            }
            else if (selectedIndex != ProfileSelection.Items.Count - 1)
            {
                _lastProfileIndex = selectedIndex;
                _activeProfile = _profileManager.GetProfile(ProfileSelection.SelectedItem.ToString());
                ApplyProfile(_activeProfile);
                return;
            }
            else
            {
                NewProfileCreate_click();
            }
        }

        private void cancellProfileButton_Click(object sender, EventArgs e)
        {
            _isUpdatingProfileComboBox = true;
            NewProfilePanel.Visible = false;
            ProfileSelection.SelectedIndex = _lastProfileIndex;
            _isUpdatingProfileComboBox = false;
        }

        private async void createProfileButton_Click(object sender, EventArgs e)
        {
            EnsureModManager();
            string profileName = ProfileNameTextBox.Text.Trim();
            bool modsEnabled = mods.Checked;
            bool smartStartEnabled = smart.Checked;
            bool repentogonEnabled = repentogonCheckbox.Checked;
            _profileManager.TryCreate(profileName, modsEnabled, smartStartEnabled, repentogonEnabled, _modManager?.Mods ?? Enumerable.Empty<ModItem>(), out Profile profile, out string error);
            if (error != null)
            {
                await PopupManager.ShowAsync(this, "PROFILE CREATION ERROR", error, "OK", null, null, SystemSounds.Hand);
                return;
            }
            if (_profileManager.AddProfile(profile, out error))
            {
                _activeProfile = profile;
                NewProfilePanel.Visible = false;
                int insertIndex = ProfileSelection.Items.Count - 1;
                ProfileSelection.Items.Insert(insertIndex, profile.Name);
                _isUpdatingProfileComboBox = true;
                ProfileSelection.SelectedIndex = insertIndex;
                _isUpdatingProfileComboBox = false;
                _lastProfileIndex = insertIndex;
            }
            else await PopupManager.ShowAsync(this, "PROFILE CREATION ERROR", error, "OK", null, null, SystemSounds.Hand);
            UpdateProfileButtons();
            ProfileConfig.Save(_profileManager.Profiles, out string message);
            if (message != null) await PopupManager.ShowAsync(this, "PROFILE SAVE ERROR", message, "OK", null, null, SystemSounds.Hand);
        }

        private async void DeleteProfileButton_Click(object sender, EventArgs e)
        {
            int index = ProfileSelection.SelectedIndex;
            if (index <= 0 || index >= ProfileSelection.Items.Count - 1) return;
            string name = ProfileSelection.SelectedItem.ToString();

            var choice = await PopupManager.ShowAsync(this, "DELETE PROFILE?", $"Are you sure you want to delete the profile named '{name}'? This action cannot be undone.", "YES", "NO", null, SystemSounds.Exclamation);
            if (choice == PopupUserControl.PopupChoice.Primary)
            {

                if (!_profileManager.RemoveProfile(name, out string error))
                {
                    await PopupManager.ShowAsync(this, "PROFILE DELETE ERROR", error, "OK", null, null, SystemSounds.Hand);
                    return;
                }
                _isUpdatingProfileComboBox = true;
                ProfileSelection.Items.Remove(name);
                ProfileSelection.SelectedIndex = 0;
                UpdateProfileButtons();
                _isUpdatingProfileComboBox = false;

                _activeProfile = null;
                _lastProfileIndex = 0;
                ProfileConfig.Save(_profileManager.Profiles, out string message);
                if (message != null) await PopupManager.ShowAsync(this, "PROFILE SAVE ERROR", message, "OK", null, null, SystemSounds.Hand);
            }
        }

        private void NewProfileCreate_click()
        {
            createProfileButton.Enabled = false;
            NewProfilePanel.Visible = true;
            ProfileNameTextBox.Clear();
            ProfileNameTextBox.Focus();
        }

        private void ProfileNameTextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(ProfileNameTextBox.Text)) createProfileButton.Enabled = true;
            else createProfileButton.Enabled = false;
        }

        private void ProfileNameBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                createProfileButton_Click(sender, e);
            }
            else if (e.KeyCode == Keys.Escape)
            {
                e.SuppressKeyPress = true;
                cancellProfileButton_Click(sender, e);
            }
        }

        private static string SanitizeFileName(string name)
        {
            foreach (char c in Path.GetInvalidFileNameChars()) name = name.Replace(c, '_');
            return name;
        }
        private async void ExportButton_Clicked(object sender, EventArgs e)
        {
            var profile = _profileManager.GetProfile(ProfileSelection.SelectedItem.ToString());
            if (profile == null) return;

            using var dialog = new SaveFileDialog
            {
                Filter = "IsaacLauncher profile (*.json)|*.json",
                FileName = SanitizeFileName(profile.Name) + ".json"
            };
            if (dialog.ShowDialog(this) != DialogResult.OK) return;

            if (!ProfileExchange.Export(profile, dialog.FileName, out string error))
            {
                await PopupManager.ShowAsync(this, "EXPORT ERROR", error, "OK", null, null, SystemSounds.Hand);
                return;
            }
        }

        private async void ImportButton_Clicked(object sender, EventArgs e)
        {
            using var dialog = new OpenFileDialog
            {
                Filter = "IsaacLauncher profile (*.json)|*.json"
            };
            if (dialog.ShowDialog(this) != DialogResult.OK) return;
            if (!ProfileExchange.Import(dialog.FileName, out Profile importedProfile, out string error))
            {
                await PopupManager.ShowAsync(this, "IMPORT ERROR", error, "OK", null, null, SystemSounds.Hand);
                return;
            }
            importedProfile.Name = GetUniqueProfileName(importedProfile.Name);
            if (!_profileManager.AddProfile(importedProfile, out error))
            {
                await PopupManager.ShowAsync(this, "IMPORT ERROR", error, "OK", null, null, SystemSounds.Hand);
                return;
            }

            int insertIndex = ProfileSelection.Items.Count - 1;
            ProfileSelection.Items.Insert(insertIndex, importedProfile.Name);

            _isUpdatingProfileComboBox = true;
            ProfileSelection.SelectedIndex = insertIndex;
            _isUpdatingProfileComboBox = false;
            _lastProfileIndex = insertIndex;
            _activeProfile = importedProfile;

            ProfileConfig.Save(_profileManager.Profiles, out string message);
            if (message != null) await PopupManager.ShowAsync(this, "PROFILE SAVE ERROR", message, "OK", null, null, SystemSounds.Hand);
            else await PopupManager.ShowAsync(this, "PROFILE SAVED", "The imported profile has been saved successfully!", "OK", null, null, SystemSounds.Asterisk);


            EnsureModManager();
            ApplyProfile(_activeProfile);
            UpdateProfileButtons();

            int missing = _modManager == null ? 0 : importedProfile.ModList.Count(m => !_modManager.Mods.Any(x => string.Equals(x.FolderName, m.FolderName, StringComparison.OrdinalIgnoreCase)));
            if (missing > 0) await PopupManager.ShowAsync(this, "MISSING MODS", $"{missing} mod from this profile is not installed.", "OK", null, null, SystemSounds.Exclamation);
            if (missing == 0 && importedProfile.ModList.Count > 0) await PopupManager.ShowAsync(this, "IMPORT COMPLETE", "The profile has been imported successfully!", "OK", null, null, SystemSounds.Asterisk);
        }


        private async void betaUpdatesCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if (_loadingSettings || _settings == null) return;

            UpdateChannel newChannel = BetaReleaseCheckbox.Checked ? UpdateChannel.Beta : UpdateChannel.Stable;

            if (_settings.UpdateChannel == newChannel) return;

            _settings.UpdateChannel = newChannel;

            // Reset update preferences when switching channels.
            _settings.LastUpdateCheck = string.Empty;
            _settings.Reminder = false;
            _settings.SkippedUpdateVersion = string.Empty;

            AppConfig.Save(_settings);

            // Immediately check for updates on the selected channel.
            BetaReleaseCheckbox.Enabled = false;

            try { await _updateManager.CheckForUpdateAsync(true); }
            finally { BetaReleaseCheckbox.Enabled = true; }
        }



        private async void streakReminderCheckbox_CheckedChanged(object sender, EventArgs e)
        {
            if (_loadingSettings || _settings == null) return;

            bool enabled = streakReminderCheckbox.Checked;
            bool previousValue = _settings.StreakReminder;

            streakReminderCheckbox.Enabled = false;

            try
            {
                (bool ok, string error) = await Task.Run(() =>
                {
                    bool result = ReminderScheduler.Apply(enabled, out string err);
                    return (result, err);
                });

                if (!ok)
                {
                    _loadingSettings = true;
                    streakReminderCheckbox.Checked = previousValue;
                    _loadingSettings = false;

                    await PopupManager.ShowAsync(this, "ERROR", $"Failed to update streak reminder: {error}", "OK", null, null, SystemSounds.Hand);
                    return;
                }

                _settings.StreakReminder = enabled;
                AppConfig.Save(_settings);
            }
            catch (Exception ex)
            {
                _loadingSettings = true;
                streakReminderCheckbox.Checked = previousValue;
                _loadingSettings = false;

                await PopupManager.ShowAsync(this, "ERROR", $"Failed to update streak reminder: {ex.Message}", "OK", null, null, SystemSounds.Hand);
            }
            finally
            {
                streakReminderCheckbox.Enabled = true;
            }
        }


        public void ShowMainWindow()
        {
            WindowActivationManager.TryBringToForeground(this);
            notifyIcon1.Visible = false;
        }

        public async void LaunchFromReminder()
        {
            ShowMainWindow();
            if (_currentGameStatus != GameStatus.Stopped) return;
            await LaunchGameAsync(false, true);
        }
        private void ShowApp(object sender, EventArgs e)
        {
            if (e is MouseEventArgs mouseEvent && mouseEvent.Button != MouseButtons.Left) return;
            ShowMainWindow();
        }
        private void Close_Click(object sender, EventArgs e)
        {
            exit = true;
            Application.Exit();
        }
        bool exit;

        private void MinimizeToTray()
        {
            this.Hide();
            notifyIcon1.Visible = true;
            notifyIcon1.ShowBalloonTip(1000, "Isaac Launcher", "The launcher is still running in the background.", ToolTipIcon.Info);
        }
        private async void OpenModManagerButton_Click(object sender, EventArgs e)
        {
            EnsureModManager();
            if (_modManager == null)
            {
                await PopupManager.ShowAsync(this, "MOD MANAGER ERROR", "Mod Manager could not be initialized. Please check your game path.", "OK", null, null, SystemSounds.Hand);
                return;
            }
            if (_modManagerForm == null || _modManagerForm.IsDisposed)
            {
                _modManagerForm = new ModmanagerForm(_modManager);
                _modManagerForm.Show();
            }
            else WindowActivationManager.TryBringToForeground(_modManagerForm);
        }

        private void IsaacLauncher_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (trayBox.Checked && !exit)
            {
                e.Cancel = true;
                MinimizeToTray();
            }
            else
            {
                SaveSettings();
                _dailyRunTimer.Stop();
            }
        }

        private async void IsaacLauncher_Shown(object sender, EventArgs e)
        {
            if (!startTray.Checked) ShowMainWindow();
            await _updateManager.CheckForUpdateAsync(true);

            if (startTray.Checked) MinimizeToTray();

            else ShowMainWindow();
            if (instantLaunch.Checked) await LaunchGameAsync(true);
        }

        private void IsaacLauncher_Load(object sender, EventArgs e)
        {
            ProfileSelection.Items.Clear();
            var loadedProfiles = ProfileConfig.Load();
            foreach (var item in loadedProfiles)
            {
                string error = null;
                _profileManager.AddProfile(item, out error);
                if (!string.IsNullOrEmpty(error)) MessageBox.Show($"Error adding profile: {error}", "Profile Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            ProfileSelection.Items.Insert(0, "No profile selected");
            ProfileSelection.Items.AddRange(_profileManager.Profiles.Select(p => p.Name).ToArray());
            ProfileSelection.Items.Insert(ProfileSelection.Items.Count, "Create a new profile...");
            ProfileSelection.SelectedIndex = 0;


            string version = Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion;
            label7.Text = "Made by Haltiru - v" + version;
            var _ = ghostModeTooltip.Handle;
            var __ = gamePathToolTip.Handle;
            InitializeToolTips();
            SetPlayButtonState(PlayButtonState.Play);
            SetGameStatus(GameStatus.Stopped);
            SetActiveButton(launcherButton);
            _loadingSettings = true;
            try { LoadSettings(); }
            finally { _loadingSettings = false; }
            if (ProfileSelection.SelectedIndex > 0 && ProfileSelection.SelectedIndex < ProfileSelection.Items.Count - 1)
            {
                _activeProfile = _profileManager.GetProfile(ProfileSelection.SelectedItem.ToString());
                ApplyProfile(_activeProfile);
            }
            UpdateProfileButtons();
            _updateManager = new UpdateManager(_settings, this);
            UpdateUI();
        }
    }
}