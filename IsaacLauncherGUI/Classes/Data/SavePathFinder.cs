using static IsaacLauncherGUI.Launcher;

namespace IsaacLauncherGUI
{
    public static class SavePathFinder
    {
        public static string GetSteamPath()
        {
            string steamPath = Registry.GetValue("HKEY_CURRENT_USER\\Software\\Valve\\Steam", "SteamPath", null) as string;
            if (string.IsNullOrEmpty(steamPath)) steamPath = Registry.GetValue("HKEY_LOCAL_MACHINE\\SOFTWARE\\WOW6432Node\\Valve\\Steam", "InstallPath", null) as string;
            if (!string.IsNullOrEmpty(steamPath) && Directory.Exists(steamPath)) return steamPath;
            return null;
        }

        public static int GetActiveUser()
        {

            object activeUserObj = Registry.GetValue(@"HKEY_CURRENT_USER\Software\Valve\Steam\ActiveProcess", "ActiveUser", 0);
            int activeUser = 0;

            if (activeUserObj != null) int.TryParse(activeUserObj.ToString(), out activeUser);
            if (activeUser != 0) return activeUser;
            return 0;
        }

        public static string GetSteamRemotePath()
        {
            string steamPath = GetSteamPath();
            if (string.IsNullOrEmpty(steamPath)) return null;
            string activeUser = Convert.ToString(GetActiveUser());
            if (activeUser == "0") return null;
            string remotePath = Path.Combine(steamPath, "userdata", activeUser, "250900", "remote");
            if (Directory.Exists(remotePath)) return remotePath;
            return null;
        }

        public static int ReadIniForSaveOption()
        {
            string user = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            string correctPath = Path.Combine(user, "My Games", "Binding of Isaac Repentance+", "options.ini");

            if (!File.Exists(correctPath)) return -1;
            string[] iniFile = File.ReadAllLines(correctPath);
            foreach (string option in iniFile)
            {
                if (option.Trim() == "SteamCloud=0") return 0;
                else if (option.Trim() == "SteamCloud=1") return 1;
            }

            return -1;
        }

        public static string GetSaveDirectory(LaunchMode launchmode, out bool cloudState)
        {
            string user = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            string correctPath = null;
            cloudState = false;

            if (launchmode == LaunchMode.Portable)
            {
                correctPath = Path.Combine(Application.StartupPath, "portable-saac", "portable_saves", "250900", "remote");
                cloudState = true;
                return correctPath;
            }


            int steamCloudOption = ReadIniForSaveOption();
            if (steamCloudOption == -1) return null;

            if (steamCloudOption == 0 && launchmode != LaunchMode.Portable) correctPath = Path.Combine(user, "My Games", "Binding of Isaac Repentance+");
            if (steamCloudOption == 1 && launchmode != LaunchMode.Portable)
            {
                correctPath = GetSteamRemotePath();
                cloudState = true;
            }

            if (correctPath != null && Directory.Exists(correctPath)) return correctPath;
            return null;
        }

        public static List<string> GetSaveList(LaunchMode launchmode)
        {
            List<string> list = new List<string>();

            string saveFilename = null;

            string path = GetSaveDirectory(launchmode, out bool cloudState);

            if (path == null || !Directory.Exists(path))
            {
                for (int i = 0; i < 3; i++) list.Add(null);
                return list;
            }
            if (!cloudState) saveFilename = "persistentgamedataX.dat";
            else if (cloudState) saveFilename = "rep+persistentgamedataX.dat";
            for (int i = 1; i < 4; i++)
            {
                string savePath = Path.Combine(path, saveFilename.Replace("X", i.ToString()));
                if (File.Exists(savePath)) list.Add(savePath);
                else list.Add(null);
            }
            return list;
        }
    }
}
