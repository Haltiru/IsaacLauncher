using static IsaacLauncherGUI.Launcher;

namespace IsaacLauncherGUI
{
    public static class DailyRunTracker
    {

        private static async Task<int?> SelectDailyRunSave(List<(int Slot, int Count)> saves, Form owner)
        {
            if (saves.Count == 0) return null;
            if (saves.Count == 1) return saves[0].Count;
            PopupUserControl.PopupChoice choice = await PopupManager.ShowAsync(
            owner,
            "MULTIPLE DAILY RUNS DETECTED",
            "Multiple save files have recorded a Daily Run. Which save file would you like to track for the Dedication achievement?",
            saves.Count > 0 ? $"SAVE {saves[0].Slot} {saves[0].Count}/31" : null,
            saves.Count > 1 ? $"SAVE {saves[1].Slot} {saves[1].Count}/31" : null,
            saves.Count > 2 ? $"SAVE {saves[2].Slot} {saves[2].Count}/31" : null,
            SystemSounds.Question
            );

            switch (choice)
            {
                case PopupUserControl.PopupChoice.Primary:
                    return saves[0].Count;

                case PopupUserControl.PopupChoice.Secondary:
                    return saves[1].Count;

                case PopupUserControl.PopupChoice.Tertiary:
                    return saves[2].Count;

                default: return null;
            }
        }

        public static async Task StartDailyRunProgressInitializing(AppSettings settings, LaunchMode launchMode, Form owner)
        {
            List<(int Slot, int Count)> validSaves = new List<(int, int)>();
            List<string> saves = SavePathFinder.GetSaveList(launchMode);

            for (int i = 0; i < saves.Count; i++)
            {
                int? dailyRunCount = SaveFileReader.GetDailyRunCount(saves[i]);

                if (dailyRunCount.HasValue) validSaves.Add((i + 1, dailyRunCount.Value));
            }
            
            int? selectedCount = await SelectDailyRunSave(validSaves, owner);
            if (!selectedCount.HasValue) return;

            settings.DailyStreak = selectedCount.Value;
            settings.DailyRunProgressInitialized = true;
            AppConfig.Save(settings);
            return;
        }

        public static async Task UpdateDailyRunStreak(List<int> changes, AppSettings settings, Form owner)
        {
            List<(int Slot, int Count)> changedSaves = new List<(int, int)>();
            for (int i = 0; i < changes.Count; i++) if (changes[i] > -1) changedSaves.Add((i + 1, changes[i]));

            if (changedSaves.Count == 0) return;

            bool wasHidden = !owner.Visible;

            if (changedSaves.Count > 1 && wasHidden)
            {
                owner.Show();
                owner.Activate();
            }

            int? selectedCount;

            try
            {
                selectedCount = await SelectDailyRunSave(changedSaves, owner);
            }
            finally
            {
                if (changedSaves.Count > 1 && wasHidden) owner.Hide();
            }

            if (!selectedCount.HasValue) return;

            settings.DailyStreak = selectedCount.Value;
            settings.LastDailyRun = DateTime.UtcNow.ToString("o");
            AppConfig.Save(settings);
        }

        public static Dictionary<string, int> GetSaveSnapshot(LaunchMode launchmode)
        {
            Dictionary<string, int> snapshot = new Dictionary<string, int>();
            List<string> saves = new List<string>(SavePathFinder.GetSaveList(launchmode));
            int index = 1;
            int? dailyRunCount = null;
            foreach (var save in saves)
            {
                if (save == null) snapshot.Add(Convert.ToString(index), -2);
                else
                {
                    dailyRunCount = SaveFileReader.GetDailyRunCount(save);
                    if (dailyRunCount == null) snapshot.Add(Convert.ToString(index), -1);
                    else snapshot.Add(Convert.ToString(index), dailyRunCount.Value);
                }
                index++;
                dailyRunCount = null;
            }

            return snapshot;
        }

        public static List<int> CompareSnapshots(Dictionary<string, int> before, LaunchMode launchmode)
        {
            Dictionary<string, int> after = GetSaveSnapshot(launchmode);
            List<int> changedSaves = new List<int>();

            foreach (var save in after)
            {
                int current = save.Value;
                int previous = -1;

                if (!before.ContainsKey(save.Key)) changedSaves.Add(previous);
                else
                {
                    previous = before[save.Key];
                    if (previous < current && previous > -1) changedSaves.Add(current);
                    else if (previous == -2 && current > 0) changedSaves.Add(current);
                    else changedSaves.Add(-1);
                }
            }
            return changedSaves;
        }
    }
}