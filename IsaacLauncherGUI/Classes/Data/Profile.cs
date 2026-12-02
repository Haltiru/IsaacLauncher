namespace IsaacLauncherGUI
{
    public class Profile
    {
        public string Format { get; set; } = "isaaclauncher-profile";
        public int Version { get; set; } = 1;
        public string Name { get; set; }
        public bool ModsEnabled { get; set; }
        public bool SmartStartEnabled { get; set; }
        public bool RepentogonEnabled { get; set; }
        public List<ModItem> ModList { get; set; }

        public Profile(string name, bool modsEnabled, bool smartStartEnabled, bool repentogonEnabled, IEnumerable<ModItem> modList)
        {
            Name = name;
            ModsEnabled = modsEnabled;
            SmartStartEnabled = smartStartEnabled;
            RepentogonEnabled = repentogonEnabled;
            ModList = modList.Select(mod => new ModItem
            {
                FolderName = mod.FolderName,
                DisplayName = mod.DisplayName,
                Description = mod.Description,
                ImagePath = mod.ImagePath,
                WorkShopId = mod.WorkShopId,
                WorkShopLink = mod.WorkShopLink,
                IsEnabled = mod.IsEnabled
            }).ToList(); ;
        }

        public Profile() {ModList = new List<ModItem>(); }
    }
}