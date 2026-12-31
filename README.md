# IsaacLauncher

**A feature-rich Windows launcher for The Binding of Isaac: Repentance+.**

IsaacLauncher is an unofficial, fan-made Windows application that makes it easier to launch *The Binding of Isaac: Repentance+*, manage mods and profiles, back up saves, and customize how the game starts.

**Latest stable version: `v0.12.2` - Reminder & Daily Run Tracker**

[📥 Download Latest Stable Release](https://github.com/Haltiru/IsaacLauncher/releases/latest) · [🧪 All Releases (including Betas)](https://github.com/Haltiru/IsaacLauncher/releases) · [🐛 Report a Bug](https://github.com/Haltiru/IsaacLauncher/issues) · [💡 Suggest a Feature](https://github.com/Haltiru/IsaacLauncher/issues)

---

## What's New in v0.12.2

This release introduces Daily Run tracking and improves the Streak Reminder experience, alongside several bug fixes and reliability improvements.

- **Daily Run Tracker:** Track Daily Run participation toward the Dedication achievement.
- **Three Save Slots:** Detect Daily Run progress across all three save slots.
- **Daily Run Progress:** Display tracked Daily Run progress and the time until the next Daily Run becomes available.
- **Multiple Save Slot Handling:** When multiple save files record new Daily Run progress, choose which save slot should be tracked.
- **Existing Save Initialization:** Initialize Daily Run progress from existing save data when Smart Start is first enabled.
- **Streak Reminder:** Optionally schedule a daily reminder at 20:00.
- **Reminder Integration:** When the main launcher is already running, a game launch requested through the Streak Reminder is forwarded to the existing launcher instance.
- Various bug fixes and reliability improvements.

---

## Screenshots

### Launcher - Game Controls, Profiles & Live Status

![Launcher tab showing game options, profile selection and live game status](docs/screenshots/launcher-tab.png)

### Smart Start & Daily Run Progress

![Smart Start and Daily Run progress display showing the daily streak, remaining runs until the Dedication achievement, and next Daily Run countdown](docs/screenshots/smart-start.png)

### Reminder

![Streak Reminder displaying the current streak and the option to launch Isaac](docs/screenshots/reminder.png)

### Settings - Launch Preferences

![Settings tab with launch mode and system tray preferences](docs/screenshots/settings-tab.png)

### Tools - Save Backups

![Tools tab showing save backup controls](docs/screenshots/tools-tab.png)

### About - Updates & Links

![About tab showing update options and project links](docs/screenshots/about-tab.png)

### Mod Manager

![Mod Manager showing a mod thumbnail, formatted description, enabled and disabled mod lists](docs/screenshots/mod-manager.png)

---

## Features

### Game Launcher & Monitoring

- **Multiple Launch Modes** - Launch through Steam, use a custom game installation folder, or start an existing compatible portable installation.
- **REPENTOGON Support** - Launch with a configured REPENTOGON executable in supported Steam launch mode.
- **Mod Toggle** - Enable or disable mods before launching.
- **Borderless Fullscreen** - Play in a borderless window.
- **Instant Launch** - Start the game automatically when opening the launcher.
-- **Smart Start** - Automatically adjusts launch settings while a Daily Run is available. IsaacLauncher starts the game without mods and REPENTOGON until it detects a completed Daily Run in a monitored session. Once the completion is recorded, your normal launch settings are restored until the next Daily Run cycle.
- **Steam Readiness** - Help ensure Steam is available before Steam-mode launches.
- **Live Game Status** - See whether the game is stopped, starting, running, or stopping.
- **Session Timer & Total Playtime** - Track the current session and accumulated launcher-tracked playtime.
- **Play/Stop Controls** - Launch, monitor, and stop the running game from the launcher.

### Profile Manager

- Create profiles that save your current mod configuration and launch options.
- Switch between profiles from the launcher's dropdown.
- Delete profiles you no longer need, with a confirmation prompt.
- Export profiles to JSON files for backup or sharing.
- Import previously exported profiles.
- Automatically assign a unique name when importing a profile with an existing name.
- Detect missing mods when importing profiles.
- Remember the last selected profile between sessions.

### Daily Run Tracker

- Track Daily Run participation toward the Dedication achievement.
- Initialize progress from existing save files when Smart Start is first enabled.
- Monitor Daily Run progress across all three save slots during launcher-monitored game sessions.
- Choose which save slot to track when multiple slots record new Daily Run progress.
- Include games launched through the Streak Reminder.
- Display tracked Daily Run progress and the countdown until the next Daily Run becomes available.

### Mod Manager

- Browse installed mods and their descriptions.
- Search mods by name or description.
- View enabled and disabled mods separately.
- Enable or disable individual mods, or all mods matching the current search.
- View mod thumbnails, including downloaded thumbnails when available.
- View formatted mod descriptions with BBCode support.
- Open Steam Workshop pages when available.

### Save Management

- Back up save data for all three save slots.
- Support standard local Steam save backups and compatible portable save locations.
- Create a backup before launching the game, if enabled.
- Open the backup directory directly from the launcher.

### Existing Portable Installations

- Launch an existing compatible portable game installation.
- Support compatible portable save locations.
- **Ghost Mode** can clean up newly created Isaac folders after a supported portable session, with a confirmation warning.

> [!IMPORTANT]
> Creating new portable game copies is **not included in public releases**. IsaacLauncher does **not** include or distribute game files.

> **Ghost Mode:** After a supported portable session, if the `My Games/Binding of Isaac Repentance+` folder did not exist before the session, Ghost Mode deletes the entire newly created folder and its contents. It may also remove the newly created `My Games` folder if it is empty. Existing folders are not targeted. Back up anything important before enabling it.

### Convenience & Customization

- Remember settings and window position between sessions.
- Back up corrupted configuration files before loading default settings.
- Minimize to the system tray or start minimized.
- Configure custom game and REPENTOGON executable paths.
- Track launcher-recorded daily play streaks.
- Optionally schedule a daily Streak Reminder.
- Custom pixel-inspired interface.

### Automatic Updates - Stable & Beta

- **Stable Channel (default)** - Receive stable releases only.
- **Beta Channel (opt-in)** - Receive prereleases as well as newer stable releases.
- Semantic versioning support.
- In-app **Update / Later / Skip** choices.
- Download progress and installation status.
- Automatic relaunch after updating.
- Rollback support when an update installation fails.

> [!WARNING]
> Beta releases may contain bugs or unfinished features. Switching from Beta to Stable does not automatically downgrade an installed beta build.

---

## Installation

1. Open the [latest stable release](https://github.com/Haltiru/IsaacLauncher/releases/latest).
2. Download the release ZIP.
3. Extract **all files** to a writable folder; keep the included DLLs alongside the executable.
4. Run `IsaacLauncherGUI.exe`. The launcher may request administrator privileges at startup; declining the request allows it to continue with normal permissions, although some operations may be affected.
5. Configure your game path and preferred launch options.

To try prereleases, enable **Receive Beta Updates** on the **About** tab.

## Requirements

| Requirement | Details |
|---|---|
| Operating System | Windows |
| Framework | .NET 10 (Windows Desktop) |
| Game | The Binding of Isaac: Repentance+ |
| Steam | Required for Steam launch mode |
| REPENTOGON | Optional |
| Portable Mode | Existing compatible portable installation |

---

## Build from Source

1. Clone the repository:

   `git clone https://github.com/Haltiru/IsaacLauncher.git`

2. Open `IsaacLauncher.sln` in Visual Studio (2022 or newer, with the .NET 10 SDK installed).
3. Restore NuGet packages.
4. Select the **Release** configuration and build.

> [!NOTE]
> Some private development-only components are excluded from the public source. Debug builds may require additional local files.

---

## Roadmap

### v0.9.0 - First Public Release

Core launcher, multiple launch modes, REPENTOGON integration, Mod Manager, backups, and settings.

### v0.10.0 - Updater & Stability

Improved update installation, recovery, configuration reliability, window positioning, and portable cleanup safeguards.

### v0.11.0 - Live Game Status & Beta Updates

- Live game status, session timer, and total playtime.
- Improved game startup and REPENTOGON monitoring.
- Mod Manager thumbnail and BBCode improvements.
- Stable/Beta update channels with semantic version handling.
- UI refinements, refactoring, and stability improvements.

### v0.11.2 - Stability & Quality Improvements

- Improved popup rendering and custom font consistency.
- Improved launcher and Mod Manager window activation.
- Reworked update management and simplified internal UI logic.
- Reduced duplicated code to improve maintainability.

### v0.12.0 - Profile Manager

- Profile creation, selection and deletion from the launcher.
- Last selected profile is remembered between sessions.
- Unified Mod Manager error reporting.
- Migrated to .NET 10.

### v0.12.1 - Profile Export & Import

- Export profiles to files for backup and sharing.
- Import previously exported profiles.
- Bug fixes and reliability improvements.

### v0.12.2 - Daily Run Tracker & Reminder

- Daily Run participation tracking toward the Dedication achievement.
- Detection of progress across all three save slots.
- Initialization from existing save data.
- Daily Run progress display and next-run countdown.
- Optional scheduled Streak Reminder.
- Daily Run Tracker integration into the Streak Reminder launch flow.
- Improved handling of multiple save slots and portable save detection.
- Bug fixes and reliability improvements.

### Future v0.x Releases

- [ ] Bug fixes and reliability improvements
- [ ] Performance optimizations
- [ ] UI/UX polishing
- [ ] Quality-of-life improvements
- [ ] Further Profile Manager improvements
- [ ] Investigate administrator privilege requirements and request elevation only where necessary

### v1.0.0 - Major Milestone

- [ ] Complete major bug fixes and reliability improvements.
- [ ] Optimize and polish the application and UI.
- [ ] Thoroughly test the finished release.
- [ ] Reach a stable and reliable release state.

**No fixed release date:** v1.0.0 will ship when the launcher is ready.

---

## 🙏 Credits

The Mod Manager's design and workflow were strongly inspired by the **REPENTOGON Team**. IsaacLauncher is independently developed in C#.

## 🐛 Bug Reports & Feature Requests

Please [open a GitHub issue](https://github.com/Haltiru/IsaacLauncher/issues) with the launcher version, steps to reproduce, error messages, and screenshots when relevant.

## ⚠️ Disclaimer

IsaacLauncher is an independent, unofficial fan project. It is not affiliated with or endorsed by Edmund McMillen, the developers or publishers of *The Binding of Isaac*, or the REPENTOGON Team. No game files are included or distributed.

## ❤️ Support

If you find IsaacLauncher useful, consider supporting its development!

- [☕ Support the project on Ko-fi](https://ko-fi.com/haltiru)
- [⭐ Star the GitHub repository](https://github.com/Haltiru/IsaacLauncher)

Feedback and bug reports are always welcome!

---

**Made with ❤️ for The Binding of Isaac community.**

*Good luck on your next run - and may Dead God be with you!* 🏆