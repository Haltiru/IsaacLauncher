using static IsaacLauncherGUI.Launcher;

namespace IsaacLauncherGUI
{
    public static class DailyRunTracker
    {
        public static async Task UpdateDailyRunStreak(List<int> changes, AppSettings settings, Form owner)
        {
            List<(int Slot, int Count)> changedSaves = new List<(int, int)>();
            for (int i = 0; i < changes.Count; i++) if (changes[i] > -1) changedSaves.Add((i + 1, changes[i]));

            if (changedSaves.Count == 0) return;
            if (changedSaves.Count == 1) settings.DailyStreak = changedSaves[0].Count;
            if (changedSaves.Count > 1)
            {
                bool wasHidden = !owner.Visible;

                if (wasHidden)
                {
                    owner.Show();
                    owner.Activate();
                }

                try
                {
                    PopupUserControl.PopupChoice choice = await PopupManager.ShowAsync(
                    owner,
                    "MULTIPLE DAILY RUNS DETECTED",
                    "Multiple save files have recorded a Daily Run. Which save file would you like to track for the Dedication achievement?",
                    changedSaves.Count > 0 ? $"SAVE {changedSaves[0].Slot} {changedSaves[0].Count}/31" : null,
                    changedSaves.Count > 1 ? $"SAVE {changedSaves[1].Slot} {changedSaves[1].Count}/31" : null,
                    changedSaves.Count > 2 ? $"SAVE {changedSaves[2].Slot} {changedSaves[2].Count}/31" : null,
                    SystemSounds.Question
                    );

                    switch (choice)
                    {
                        case PopupUserControl.PopupChoice.Primary:
                            settings.DailyStreak = changedSaves[0].Count;
                            break;

                        case PopupUserControl.PopupChoice.Secondary:
                            settings.DailyStreak = changedSaves[1].Count;
                            break;

                        case PopupUserControl.PopupChoice.Tertiary:
                            settings.DailyStreak = changedSaves[2].Count;
                            break;
                    }
                }
                finally
                {
                    if (wasHidden) owner.Hide();
                }
            }

            settings.LastDailyRun = DateTime.UtcNow.ToString("o");
            AppConfig.Save(settings);
            return;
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
                if (!before.ContainsKey(save.Key)) changedSaves.Add(-1);
                else if (before[save.Key] < save.Value && before[save.Key] > -1 && save.Value > -1) changedSaves.Add(save.Value);
                else if (before[save.Key] == -2 && save.Value > -1) changedSaves.Add(save.Value);
                else changedSaves.Add(-1);
            }
            return changedSaves;
        }
    }
}
