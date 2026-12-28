namespace IsaacLauncherGUI
{
    public static class DailyRunHelper
    {
        public static bool IsDailyRunAvailable(AppSettings settings)
        {
            DateTime utcNow = DateTime.UtcNow;
            DateTime lastReset = utcNow.Hour >= 10 ? new DateTime(utcNow.Year, utcNow.Month, utcNow.Day, 10, 0, 0, DateTimeKind.Utc) : new DateTime(utcNow.Year, utcNow.Month, utcNow.Day, 10, 0, 0, DateTimeKind.Utc).AddDays(-1);
            if (!string.IsNullOrWhiteSpace(settings.LastDailyRun) && DateTime.TryParse(settings.LastDailyRun, null, DateTimeStyles.RoundtripKind, out DateTime content))
            {
                if (content.ToUniversalTime() < lastReset) return true;
                return false;
            }
            else return true;
        }
    }
}
