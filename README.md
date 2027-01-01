# IsaacLauncher

A free, unofficial Windows launcher for **The Binding of Isaac: Repentance+**. Pick your mods or a saved profile, back up your saves and keep your Daily Runs on track.

**[Download for Windows](https://github.com/Haltiru/IsaacLauncher/releases/latest/download/IsaacLauncher_Setup.exe)** · [Website](https://haltiru.hu/isaaclauncher/) · [Guide](https://haltiru.hu/isaaclauncher/guide.html) · [Changelog](https://haltiru.hu/isaaclauncher/changelog.html) · [All releases](https://github.com/Haltiru/IsaacLauncher/releases)

![IsaacLauncher's Launcher tab with launch options, profile selection and live game status](https://raw.githubusercontent.com/Haltiru/Haltiru.github.io/main/isaaclauncher/screenshots/launcher-tab.png)

| Mod Manager | Smart Start and Daily Runs |
|---|---|
| ![Mod Manager with a mod thumbnail, description and the enabled and disabled lists](https://raw.githubusercontent.com/Haltiru/Haltiru.github.io/main/isaaclauncher/screenshots/mod-manager.png) | ![Daily Run progress, runs left for Dedication and the next reset](https://raw.githubusercontent.com/Haltiru/Haltiru.github.io/main/isaaclauncher/screenshots/smart-start.png) |

## Features

- **Launch modes:** Steam, a custom game folder or an existing portable install, with mod toggle, borderless fullscreen, instant launch and optional REPENTOGON (Steam mode).
- **Mod Manager:** search, enable and disable mods, see thumbnails and descriptions.
- **Profiles:** save mod setups, switch between them, export and import as JSON.
- **Daily Runs:** progress toward Dedication (31 runs), Smart Start and an optional 20:00 Streak Reminder.
- **Save backups:** on demand or before every launch.
- **Updates:** built in, with an opt-in beta channel.

How each feature works, including its limitations, is described in the [guide](https://haltiru.hu/isaaclauncher/guide.html).

## Installation

**Installer:** download `IsaacLauncher_Setup.exe` from the [latest release](https://github.com/Haltiru/IsaacLauncher/releases/latest) and run it. It installs for your Windows user and adds a Start menu shortcut. The installer is not code-signed, so Windows SmartScreen may warn you: choose **More info**, then **Run anyway**.

**Portable ZIP:** download `IsaacLauncher.zip`, extract **all** files into a folder you can write to and run `IsaacLauncherGUI.exe`.

The launcher may ask for administrator rights and still runs if you decline. Check the game path on the Settings tab, then press **Play**.

### Requirements

- 64-bit Windows (.NET is included in the download)
- The Binding of Isaac: Repentance+ (not included)
- Steam, for Steam mode
- [REPENTOGON](https://repentogon.com/), optional

> **Warning:** Ghost Mode (portable installs only) deletes the `My Games\Binding of Isaac Repentance+` folder, saves included, if it did not exist before the session. Read [the details](https://haltiru.hu/isaaclauncher/guide.html#portable) before enabling it.

## Roadmap

Planned, not implemented yet:

- **v0.x:** bug fixes, performance, UI polish, quality-of-life and Profile Manager improvements, and asking for administrator rights only where needed.
- **v1.0.0:** a polished, thoroughly tested, stable release. No fixed date.

## Build from source

```bash
git clone https://github.com/Haltiru/IsaacLauncher.git
cd IsaacLauncher
dotnet build IsaacLauncher.sln -c Release
```

You need the .NET 10 SDK on Windows. You can also open `IsaacLauncher.sln` in Visual Studio, restore the NuGet packages and build in Release. Private development-only components are not included, and there is no test project.

The installer is built by the [Build installer](.github/workflows/installer.yml) workflow from the ZIP of a published release, using [Inno Setup](installer/IsaacLauncher.iss).

## Bug reports

[Open an issue](https://github.com/Haltiru/IsaacLauncher/issues/new/choose) with the launcher version, the steps to reproduce, any error message and a screenshot.

## Support

Every feature is free. If you want to support the project anyway, you can [buy me a coffee on Ko-fi](https://ko-fi.com/haltiru) or star the repository.

## Credits

Made by [Haltiru](https://github.com/Haltiru). Thanks to Edmund McMillen for The Binding of Isaac, and to the [REPENTOGON Team](https://repentogon.com/), whose work strongly inspired the Mod Manager's design and workflow. It was developed independently in C#.

## License

IsaacLauncher's source code is licensed under the [GNU General Public License v3.0](LICENSE). Copyright (C) 2026-2027 Haltiru.

The license does not cover third-party material: the Upheaval font (Brian Kent, Ænigma Fonts), artwork taken from or modeled on The Binding of Isaac, mod artwork shown in screenshots, and the names and trademarks of the game. These belong to their respective owners. The NuGet packages (ReaLTaiizor, NuGet.Versioning) keep their own licenses.

## Disclaimer

IsaacLauncher is an independent fan-made project. It is not affiliated with or endorsed by Edmund McMillen, the developers or publishers of The Binding of Isaac, or the REPENTOGON Team. It does not contain or distribute the game.
