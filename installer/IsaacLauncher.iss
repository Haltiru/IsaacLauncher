; IsaacLauncher installer (Inno Setup 6.3 or newer).
; It packages the files of an already released IsaacLauncher.zip.
;
; Build by hand:
;   ISCC.exe /DAppVersion=0.12.3 /DSourceDir=C:\path\to\extracted\zip installer\IsaacLauncher.iss
; The result is installer\output\IsaacLauncher_Setup.exe

#ifndef AppVersion
  #define AppVersion "0.0.0"
#endif
#ifndef SourceDir
  #define SourceDir "..\payload"
#endif
#define AppExe "IsaacLauncherGUI.exe"

[Setup]
; Never change AppId: it is how a newer installer finds the old installation.
AppId={{7C1E5B2A-9D4F-4E63-A0B8-3F6C21D9E845}
AppName=IsaacLauncher
AppVersion={#AppVersion}
AppVerName=IsaacLauncher {#AppVersion}
AppPublisher=Haltiru
AppPublisherURL=https://haltiru.hu/isaaclauncher/
AppSupportURL=https://github.com/Haltiru/IsaacLauncher/issues
; Per-user folder: the launcher's own updater has to be able to write here.
; The release is a 64-bit, self-contained build (.NET is inside the exe).
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
PrivilegesRequired=lowest
DefaultDirName={localappdata}\Programs\IsaacLauncher
DisableProgramGroupPage=yes
; Same name as in SingleInstanceManager.cs, so setup asks to close a running launcher.
AppMutex=Local\IsaacLauncher.SingleInstance
SetupIconFile=..\IsaacLauncherGUI\IsaacLauncher-Icon.ico
UninstallDisplayIcon={app}\{#AppExe}
OutputDir=output
OutputBaseFilename=IsaacLauncher_Setup
Compression=lzma2/max
SolidCompression=yes
WizardStyle=modern

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"
Name: "hungarian"; MessagesFile: "compiler:Languages\Hungarian.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"

[Files]
Source: "{#SourceDir}\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{autoprograms}\IsaacLauncher"; Filename: "{app}\{#AppExe}"; WorkingDir: "{app}"
Name: "{autodesktop}\IsaacLauncher"; Filename: "{app}\{#AppExe}"; WorkingDir: "{app}"; Tasks: desktopicon

[Run]
; shellexec lets the launcher ask for administrator rights itself.
Filename: "{app}\{#AppExe}"; Description: "{cm:LaunchProgram,IsaacLauncher}"; Flags: nowait postinstall skipifsilent shellexec

[UninstallRun]
; Remove the Streak Reminder task if the user had turned it on.
Filename: "{sys}\schtasks.exe"; Parameters: "/delete /tn IsaacLauncherStreakReminder /f"; Flags: runhidden; RunOnceId: "RemoveReminder"

[UninstallDelete]
; Left behind by the built-in updater. Settings, Backups and portable-saac are kept.
Type: filesandordirs; Name: "{app}\.update-backup"
