namespace IsaacLauncherGUI
{
    public static class DailyRunTracker
    {
        public static Dictionary<string,int> GetSaveSnapshot()
        {
            Dictionary<string, int> snapshot = new Dictionary<string, int>();
            List<string> saves = new List<string>(SavePathFinder.GetSaveList());
            foreach (var save in saves)
            {
                int? dailyRunCount = SaveFileReader.GetDailyRunCount(save);
                if (dailyRunCount != null) snapshot.Add(save, dailyRunCount.Value);
            }

            return snapshot;
        }

        public static List<int> CompareSnapshots(Dictionary<string, int> before)
        {
            Dictionary<string, int> after = GetSaveSnapshot();
            List<int> changedSaves = new List<int>();

            foreach (var save in after)
            {
                if (before.ContainsKey(save.Key) && (before[save.Key] < save.Value)) changedSaves.Add(Convert.ToInt32(save.Key));
                else changedSaves.Add(-1);
            }
            return changedSaves;
        }
    }
}
