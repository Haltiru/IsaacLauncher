# IsaacLauncher

**A feature-rich Windows launcher for The Binding of Isaac:
Repentance+.**

IsaacLauncher is an unofficial, fan-made Windows application that
makes it easier to launch *The Binding of Isaac: Repentance+*, manage
mods, manage profiles, back up saves, and customize how the game starts.

**Latest stable version: `v0.12.1` --- Profile Export & Import**

**Latest beta version: `v0.12.2-beta.1` --- Daily Run Tracker &
Reminder**

[📥 Download Latest Stable
Release](https://github.com/Haltiru/IsaacLauncher/releases/latest) · [🧪
All Releases (including
Betas)](https://github.com/Haltiru/IsaacLauncher/releases) · [🐛 Report
a Bug](https://github.com/Haltiru/IsaacLauncher/issues) · [💡 Suggest a
Feature](https://github.com/Haltiru/IsaacLauncher/issues)

------------------------------------------------------------------------

## What's New in v0.12.1

This release introduces Profile Export & Import, allowing users to back
up their profiles and transfer them between installations. It also
includes several bug fixes and reliability improvements.

-   **Profile Export:** Export saved profiles to files for backup or
    sharing.
-   **Profile Import:** Import previously exported profiles into
    IsaacLauncher.
-   Various bug fixes and reliability improvements.

See the [release
notes](https://github.com/Haltiru/IsaacLauncher/releases/tag/v0.12.1)
for more details.

## What's New in v0.12.2-beta.1

This beta introduces Daily Run tracking and an optional streak reminder,
alongside additional improvements.

-   **Daily Run Tracker:** Track Daily Run participation progress toward
    the Dedication achievement.
-   **Multiple Save Slot Detection:** Detect Daily Run progress across
    all three save slots and let users choose which save to track when
    multiple slots record progress.
-   **Daily Run Streak UI:** Display Daily Run progress separately from
    the regular streak.
-   **Streak Reminder:** An optional scheduled reminder for daily play
    sessions.
-   **Known limitation:** Daily Run tracking is not yet integrated with
    games launched through the Streak Reminder.
-   Various UI refinements and bug fixes.

> [!WARNING] This is a beta release. Features may be unfinished and
> bugs may occur. The Streak Reminder currently does not update Daily
> Run Tracker progress when it launches the game. Please report any
> other issues you encounter.

------------------------------------------------------------------------

## Screenshots

### Launcher --- Game Controls, Profiles & Live Status

![Launcher tab showing game options, profile selection and live game
status](docs/screenshots/launcher-tab.png)

### Settings --- Launch Preferences

![Settings tab with launch mode and system tray
preferences](docs/screenshots/settings-tab.png)

### Tools --- Save Backups

![Tools tab showing save backup
controls](docs/screenshots/tools-tab.png)

### About --- Updates & Links

![About tab showing beta update option and project
links](docs/screenshots/about-tab.png)

### Mod Manager

![Mod Manager showing a mod thumbnail, formatted description, enabled
and disabled mod lists](docs/screenshots/mod-manager.png)

------------------------------------------------------------------------

## Features

### Game Launcher & Monitoring

-   **Multiple launch modes** --- Steam, a custom executable, or an
    existing compatible portable installation.
-   **REPENTOGON support** --- Launch with a configured REPENTOGON
    executable.
-   **Mod toggle** --- Enable or disable mods before launching.
-   **Borderless fullscreen** --- Launch in a borderless window.
-   **Instant Launch** --- Start the game automatically when opening the
    launcher.
-   **Smart Start** --- Adjust launch options around daily challenge
    availability.
-   **Steam readiness** --- Help ensure Steam is available before
    Steam-mode launches.
-   **Live Game Status** --- See whether the game is stopped, starting,
    running, or stopping.
-   **Session timer & total playtime** --- Track the current session and
    accumulated launcher-tracked playtime.
-   **Play/Stop controls** --- Monitor and stop the running game from
    the launcher.

### Profile Manager

-   Create profiles that save your current mod configuration and launch
    options.
-   Switch between profiles from the launcher's dropdown.
-   Delete profiles you no longer need, with a confirmation prompt.
-   Export profiles to files for backup or sharing.
-   Import previously exported profiles.
-   The launcher remembers the last selected profile between sessions.

### Mod Manager

-   Browse installed mods and their descriptions.
-   Search mods by name or description.
-   View enabled and disabled mods separately.
-   Enable or disable individual mods, or all mods matching the current
    search.
-   View mod thumbnails, including downloaded thumbnails when available.
-   View formatted mod descriptions with BBCode support.
-   Open Steam Workshop pages when available.

### Save Management

-   Back up save data for all three save slots.
-   Support regular Steam and compatible portable save locations.
-   Create a backup before launching the game, if enabled.
-   Open the backup directory directly from the launcher.

### Existing Portable Installations

-   Launch an existing compatible portable game installation.
-   Support compatible portable save locations.
-   **Ghost Mode** can clean up newly created Isaac folders after a
    supported portable session, with a confirmation warning.

> [!IMPORTANT] Creating new portable game copies is **not included in
> public releases**. IsaacLauncher does **not** include or distribute
> game files.

> **Ghost Mode:** Cleanup may remove temporary `options.ini`, logs, and
> `save_backups` from newly created Isaac folders. Back up anything
> important before enabling it. Existing Isaac folders are not targeted.

### Convenience & Customization

-   Remember settings and window position between sessions.
-   Config recovery backups for damaged configuration files.
-   Minimize to the system tray or start minimized.
-   Custom game and REPENTOGON executable paths.
-   Daily streak tracking and custom pixel-inspired UI.
-   **Daily Run Tracker** --- Track Daily Run participation progress
    toward the Dedication achievement.
-   **Streak Reminder** --- An optional scheduled reminder for daily
    play sessions.

### Automatic Updates --- Stable & Beta

-   **Stable channel (default)** --- Receive stable releases only.
-   **Beta channel (opt-in)** --- Receive prereleases as well as newer
    stable releases.
-   Semantic versioning support (for example, `0.12.2-beta.1` and
    `0.12.2`).
-   In-app **Update / Later / Skip** choices.
-   Download progress, installation status, automatic relaunch, and
    rollback on installation errors.

> [!WARNING] Beta releases may contain bugs or unfinished features.
> Switching from Beta to Stable does not automatically downgrade an
> installed beta build.

------------------------------------------------------------------------

## Installation

1.  Open the [latest stable
    release](https://github.com/Haltiru/IsaacLauncher/releases/latest).
2.  Download the release ZIP.
3.  Extract **all files** to a writable folder; keep the included DLLs
    alongside the executable.
4.  Run `IsaacLauncherGUI.exe`. The launcher may request administrator
    privileges at startup; declining the request allows it to continue
    with normal permissions, although some operations may be affected.
5.  Configure your game path and preferred launch options.

To try prereleases, enable **Receive Beta Updates** on the **About**
tab.

## Requirements

| Requirement | Details |
|---|---|
| Operating system | Windows |
| Framework | .NET 10 (Windows Desktop) |
| Game | The Binding of Isaac: Repentance+ |
| Steam | Required for Steam launch mode |
| REPENTOGON | Optional |
| Portable mode | Existing compatible portable installation |

---

## Build from Source

1.  Clone the repository:
    `git clone https://github.com/Haltiru/IsaacLauncher.git`
2.  Open `IsaacLauncher.sln` in Visual Studio (2022 or newer, with
    the .NET 10 SDK installed).
3.  Restore NuGet packages.
4.  Select the **Release** configuration and build.

> [!NOTE] Some private development-only components are excluded from
> the public source. Debug builds may require additional local files.

------------------------------------------------------------------------

## Roadmap

### v0.9.0 --- First Public Release

Core launcher, multiple launch modes, REPENTOGON integration, Mod
Manager, backups, and settings.

### v0.10.0 --- Updater & Stability

Improved update installation, recovery, configuration reliability,
window positioning, and portable cleanup safeguards.

### v0.11.0 --- Live Game Status & Beta Updates

-   Live game status, session timer, and total playtime.
-   Improved game startup and REPENTOGON monitoring.
-   Mod Manager thumbnail and BBCode improvements.
-   Stable/Beta update channels with semantic version handling.
-   UI refinements, refactoring, and stability improvements.

### v0.11.2 --- Stability & Quality Improvements

-   Improved popup rendering and custom font consistency.
-   Improved launcher and Mod Manager window activation.
-   Reworked update management and simplified internal UI logic.
-   Reduced duplicated code to improve maintainability.

### v0.12.0 --- Profile Manager

-   Profile creation, selection and deletion from the launcher.
-   Last selected profile is remembered between sessions.
-   Unified Mod Manager error reporting.
-   Migrated to .NET 10.

### v0.12.1 --- Profile Export & Import

-   Export profiles to files for backup and sharing.
-   Import previously exported profiles.
-   Bug fixes and reliability improvements.

### v0.12.2-beta.1 --- Daily Run Tracker & Reminder

-   Daily Run participation tracking toward the Dedication achievement.
-   Detection of progress across all three save slots.
-   Daily Run streak display.
-   Optional scheduled streak reminder.
-   [ ] Integrate Daily Run tracking into the Streak Reminder launch
    flow.
-   Additional bug fixes and UI improvements.

### Future v0.x Releases

-   [ ] Bug fixes and reliability improvements
-   [ ] Performance optimizations
-   [ ] UI/UX polishing
-   [ ] Quality-of-life features
-   [ ] Further Profile Manager improvements
-   [ ] Investigate administrator privilege requirements and request
    elevation only where necessary

### v1.0.0 --- Major Milestone

-   [ ] Complete the Profile Manager with further profile features.
-   [ ] Complete major bug fixes and reliability improvements.
-   [ ] Optimize and polish the application and UI.
-   [ ] Thoroughly test the finished release.

**No fixed release date:** v1.0.0 will ship when the launcher is ready.

------------------------------------------------------------------------

## 🙏 Credits

The Mod Manager's design and workflow were strongly inspired by the
**REPENTOGON Team**. IsaacLauncher is independently developed in C#.

## 🐛 Bug Reports & Feature Requests

Please [open a GitHub
issue](https://github.com/Haltiru/IsaacLauncher/issues) with the
launcher version, steps to reproduce, error messages, and screenshots
when relevant.

## ⚠️ Disclaimer

IsaacLauncher is an independent, unofficial fan project. It is not
affiliated with or endorsed by Edmund McMillen, the developers or
publishers of *The Binding of Isaac*, or the REPENTOGON Team. No game
files are included or distributed.

## ❤️ Support

If you find IsaacLauncher useful, consider supporting its development!

- [☕ Support the project on Ko-fi](https://ko-fi.com/haltiru)
- [⭐ Star the GitHub repository](https://github.com/Haltiru/IsaacLauncher)

Feedback and bug reports are always welcome!
