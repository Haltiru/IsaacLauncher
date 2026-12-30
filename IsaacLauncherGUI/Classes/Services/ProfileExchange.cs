namespace IsaacLauncherGUI
{
    public static class ProfileExchange
    {
        public static bool Export(Profile profile, string filePath, out string error)
        {
            if (profile == null)
            {
                error = "Profile cannot be null.";
                return false;
            }
            error = null;
            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                File.WriteAllText(filePath, JsonSerializer.Serialize(profile, options));
                return true;
            }
            catch (Exception ex)
            {
                error = $"Failed to export profile: {ex.Message}";
                return false;
            }
        }

        public static bool Import(string filePath, out Profile profile, out string error)
        {
            profile = null;
            error = null;

            if (!File.Exists(filePath))
            {
                error = "File does not exist.";
                return false;
            }
            if (!string.Equals(Path.GetExtension(filePath), ".json", StringComparison.OrdinalIgnoreCase))
            {
                error = "Invalid file format. Only .json files are supported.";
                return false;
            }

            try
            {
                string json = File.ReadAllText(filePath);
                if (string.IsNullOrWhiteSpace(json))
                {
                    error = "File is empty.";
                    return false;
                }

                profile = JsonSerializer.Deserialize<Profile>(json);
                if (profile == null)
                {
                    error = "Failed to read profile data.";
                    return false;
                }

                if (profile.Format != "isaaclauncher-profile" || profile.Version != 1)
                {
                    profile = null;
                    error = "Invalid profile format or version.";
                    return false;
                }

                if (string.IsNullOrWhiteSpace(profile.Name))
                {
                    profile = null;
                    error = "Profile name cannot be null or empty.";
                    return false;
                }

                profile.Name = profile.Name.Trim();
                profile.ModList ??= new List<ModItem>();
                if (profile.ModList.Any(mod => mod == null))
                {
                    profile = null;
                    error = "The imported profile contains an invalid mod entry.";
                    return false;
                }

                return true;
            }
            catch (JsonException ex)
            {
                profile = null;
                error = $"The file is not a valid profile: {ex.Message}";
                return false;
            }
            catch (Exception ex)
            {
                profile = null;
                error = $"Failed to import profile: {ex.Message}";
                return false;
            }
        }
    }
}
