namespace IsaacLauncherGUI;
public class ProfileManager
{
    private readonly List<Profile> profiles = new List<Profile>();
    public IReadOnlyList<Profile> Profiles => profiles;

    public bool AddProfile(Profile profile, out string error)
    {
        error = null;
        if (profile == null) 
        {
            error = $"Parameter {nameof(profile)} cannot be null.";
            return false;
        }
        if (string.IsNullOrWhiteSpace(profile.Name))
        {
            error = "Profile name cannot be null or empty.";
            return false;
        }
        if (profiles.Any(p => string.Equals(p.Name, profile.Name, StringComparison.OrdinalIgnoreCase)))
        {
            error = $"A profile with the name '{profile.Name}' already exists.";
            return false;
        }
        profiles.Add(profile);
        return true;
    }

    public bool RemoveProfile(string name, out string error)
    {
        error = null;
        if (string.IsNullOrWhiteSpace(name))
        {
            error = $"Parameter {nameof(name)} cannot be null or empty.";
            return false;
        }
        var profileToRemove = profiles.FirstOrDefault(p => string.Equals(p.Name, name, StringComparison.OrdinalIgnoreCase));
        if (profileToRemove == null)
        {
            error = $"No profile found with the name '{name}'.";
            return false;
        }
        profiles.Remove(profileToRemove);
        return true;
    }

    public List<string> GetProfileNames()
    {
        return profiles.Select(p => p.Name).ToList();
    }

    public Profile GetProfile(string name)
    {
        if (string.IsNullOrWhiteSpace(name))return null;
        return profiles.FirstOrDefault(p => string.Equals(p.Name, name, StringComparison.OrdinalIgnoreCase));
    }

    public bool TryCreate(string name, bool modsEnabled, bool smartStartEnabled, bool repentogonEnabled, IEnumerable<ModItem> modList, out Profile profile, out string error)
    {
        profile = null;
        error = null;

        if (string.IsNullOrWhiteSpace(name))
        {
            error = "Profile name cannot be null or empty.";
            return false;
        }



        if (modList == null)
        {
            error = "Mod list cannot be null.";
            return false;
        }

        profile = new Profile(name, modsEnabled, smartStartEnabled, repentogonEnabled, modList);
        return true;
    }
}