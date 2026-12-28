// ModmanagerForm.cs

using System.Runtime.InteropServices;

namespace IsaacLauncherGUI
{
    public partial class ModmanagerForm : Form
    {
        private string _gamePath;
        private string _modsFolderPath;
        private ModItem _selectedMod;
        private IReadOnlyList<ModItem> _CachedMods;
        private bool _isSelecting = false;
        private MemoryStream _gifStream;
        private readonly BBCodeRenderer _bbCodeRenderer = new BBCodeRenderer();
        private ModManager _modManager;

        public ModmanagerForm(ModManager modManager)
        {
            InitializeComponent();
#if DEBUG
            btnConflictDebug.Visible = true;
#endif


            _modManager = modManager;
            _gamePath = _modManager.GamePath;
            _modsFolderPath = _modManager.ModsPath;

            _modManager.ThumbnailDownloaded += OnThumbnailDownloaded;
            this.Icon = Properties.Resources.IsaacLauncher_Icon;

            UIHelper.ApplyHoverEffects(this);
            FontManager.ApplyFont(this);

        }
        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);

            if (OperatingSystem.IsWindowsVersionAtLeast(10, 0, 22000))
            {
                int captionColor = ColorTranslator.ToWin32(Color.FromArgb(95, 58, 48));
                int textColor = ColorTranslator.ToWin32(Color.White);
                int borderColor = ColorTranslator.ToWin32(Color.FromArgb(60, 60, 70));

                _ = DwmSetWindowAttribute(Handle, 35, ref captionColor, sizeof(int));
                _ = DwmSetWindowAttribute(Handle, 36, ref textColor, sizeof(int));
                _ = DwmSetWindowAttribute(Handle, 34, ref borderColor, sizeof(int));
            }
            else if (OperatingSystem.IsWindowsVersionAtLeast(10, 0, 17763)) // Windows 10
            {
                object value = Registry.GetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize","AppsUseLightTheme",1);

                int useDark = (value is int i && i == 0) ? 1 : 0;
                int attr = OperatingSystem.IsWindowsVersionAtLeast(10, 0, 18985) ? 20 : 19;
                _ = DwmSetWindowAttribute(Handle, attr, ref useDark, sizeof(int));
            }
        }

        private void OnThumbnailDownloaded(object sender, ModManager.ThumbnailDownloadedEventArgs e)
        {
            Debug.WriteLine($"Downloaded: {e.WorkshopId} - {e.ImagePath}");
            if (IsDisposed || Disposing || !IsHandleCreated) return;
            BeginInvoke(new Action(() =>
            {
                if (IsDisposed || _CachedMods == null) return;
                var mod = _CachedMods.FirstOrDefault(m => m.WorkShopId == e.WorkshopId);
                if (mod != null)
                {
                    mod.ImagePath = e.ImagePath;
                    if (_selectedMod == mod) UpdateModImage();
                }
            }));
        }

        public void RefreshLists()
        {
            int enabledTop = enabledModsListBox.TopIndex;
            int disabledTop = disabledModsListBox.TopIndex;

            enabledModsListBox.BeginUpdate();
            disabledModsListBox.BeginUpdate();


            try
            {
                enabledModsListBox.Items.Clear();
                disabledModsListBox.Items.Clear();
                string searchText = searchbBox.Text;

                var filteredMods = _CachedMods.Where(m => string.IsNullOrEmpty(searchText) || m.DisplayName.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 || m.Description.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0).ToArray();

                enabledModsListBox.Items.AddRange(filteredMods.Where(m => m.IsEnabled).ToArray());
                disabledModsListBox.Items.AddRange(filteredMods.Where(m => !m.IsEnabled).ToArray());

                if (enabledModsListBox.Items.Count > 0) enabledModsListBox.TopIndex = Math.Min(enabledTop, enabledModsListBox.Items.Count - 1);
                if (disabledModsListBox.Items.Count > 0) disabledModsListBox.TopIndex = Math.Min(disabledTop, disabledModsListBox.Items.Count - 1);

                UpdateModCounters();
            }
            finally
            {
                enabledModsListBox.EndUpdate();
                disabledModsListBox.EndUpdate();
            }

        }

        public void UpdateModCounters()
        {
            enabledMods.Text = $"Enabled Mods ({enabledModsListBox.Items.Count})";
            disabledMods.Text = $"Disabled Mods ({disabledModsListBox.Items.Count})";
            totalMods.Text = $"Total Mods {_CachedMods.Count}";
        }

        private void Close_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ModManagerShown(object sender, EventArgs e)
        {
            _CachedMods = _modManager.Mods;
            RefreshLists();
            var firstMod = _CachedMods.FirstOrDefault(m => m.IsEnabled);

            if (firstMod != null) enabledModsListBox.SelectedItem = firstMod;
        }

        private async void selectedMod(object sender, EventArgs e)
        {

            if (_isSelecting) return;
            _isSelecting = true;

            try
            {
                var selectedMod = ((ListBox)sender).SelectedItem as ModItem;
                if (selectedMod == _selectedMod) return;
                _selectedMod = selectedMod;
                switch (_selectedMod?.IsEnabled)
                {
                    case true:
                        enabledModsListBox.SelectedItem = _selectedMod;
                        disabledModsListBox.SelectedItem = null;
                        break;
                    case false:
                        disabledModsListBox.SelectedItem = _selectedMod;
                        enabledModsListBox.SelectedItem = null;
                        break;
                    default:
                        enabledModsListBox.SelectedItem = null;
                        disabledModsListBox.SelectedItem = null;
                        break;
                }
                if (_selectedMod != null)
                {
                    modName.Text = _selectedMod.DisplayName;
                    _bbCodeRenderer.Render(modDescription, _selectedMod.Description);
                    UpdateModImage();

                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());

                await PopupManager.ShowAsync(
                    this,
                    "Error",
                    $"An error occurred:\n{ex}",
                    "OK",
                    null,
                    null,
                    SystemSounds.Hand
                );
            }
            finally
            {
                _isSelecting = false;
            }
        }

        private void UpdateModImage()
        {
            if (_selectedMod == null) return;

            var oldImage = modImage.Image;
            modImage.Image = new Bitmap(Properties.Resources.placeholder_200x200);
            oldImage?.Dispose();

            _gifStream?.Dispose();
            _gifStream = null;

            if (string.IsNullOrEmpty(_selectedMod.ImagePath) || !File.Exists(_selectedMod.ImagePath)) return;

            try
            {
                string extension = Path.GetExtension(_selectedMod.ImagePath);
                Image newImage;

                if (extension.Equals(".gif", StringComparison.OrdinalIgnoreCase))
                {
                    _gifStream = new MemoryStream(File.ReadAllBytes(_selectedMod.ImagePath));
                    newImage = Image.FromStream(_gifStream);
                }
                else using (var tempBmp = new Bitmap(_selectedMod.ImagePath)) newImage = new Bitmap(tempBmp);
                oldImage = modImage.Image;
                modImage.Image = newImage;
                oldImage?.Dispose();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error loading image: {_selectedMod.ImagePath} - {ex}");

                _gifStream?.Dispose();
                _gifStream = null;
            }
        }
        private async void ChangeState(object sender, EventArgs e)
        {
            var mod = ((ListBox)sender).SelectedItem as ModItem;
            _selectedMod = mod;
            if (mod != null)
            {
                _modManager.ToggleModState(mod, out string message);
                if (message != null) await PopupManager.ShowAsync(this, "MOD MANAGER ERROR", message, "OK", null, null, SystemSounds.Hand);
                RefreshLists();
            }
        }

        private void WorkshopButton_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(_selectedMod.WorkShopLink))
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = _selectedMod.WorkShopLink,
                    UseShellExecute = true
                });
            }
        }

        private async void disableAll_Click(object sender, EventArgs e)
        {
            string searchText = searchbBox.Text;
            ModItem[] search = _CachedMods.Where(m => m.IsEnabled && (m.DisplayName.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 || m.Description.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0)).ToArray();
            string firstError = null;
            foreach (var mod in search)
            {
                if (!mod.IsEnabled) continue;
                {
                    _modManager.ToggleModState(mod, out string message);
                    firstError ??= message; 
                }
            }
            RefreshLists(); 
            if (firstError != null) await PopupManager.ShowAsync(this, "MOD MANAGER ERROR", firstError, "OK", null, null, SystemSounds.Hand);
        }

        private async void enableAll_Click(object sender, EventArgs e)
        {
            string searchText = searchbBox.Text;
            ModItem[] search = _CachedMods.Where(m => !m.IsEnabled && (m.DisplayName.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 || m.Description.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0)).ToArray();
            string firstError = null;
            foreach (var mod in search)
            {
                if (mod.IsEnabled)  continue;
                _modManager.ToggleModState(mod, out string message);
                firstError ??= message;
            }
            RefreshLists();
            if (firstError != null) await PopupManager.ShowAsync(this, "MOD MANAGER ERROR", firstError, "OK", null, null, SystemSounds.Hand);
        }

        private void SearchChanged(object sender, EventArgs e)
        {
            RefreshLists();
        }

        private void ModManagerClosing(object sender, FormClosingEventArgs e)
        {
            _modManager.ThumbnailDownloaded -= OnThumbnailDownloaded;
            modImage.Image?.Dispose();
            modImage.Image = null;
            _gifStream?.Dispose();
            _gifStream = null;
        }




#if DEBUG
        private async void btnConflictDebug_Click(object sender, EventArgs e)
        {
            string gamePath = @"M:\SteamLibrary\steamapps\common\The Binding of Isaac Rebirth";

            await ModConflictDebugger.RunAsync(
                this,
                Path.Combine(gamePath, "mods"),
                Path.Combine(gamePath, "isaac-ng.exe")
            );
        }
#endif


    }
}
