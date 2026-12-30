using System.Runtime.InteropServices;

namespace IsaacLauncherGUI
{
    public partial class StreakReminder : Form
    {
        public int Streak { get { return streak; } }
        private readonly int streak;
        private readonly AppSettings settings;

        public StreakReminder(int streak, AppSettings settings)
        {
            InitializeComponent();
            FontManager.ApplyFont(this);
            UIHelper.ApplyHoverEffects(this);
            this.Icon = Properties.Resources.IsaacLauncher_Icon;
            SystemSounds.Asterisk.Play();

            this.streak = streak;
            this.settings = settings;
            StreakLabel.Text = $"{streak} DAY STREAK";
        }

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

        private async void RemindLaunch_Click(object sender, EventArgs e)
        {
            RemindLaunch.Enabled = false;
            CloseReminder.Enabled = false;

            if (await SingleInstanceManager.RequestLaunchFromReminderAsync())
            {
                Close();
                return;
            }

            bool portable = settings.Portable;
            Launcher.LaunchMode mode =portable ? Launcher.LaunchMode.Portable :settings.Custom ? Launcher.LaunchMode.Custom :Launcher.LaunchMode.Steam;

            var launcher = new Launcher(mode,settings.Mods,settings.GamePath,settings.RepentogonChecked,settings.RepentogonPath,settings.SmartStart);

            string error = null;
            Process isaac = null;
            Dictionary<string, int> before = new Dictionary<string, int>();
            try
            {

                if (launcher.CurrentMode == Launcher.LaunchMode.Steam) 
                {
                    error = await launcher.EnsureSteamRunning();
                    if (error != null) throw new InvalidOperationException(error);
                }
                before = DailyRunTracker.GetSaveSnapshot(launcher.CurrentMode);

                if (settings.AutoBackupBeforePlay) await Task.Run(() => new SaveManager(portable).Save(true));

                error = await Task.Run(() => launcher.InitializeAndLaunch(settings.Borderless, settings.Mods, settings.RepentogonChecked, settings));

                if (error == null)
                {
                    GameStartupResult result = await GameStartupMonitor.WaitForGameStartupAsync(launcher.IsRepentogonEnabled);
                    isaac = result.Process;
                    if (isaac != null && settings.Borderless)
                    {
                        bool applied = GameWindowManager.ApplyBorderlessFullscreen(isaac);
                        if (!applied) Debug.WriteLine("Failed to apply borderless fullscreen.");
                    }

                    if (isaac == null) error = result.ErrorMessage;
                }

            }
            catch (Exception ex)
            {
                error = ex.Message;
            }

            if (error != null)
            {
                MessageBox.Show(error, "LAUNCH ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                RemindLaunch.Enabled = true;
                CloseReminder.Enabled = true;
                return;
            }

            Hide();
            bool exited = false;

            try
            {
                exited = await GameProcessMonitor.WaitForExitAsync(isaac);

                List<int> dailyRunChange = new List<int>();
                if (exited)dailyRunChange = DailyRunTracker.CompareSnapshots(before, launcher.CurrentMode);
                await DailyRunTracker.UpdateDailyRunStreak(dailyRunChange, settings, this);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Reminder monitoring error: {ex}");
            }
            finally
            {
                try
                {
                    GameCleanupManager.TryCleanup(exited, settings.GhostMode, portable, launcher);
                }
                finally
                {
                    Close();
                }
            }
        }

        private void CloseReminder_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}