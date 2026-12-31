# IsaacLauncher

**A feature-rich Windows launcher for The Binding of Isaac: Repentance+.**

IsaacLauncher is an unofficial, fan-made Windows application that makes it easier to launch *The Binding of Isaac: Repentance+*, manage mods and profiles, back up saves, and customize how the game starts.

**Latest stable release: `v0.12.3` - Daily Run Tracker fixes**

[📥 Download Latest Stable Release](https://github.com/Haltiru/IsaacLauncher/releases/latest) · [🧪 All Releases (including Betas)](https://github.com/Haltiru/IsaacLauncher/releases) · [🐛 Report a Bug](https://github.com/Haltiru/IsaacLauncher/issues) · [💡 Suggest a Feature](https://github.com/Haltiru/IsaacLauncher/issues)

---

## What's New in v0.12.3

A small fix release for the Daily Run Tracker, Streak Reminder and Smart Start.

- **Daily Run recording on monitoring errors:** a completed Daily Run is now recorded even if the launcher's game monitoring fails with an exception, for both normal launches and Streak Reminder launches. The game process exit state is checked directly.
- **Stricter save comparison:** a save slot that appears with 0 Daily Runs no longer counts as a completed Daily Run, and a save that could not be read before launch no longer counts as a new run.
- **Shared session finalization:** normal and reminder launches now use the same post-game step for Daily Run recording and Ghost Mode cleanup.
- **Renamed setting:** "Auto Start Daily" is now "Smart Start".
- **Clearer labels:** the Daily Run counter is labelled "Daily Runs" (with "Run/Runs" in Smart Start mode) instead of "Daily Streak" / "Days".
- **Accurate tooltips and warnings:** the Smart Start, Ghost Mode, REPENTOGON, Game Path and Streak Reminder texts now describe the actual behavior. Long tooltips are wrapped over several lines.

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
- **REPENTOGON Support** - Launch with a configured `REPENTOGONLauncher.exe` in Steam launch mode.
- **Mod Toggle** - Enable or disable mods before launching.
- **Borderless Fullscreen** - Remove the game window borders and title bar and resize it to cover the primary screen.
- **Instant Launch** - Start the game automatically when opening the launcher. If the game is already running, no additional instance is started.
- **Smart Start** - Automatically adjusts mod and REPENTOGON settings according to the current Daily Run cycle. See the Smart Start section below for its exact behavior and limitations.
- **Steam Readiness** - Check whether Steam is ready before a Steam-mode launch. If necessary, the launcher attempts to start Steam and waits for it to become ready.
- **Live Game Status** - See whether the game is stopped, starting, running, or stopping.
- **Session Timer & Total Playtime** - Track the current session and accumulated launcher-tracked playtime.
- **Play/Stop Controls** - Launch, monitor, and stop the running game from the launcher.

### Profile Manager

- Create profiles containing a mod list and the following launch settings:
  - Mods enabled or disabled.
  - Smart Start enabled or disabled.
  - REPENTOGON enabled or disabled.
- Switch between profiles from the launcher's dropdown.
- Delete profiles with a confirmation prompt.
- Export profiles to JSON files for backup or sharing.
- Import previously exported profiles.
- Automatically assign a unique name when importing a profile with an existing name.
- Detect mods missing from the current installation when importing profiles.
- Remember the last selected profile between sessions.

> **Profile scope:** Profiles store the mod list and the three settings listed above. They do not store the game path, launch mode, borderless fullscreen setting, or every other launcher preference.

### Daily Run Tracker

- Read Daily Run counter progress from all three save slots.
- Initialize the displayed progress from readable existing save data when Smart Start is enabled for the first time.
- Compare save data before and after launcher-monitored game sessions.
- Record an increased Daily Run counter after the monitored game process exits.
- If multiple save slots record an increase during the same session, choose which slot's counter value to record.
- Include games launched through the Streak Reminder.
- Display the recorded progress toward the 31-run Dedication achievement.
- Display the countdown until the next Daily Run reset.

The tracker reads save data to detect counter changes. It does not write to the game's save files.

### Smart Start

Smart Start uses the `LastDailyRun` timestamp to determine whether a new Daily Run is available.

- The Daily Run cycle resets at **10:00 UTC**.
- While a new Daily Run is considered available, Smart Start launches Isaac with mods and REPENTOGON disabled.
- After a launcher-monitored game session ends, IsaacLauncher compares the save data from before and after the session.
- When an increased Daily Run counter is detected and recorded, the launcher stores the completion timestamp and restores the normal mod and REPENTOGON settings.
- Normal launch settings remain active until the next Daily Run reset.

**Important limitations:**

- IsaacLauncher must remain running while you play. Fully closing the launcher before the game exits prevents the session from being finalized and the Daily Run counter from being checked.
- Minimizing the launcher to the system tray does not close it; the monitoring process continues running.
- Initializing progress from existing save data sets the displayed counter, but does not determine whether the current Daily Run was already completed before tracking began. Smart Start may therefore continue disabling mods until it detects a new counter increase in a monitored session.
- The tracker detects save counter increases. It does not independently verify a successful Daily Run victory.
- A crashed game process is also considered exited. If the save counter increased before the crash, the tracker may still record that change.

### Mod Manager

- Browse installed mods and their descriptions.
- Search mods by name or description.
- View enabled and disabled mods separately.
- Enable or disable individual mods.
- Enable or disable all mods matching the current search.
- View mod thumbnails, including thumbnails downloaded from Steam when available.
- View formatted mod descriptions with supported BBCode formatting.
- Open Steam Workshop pages when a Workshop ID is available.

### Save Management

- Back up available save data for up to all three save slots.
- Support standard local Steam save backups and the configured portable save location.
- Create a backup before launching the game, if enabled.
- Store automatic backups in timestamped folders.
- Open the backup directory directly from the launcher.

> **Automatic backup:** If automatic backup is enabled and the backup operation fails, the launcher cancels the game launch and displays an error.

### Existing Portable Installations

- Launch an existing compatible portable game installation.
- Portable Mode expects the portable game folder named `portable-saac` next to the launcher.
- Support the portable save location used by that installation.
- **Ghost Mode** can remove newly created Isaac folders after a supported portable session.

> [!IMPORTANT]
> Creating new portable game copies is not included in public Release builds. IsaacLauncher does not provide a copy of the game. You must supply your own compatible game installation.

> **Ghost Mode:** Ghost Mode only performs cleanup in Portable Mode when the `portable-saac/.isaaclauncher-marker` file is present. If the `My Games/Binding of Isaac Repentance+` folder did not exist before the session, the launcher deletes that entire folder and its contents after the game exits. It may also remove the `My Games` folder if that folder did not exist before the session and is empty. Existing folders are not targeted. Back up anything important before enabling Ghost Mode.

### Convenience & Customization

- Remember launcher settings and window position between sessions.
- Back up malformed JSON configuration files before loading default settings.
- Minimize to the system tray or start minimized.
- Configure custom game and REPENTOGON executable paths.
- Track launcher-recorded daily launch streaks.
- Optionally schedule a daily Streak Reminder.
- Use the custom pixel-inspired interface.

> **Streak behavior:** The ordinary streak records a launcher launch attempt before the game process is confirmed to have started. It is not a guarantee that a complete game session took place.

### Streak Reminder

- Optionally schedule a daily reminder at **20:00 local Windows time** using Windows Task Scheduler.
- The reminder appears only when:
  - The reminder setting is enabled.
  - IsaacLauncher has not recorded a launch attempt for the current local day.
  - Isaac is not already running.
- Launching Isaac through the reminder uses the same game monitoring and Daily Run finalization flow.
- If the main launcher is already running, the reminder forwards the launch request to that instance.

### Automatic Updates - Stable & Beta

- **Stable Channel (default)** - Receive stable releases only.
- **Beta Channel (opt-in)** - Receive prereleases as well as newer stable releases.
- Semantic version comparison.
- In-app **Update / Later / Skip** choices.
- Download progress and installation status.
- Automatic installation and relaunch after updating.
- Rollback support if update installation fails.

> [!WARNING]
> Beta releases may contain bugs or unfinished features. Switching from Beta to Stable does not automatically downgrade an installed beta build.

---

## Known Limitations

- Daily Run tracking requires a launcher-monitored game session. Games started directly outside IsaacLauncher are not tracked.
- The launcher must remain running until the game process exits for the Daily Run comparison and session finalization to occur.
- Daily Run detection is based on save counter changes, not direct verification of the Daily Run result.
- The first Smart Start progress initialization does not determine whether the current Daily Run was already completed before tracking was enabled.
- Daily Run slot selection chooses a progress value to record; it does not permanently bind the tracker to one save slot.
- The ordinary streak records a launch attempt, not a confirmed successful game session.
- Automatic save backup failure prevents the game from launching.
- Ghost Mode requires a supported portable installation with the launcher marker file.
- The application is Windows-only and uses Windows-specific APIs and services.

---

## Installation

1. Open the [latest stable release](https://github.com/Haltiru/IsaacLauncher/releases/latest).
2. Download the release ZIP.
3. Extract **all files** to a writable folder. Keep the included DLLs alongside the executable.
4. Run `IsaacLauncherGUI.exe`.
5. The launcher may request administrator privileges at startup. If you decline the request, it continues with normal permissions, although some operations may be affected.
6. Configure your game path and preferred launch options.

To try prereleases, enable **Receive Beta Updates** on the **About** tab.

---

## Requirements

| Requirement | Details |
|---|---|
| Operating System | Windows |
| Framework | .NET 10 Windows Desktop Runtime |
| Game | The Binding of Isaac: Repentance+ |
| Steam | Required for Steam launch mode |
| REPENTOGON | Optional; supported in Steam launch mode |
| Custom Mode | A game folder containing `isaac-ng.exe` |
| Portable Mode | An existing compatible installation in `portable-saac` next to the launcher |

---

## Build from Source

1. Clone the repository:

   `git clone https://github.com/Haltiru/IsaacLauncher.git`

2. Open `IsaacLauncher.sln` in an IDE that supports the .NET 10 SDK, or build it from the command line.
3. Restore NuGet packages.
4. Select the **Release** configuration and build.

Command-line build:

`dotnet build IsaacLauncher.sln -c Release`

> [!NOTE]
> Some private development-only components are excluded from the public source. Debug builds may require additional local files. The public source tree does not contain a test project.

---

## Roadmap

The following entries describe previously released milestones and future development plans. Future items are not implemented features.

### v0.9.0 - First Public Release

Core launcher, multiple launch modes, REPENTOGON integration, Mod Manager, backups, and settings.

### v0.10.0 - Updater & Stability

Improved update installation, recovery, configuration reliability, window positioning, and portable cleanup safeguards.

### v0.11.0 - Live Game Status & Beta Updates

- Live game status, session timer, and total playtime.
- Improved game startup and REPENTOGON monitoring.
- Mod Manager thumbnail and BBCode improvements.
- Stable/Beta update channels with semantic version handling.
- UI refinements and stability improvements.

### v0.11.2 - Stability & Quality Improvements

- Improved popup rendering and custom font consistency.
- Improved launcher and Mod Manager window activation.
- Reworked update management and simplified internal UI logic.
- Reduced duplicated code.

### v0.12.0 - Profile Manager

- Profile creation, selection, and deletion.
- Last selected profile remembered between sessions.
- Unified Mod Manager error reporting.
- Migration to .NET 10.

### v0.12.1 - Profile Export & Import

- Export profiles to files for backup and sharing.
- Import previously exported profiles.
- Bug fixes and reliability improvements.

### v0.12.2 - Daily Run Tracker & Reminder

- Daily Run counter tracking toward the Dedication achievement.
- Detection across all three save slots.
- Initialization from existing save data.
- Daily Run progress display and next-reset countdown.
- Optional scheduled Streak Reminder.
- Daily Run Tracker integration into the Streak Reminder launch flow.
- Improved handling of multiple save slots and portable save detection.
- Bug fixes and reliability improvements.

### v0.12.3 - Daily Run Tracker fixes

- Daily Run recording when game monitoring fails with an exception (normal and Streak Reminder launches).
- New save slots with 0 Daily Runs and unreadable saves no longer count as completed runs.
- Shared post-game session finalization.
- "Auto Start Daily" renamed to "Smart Start"; Daily Run counter labels updated.
- Tooltip and Ghost Mode warning text corrected to match the actual behavior.

### Future v0.x Releases

- [ ] Bug fixes and reliability improvements.
- [ ] Performance optimizations.
- [ ] UI/UX polishing.
- [ ] Quality-of-life improvements.
- [ ] Further Profile Manager improvements.
- [ ] Investigate administrator privilege requirements and request elevation only where necessary.

### v1.0.0 - Major Milestone

- [ ] Complete major bug fixes and reliability improvements.
- [ ] Optimize and polish the application and UI.
- [ ] Thoroughly test the finished release.
- [ ] Reach a stable and reliable release state.

**No fixed release date:** v1.0.0 will ship when the launcher is ready.

---

## Credits

The Mod Manager's design and workflow were strongly inspired by the **REPENTOGON Team**. IsaacLauncher is independently developed in C#.

## Bug Reports & Feature Requests

Please [open a GitHub issue](https://github.com/Haltiru/IsaacLauncher/issues) with the launcher version, steps to reproduce, error messages, and screenshots when relevant.

## Disclaimer

IsaacLauncher is an independent, unofficial fan project. It is not affiliated with or endorsed by Edmund McMillen, the developers or publishers of *The Binding of Isaac*, or the REPENTOGON Team.

IsaacLauncher is a launcher and management tool, not a copy of the game. You must provide your own compatible game installation.

## Support

If you find IsaacLauncher useful, consider supporting its development!

- [☕ Support the project on Ko-fi](https://ko-fi.com/haltiru)
- [⭐ Star the GitHub repository](https://github.com/Haltiru/IsaacLauncher)

Feedback and bug reports are always welcome!

---

**Made with ❤️ for The Binding of Isaac community.**

*Good luck on your next run - and may Dead God be with you!* 🏆