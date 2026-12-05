#define AppName "Flip Clock"
#define AppVer "1.0.0"
[Setup]
AppId={{B7C1F3A2-5D4E-4F6A-9C21-7E8A1D3B5F90}
AppName={#AppName}
AppVersion={#AppVer}
AppPublisher=Flip Clock
DefaultDirName={autopf}\FlipClock
DisableDirPage=yes
DisableProgramGroupPage=yes
PrivilegesRequired=admin
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
OutputDir=installer
OutputBaseFilename=FlipClock-Setup
SetupIconFile=FlipClock.ico
UninstallDisplayIcon={app}\FlipClock.exe
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
[Tasks]
Name: "setscr"; Description: "Set Flip Clock as my screensaver"
Name: "desktopicon"; Description: "Create a desktop shortcut"; Flags: unchecked
[Files]
Source: "out\*"; DestDir: "{app}"; Excludes: "install.ps1"; Flags: recursesubdirs ignoreversion
Source: "out\FlipClock.scr"; DestDir: "{sys}"; Flags: ignoreversion
[Icons]
Name: "{autoprograms}\Flip Clock"; Filename: "{app}\FlipClock.exe"
Name: "{autodesktop}\Flip Clock"; Filename: "{app}\FlipClock.exe"; Tasks: desktopicon
[Run]
Filename: "rundll32.exe"; Parameters: "desk.cpl,InstallScreenSaver {sys}\FlipClock.scr"; Tasks: setscr; Flags: runasoriginaluser nowait
[UninstallDelete]
Type: filesandordirs; Name: "{localappdata}\FlipClock"
