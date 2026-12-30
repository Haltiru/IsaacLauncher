namespace IsaacLauncherGUI
{
    public static class PlaytimeTracker
    {

        public static void UpdateSessionTime(Stopwatch stopwatch, Label label)
        {
            TimeSpan elapsed = stopwatch.Elapsed;
            label.Text = FormatTime(elapsed);
        }
        public static string FormatTime(TimeSpan elapsed, bool alwaysShowHours = false)
        {
            if (!alwaysShowHours) elapsed = TimeSpan.FromSeconds(Math.Ceiling(elapsed.TotalSeconds));
            int hours = (int)elapsed.TotalHours;
            int minutes = elapsed.Minutes;
            int seconds = elapsed.Seconds;
            //int milliseconds = elapsed.Milliseconds;

            if (!alwaysShowHours && hours == 0) return $"{minutes:00}:{seconds:00}";
            return $"{hours:00}:{minutes:00}:{seconds:00}";
        }

        public static string FormatTotalPlaytime(long totalSeconds)
        {
            return $"{(totalSeconds / 3600.0):F1} hours";
        }

        public static void UpdateTotalPlaytime(Stopwatch stopwatch, Label label, AppSettings settings)
        {
            long sessionTotalSeconds = (long)stopwatch.Elapsed.TotalSeconds;
            long savedTotalSeconds = settings.LauncherPlaytimeSeconds;
            if (stopwatch.IsRunning) savedTotalSeconds += sessionTotalSeconds;
            label.Text = FormatTotalPlaytime(savedTotalSeconds);
        }
    }
}
