namespace IsaacLauncherGUI
{
    public class GamePathChecker
    {
        public static bool IsValidGamePath(string path)
        {
            if (string.IsNullOrEmpty(path)) return false;
            if (!Directory.Exists(path)) return false;
            string exePath = Path.Combine(path, "isaac-ng.exe");
            return File.Exists(exePath);
        }
         
        private static string UnescapeVdfString(string line)
        {
            StringBuilder result = new StringBuilder();
            for (int i = 0; i < line.Length; i++)
            {
                if (line[i] == '\\' && i + 1 < line.Length && line[i + 1] == '\\')
                {
                    result.Append('\\');
                    i++;
                }
                else result.Append(line[i]);
            }
            return result.ToString();
        }

        private static string ExtractVdfString(string content, int startIndex)
        {
            if (startIndex == -1) return string.Empty;
            for (int i = startIndex; i < content.Length; i++)
            {
                if (content[i] == '"') 
                {
                    int start = i+1;
                    int endIndex = content.IndexOf('"', start);
                    if (endIndex != -1) return content.Substring(start, endIndex - start);
                }
            }
            return string.Empty;
        }
        private static string GetLibraryfoldersVDFPath()
        {
            string steamPath = Registry.GetValue("HKEY_CURRENT_USER\\Software\\Valve\\Steam","SteamPath",null) as string;
            if (string.IsNullOrEmpty(steamPath))steamPath = Registry.GetValue("HKEY_LOCAL_MACHINE\\SOFTWARE\\WOW6432Node\\Valve\\Steam","InstallPath",null) as string;
            if (!string.IsNullOrEmpty(steamPath) && Directory.Exists(steamPath)) return Path.Combine(steamPath, "config", "libraryfolders.vdf");
            return null;
        }

        private static List<string> GetSteamLibraryFolders()
        {
            List<string> libraryFolders = new List<string>();
            string vdfPath = GetLibraryfoldersVDFPath();
            if (string.IsNullOrEmpty(vdfPath) || !File.Exists(vdfPath)) return libraryFolders;
            string vdfContent = File.ReadAllText(vdfPath);
            int path = vdfContent.IndexOf("\"path\"");
            while (path != -1)
            {
                string libraryPath = ExtractVdfString(vdfContent, path + 6);
                libraryPath = UnescapeVdfString(libraryPath);
                if (!string.IsNullOrEmpty(libraryPath) && Directory.Exists(libraryPath)) libraryFolders.Add(libraryPath);
                path = vdfContent.IndexOf("\"path\"", path + 6);
            }

            return libraryFolders;
        }

        public static string GetGamePathFromSteam()
        {
            List<string> libraryFolders = GetSteamLibraryFolders();
            foreach (string library in libraryFolders)
            {
                string gamePath = Path.Combine(library, "steamapps", "common", "The Binding of Isaac Rebirth");
                if (IsValidGamePath(gamePath)) return gamePath;
            }
            return null;
        }
    }
}
