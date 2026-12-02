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

        public static void Save(IEnumerable<Profile> profiles)
        {
            try
            {
                string profilePath = GetProfilePath();
                string tempPath = profilePath + ".tmp";
                var options = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(profiles, options);
                File.WriteAllText(tempPath, json);
                if (File.Exists(profilePath)) File.Replace(tempPath, profilePath, profilePath + ".bak");
                else File.Move(tempPath, profilePath);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to save profiles: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
    }
}
