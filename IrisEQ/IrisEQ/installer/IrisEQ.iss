[Setup]
AppId=IrisEQ.InterCentury
AppName=IrisEQ
AppVersion={#AppVer}
DefaultDirName={autopf}\IrisEQ
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
PrivilegesRequired=admin
LicenseFile=license.txt
SetupIconFile=..\IrisEQ Icon 4 mic.ico
UninstallDisplayIcon={app}\IrisEQ.exe
OutputDir=..\setup-bin
OutputBaseFilename=IrisEQ-{#AppVer}-setup

[Tasks]
Name: desktopicon; Description: "Create a desktop shortcut"

[Files]
Source: "..\bin\out\*"; DestDir: "{app}"; Flags: recursesubdirs ignoreversion
Source: "vbcable\*"; DestDir: "{tmp}\vbcable"; Flags: recursesubdirs deleteafterinstall
Source: "vc_redist.x64.exe"; DestDir: "{tmp}"; Flags: deleteafterinstall

[Icons]
Name: "{autoprograms}\IrisEQ"; Filename: "{app}\IrisEQ.exe"
Name: "{autodesktop}\IrisEQ"; Filename: "{app}\IrisEQ.exe"; Tasks: desktopicon

[Run]
Filename: "{tmp}\vc_redist.x64.exe"; Parameters: "/install /quiet /norestart"; Check: NeedsVC
Filename: "{tmp}\vbcable\VBCABLE_Setup_x64.exe"; Parameters: "-i -h"; WorkingDir: "{tmp}\vbcable"; StatusMsg: "Installing VB-CABLE audio driver (by VB-Audio)..."; Check: NeedsCable
Filename: "{app}\IrisEQ.exe"; Parameters: "--setup-mic"; StatusMsg: "Creating the IrisEQ microphone..."
Filename: "{app}\IrisEQ.exe"; Description: "Run IrisEQ"; Flags: postinstall nowait skipifsilent

[Code]
var CableMissing: Boolean;

function InitializeSetup: Boolean;
var Code: Integer;
begin
  CableMissing := not (Exec('powershell.exe', '-NoProfile -Command "if (Get-CimInstance Win32_SoundDevice | Where-Object Name -like ''*VB-Audio Virtual Cable*'') { exit 0 } else { exit 1 }"', '', SW_HIDE, ewWaitUntilTerminated, Code) and (Code = 0));
  Result := True;
end;

function NeedsCable: Boolean;
begin
  Result := CableMissing;
end;

function NeedRestart: Boolean;
begin
  Result := CableMissing;
end;

function NeedsVC: Boolean;
var V: Cardinal;
begin
  Result := not (RegQueryDWordValue(HKLM64, 'SOFTWARE\Microsoft\VisualStudio\14.0\VC\Runtimes\x64', 'Installed', V) and (V = 1));
end;
