; Gibberish installer - built with Inno Setup 6 or 7 (https://jrsoftware.org/isinfo.php)
; Build:  installer\build-installer.cmd   (or open this file in the Inno Setup compiler)
; NOTE: keep AppVersion in sync with src\Gibberish\Properties\AssemblyInfo.cs.

#define AppName      "Gibberish"
#define AppVersion   "1.1.0"
#define AppPublisher "Shani Eytan"
#define AppExe       "Gibberish.exe"
#define BuildDir     "..\src\Gibberish\bin\Release"

[Setup]
; Never change AppId after the first public release - it identifies the app for upgrades/uninstall.
AppId={{6E8ECFC8-152A-4E1F-A8DC-53D7140F466F}
AppName={#AppName}
AppVersion={#AppVersion}
AppPublisher={#AppPublisher}
; Per-user install by default (no administrator prompt); the user may choose "all users" in the dialog.
PrivilegesRequired=lowest
PrivilegesRequiredOverridesAllowed=dialog
DefaultDirName={autopf}\{#AppName}
DefaultGroupName={#AppName}
DisableProgramGroupPage=yes
OutputDir=..\dist
OutputBaseFilename=Gibberish-Setup-{#AppVersion}
SetupIconFile=..\src\Gibberish\Gibberish.ico
UninstallDisplayIcon={app}\{#AppExe}
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
; Ask for the wizard language at startup (the Windows display language is preselected).
ShowLanguageDialog=yes
; Ask the user to close a running copy instead of failing on a locked file.
AppMutex=Local\Gibberish.SingleInstance
CloseApplications=yes

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"
Name: "hebrew"; MessagesFile: "compiler:Languages\Hebrew.isl"

[CustomMessages]
english.DotNetRequired=Gibberish needs .NET Framework 4.7.2 or newer.%nInstall it from https://dotnet.microsoft.com/download/dotnet-framework and run this setup again.
hebrew.DotNetRequired=‏Gibberish דורשת ‎.NET Framework 4.7.2 ומעלה.%nיש להתקין מהכתובת https://dotnet.microsoft.com/download/dotnet-framework ולהפעיל שוב את ההתקנה.

[Files]
Source: "{#BuildDir}\{#AppExe}";                 DestDir: "{app}"; Flags: ignoreversion
Source: "{#BuildDir}\{#AppExe}.config";          DestDir: "{app}"; Flags: ignoreversion
Source: "{#BuildDir}\Gma.System.MouseKeyHook.dll"; DestDir: "{app}"; Flags: ignoreversion

[Icons]
Name: "{group}\{#AppName}";           Filename: "{app}\{#AppExe}"
Name: "{group}\{cm:UninstallProgram,{#AppName}}"; Filename: "{uninstallexe}"

[Registry]
; The program manages its own "start with Windows" entry (first run + the checkbox in its window).
; This line only makes sure the entry is removed when Gibberish is uninstalled.
Root: HKCU; Subkey: "Software\Microsoft\Windows\CurrentVersion\Run"; ValueType: none; ValueName: "Gibberish"; Flags: dontcreatekey uninsdeletevalue

[Run]
Filename: "{app}\{#AppExe}"; Description: "{cm:LaunchProgram,{#AppName}}"; Flags: nowait postinstall skipifsilent

[Code]
// .NET Framework 4.7.2 or newer (Release >= 461808). Built into Windows 10 1803+ and Windows 11.
function IsDotNet472Installed: Boolean;
var
  release: Cardinal;
begin
  Result := RegQueryDWordValue(HKLM, 'SOFTWARE\Microsoft\NET Framework Setup\NDP\v4\Full', 'Release', release)
            and (release >= 461808);
end;

function InitializeSetup: Boolean;
begin
  Result := IsDotNet472Installed;
  if not Result then
    MsgBox(CustomMessage('DotNetRequired'), mbError, MB_OK);
end;
