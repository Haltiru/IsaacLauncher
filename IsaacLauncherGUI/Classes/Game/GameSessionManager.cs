namespace IsaacLauncherGUI
{
    public static class GameSessionManager
    {

        public static async Task<bool> FinalizeGameSessionAsync(Process process, Dictionary<string, int> before, Launcher launcher, AppSettings settings, Form owner, bool ghostMode, bool isPortable)
        {
            if (process == null) return false;
            bool hasExited = GameProcessMonitor.HasProcessExited(process);

            try
            {
                List<int> dailyRunChange = new List<int>();
                if (hasExited) dailyRunChange = DailyRunTracker.CompareSnapshots(before, launcher.CurrentMode);
                await DailyRunTracker.UpdateDailyRunStreak(dailyRunChange, settings, owner);
                
            }
            catch (Exception ex){Debug.WriteLine($"DailyRunTracker error during game session finalization: {ex}");}

            try
            {
                bool cleanupResult = GameCleanupManager.TryCleanup(hasExited, ghostMode, isPortable, launcher);
                if (!cleanupResult && ghostMode && isPortable && Process.GetProcessesByName("isaac-ng").Length == 0) Debug.WriteLine("Failed to cleanup after Isaac.");
            }
            catch (Exception ex) { Debug.WriteLine($"GameCleanupManager error during game session finalization: {ex}"); }
            return hasExited;
        }
    }
}
