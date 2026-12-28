using System.Windows.Media.Animation;

namespace IsaacLauncherGUI
{
    public static class SaveFileReader
    {
       

        public static int? GetDailyRunCount(string path)
        {
            byte[] saveFile = ReadSaveFile(path);
            int? dailyRunCount = ReadDailyRunCount(saveFile);

            return ReadDailyRunCount(saveFile);
        }

        public static byte[] ReadSaveFile(string path)
        {
            if (string.IsNullOrWhiteSpace(path)) return null;

            byte[] saveFile = null;

            try
            {
                saveFile = File.ReadAllBytes(path);
                if (saveFile.Length < 16) return null;
            }
            catch (IOException)
            {
                return null;
            }
            catch (UnauthorizedAccessException)
            {
                return null;
            }


            string saveFileString = Encoding.ASCII.GetString(saveFile, 0, 16);

            if (saveFileString.Equals("ISAACNGSAVE10R  ") || saveFileString.Equals("ISAACNGSAVE09R  ")) return saveFile;
            return null;
        }

        private static int? ReadDailyRunCount(byte[] saveFile) 
        {
            if (saveFile == null) return null;
            if (saveFile.Length < 1450) return null;

            int? dailyRuns = BitConverter.ToInt32(saveFile, 1446);
            return dailyRuns;
        }
    }
}
