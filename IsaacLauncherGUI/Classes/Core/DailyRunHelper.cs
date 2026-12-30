namespace IsaacLauncherGUI
{
    public static class DailyRunHelper
    {
        public static bool IsDailyRunAvailable(AppSettings settings)
        {
            DateTime utcNow = DateTime.UtcNow;
            DateTime lastReset = utcNow.Hour >= 10 ? new DateTime(utcNow.Year, utcNow.Month, utcNow.Day, 10, 0, 0, DateTimeKind.Utc) : new DateTime(utcNow.Year, utcNow.Month, utcNow.Day, 10, 0, 0, DateTimeKind.Utc).AddDays(-1);
            if (!string.IsNullOrWhiteSpace(settings.LastDailyRun) && DateTime.TryParse(settings.LastDailyRun, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out DateTime content))
            {
                if (content.ToUniversalTime() < lastReset) return true;
                return false;
            }
            else return true;
        }

        public static TimeSpan GetTimeUntilNextReset()
        {
            DateTime now = DateTime.UtcNow;
            DateTime nextReset = now.Date.AddHours(10);

            if (now >= nextReset) nextReset = nextReset.AddDays(1);

            return nextReset - now;
        }
    }
}
