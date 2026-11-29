namespace IsaacLauncherGUI
{
    public partial class IsaacLauncher
    {
        private AppSettings _settings;
        private void SaveSettings()
        {
            _settings.Mods = mods.Checked;
            _settings.SmartStart = smart.Checked;
            _settings.GamePath = pathText.Text;
            _settings.Custom = custom.Checked;
            _settings.Borderless = borderless.Checked;
            _settings.InstantLaunch = instantLaunch.Checked;
            _settings.Portable = portable.Checked;
            _settings.OnTray = trayBox.Checked;
            _settings.StartOnTray = startTray.Checked;
            _settings.GhostMode = ghost.Checked;
            _settings.RepentogonChecked = repentogonCheckbox.Checked;
            _settings.RepentogonPath = repentogonPathText.Text;
            _settings.AutoBackupBeforePlay = backupBeforePlayCheckbox.Checked;
            WindowPositionManager.SaveWindowPosition(this, _settings);

            AppConfig.Save(_settings);
        }
        private void LoadSettings()
        {
            _settings = AppConfig.Load();

            mods.Checked = _settings.Mods;
            smart.Checked = _settings.SmartStart;
            pathText.Text = GamePathChecker.IsValidGamePath(_settings.GamePath) ? _settings.GamePath : GamePathChecker.GetGamePathFromSteam() ?? "";
            custom.Checked = _settings.Custom;
            borderless.Checked = _settings.Borderless;
            instantLaunch.Checked = _settings.InstantLaunch;
            portable.Checked = _settings.Portable;
            trayBox.Checked = _settings.OnTray;
            startTray.Checked = _settings.StartOnTray;
            ghost.Checked = _settings.GhostMode;
            repentogonCheckbox.Checked = _settings.RepentogonChecked;
            repentogonPathText.Text = _settings.RepentogonPath;
            backupBeforePlayCheckbox.Checked = _settings.AutoBackupBeforePlay;
            sessionTime.Text = PlaytimeTracker.FormatSessionTime(TimeSpan.FromSeconds(_settings.LastSessionSeconds));
            totalTime.Text = PlaytimeTracker.FormatTotalPlaytime(_settings.LauncherPlaytimeSeconds);
            BetaReleaseCheckbox.Checked = _settings.UpdateChannel == UpdateChannel.Beta;
            WindowPositionManager.LoadWindowPosition(this, _settings);
        }

    }
}
