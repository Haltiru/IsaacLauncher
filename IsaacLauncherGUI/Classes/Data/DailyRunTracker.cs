using static IsaacLauncherGUI.Launcher;

namespace IsaacLauncherGUI
{
    public static class DailyRunTracker
    {
        public static Dictionary<string,int> GetSaveSnapshot(LaunchMode launchmode)
        {
            Dictionary<string, int> snapshot = new Dictionary<string, int>();
            List<string> saves = new List<string>(SavePathFinder.GetSaveList(launchmode));
            int index = 1;
            int? dailyRunCount = null;
            foreach (var save in saves)
            {


                if (save == null) snapshot.Add(Convert.ToString(index), -1);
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
                if ((before.ContainsKey(save.Key) && (before[save.Key] < save.Value)) && (before[save.Key] > -1 && save.Value > -1)) changedSaves.Add(save.Value);
                else changedSaves.Add(-1);
            }
            return changedSaves;
        }
    }
}
