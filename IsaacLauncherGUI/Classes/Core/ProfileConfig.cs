namespace IsaacLauncherGUI
{
    public class ProfileConfig
    {
        public static string GetProfilePath()
        {
            string appDataPath = AppConfig.GetDataPath();
            string profilesDirectory = Path.Combine(appDataPath, "Profiles");
            Directory.CreateDirectory(profilesDirectory);
            return Path.Combine(profilesDirectory, "profiles.json");

        }

        public static bool Save(IEnumerable<Profile> profiles, out string error)
        {
            error = null;
            try
            {
                string profilePath = GetProfilePath();
                string tempPath = profilePath + ".tmp";
                var options = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(profiles, options);
                File.WriteAllText(tempPath, json);
                if (File.Exists(profilePath)) File.Replace(tempPath, profilePath, profilePath + ".bak");
                else File.Move(tempPath, profilePath);
                return true;
            }
            catch (Exception ex)
            {
                error = $"Failed to save profile: {ex.Message}";
                return false;
            }
        }

        public static List<Profile> Load()
        {
            string profilePath = GetProfilePath();
            if (!File.Exists(profilePath)) return new List<Profile>();
            try
            {
                string json = File.ReadAllText(profilePath);
                return JsonSerializer.Deserialize<List<Profile>>(json) ?? new List<Profile>();
            }
            catch (JsonException ex)
            {
                string backupPath = profilePath + ".corrupted-" + DateTime.Now.ToString("yyyyMMdd-HHmmssfff") + ".bak";

                File.Copy(profilePath, backupPath);

                MessageBox.Show(
                    $"The profiles configuration file is corrupted.\n\n" +
                    $"A backup was saved to:\n{backupPath}\n\n" +
                    $"No profiles will be loaded.\n\nError: {ex.Message}",
                    "Configuration Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return new List<Profile>();
            }
        }

        public static List<Profile> Clone()
        {
            var profiles = Load();
            return profiles.Select(p => new Profile
            {
                Name = p.Name,
                ModsEnabled = p.ModsEnabled,
                SmartStartEnabled = p.SmartStartEnabled,
                RepentogonEnabled = p.RepentogonEnabled,
                ModList = p.ModList.Select(m => new ModItem
                {
                    FolderName = m.FolderName,
                    IsEnabled = m.IsEnabled
                }).ToList()
            }).ToList();
        }
    }
}
