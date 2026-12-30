; Tubbal installer. Build Tubbal.sln in Release first, then compile this file with Inno Setup 6.
; FastReport Open Source and SQLite are part of the Release output, so they are installed with the program.
#define AppVersion "2.1.0"
#ifndef BuildDir
  #define BuildDir "..\Tubbal\bin\Release"
#endif

[Setup]
AppId={{6A0C3E57-52B4-4C0C-9E0B-7B1B6B0F4D21}
AppName=Tubbal Pathology Software
AppVersion={#AppVersion}
DefaultDirName={autopf}\Tubbal
DefaultGroupName=Tubbal
DisableProgramGroupPage=yes
; Installs for the current Windows user, so no administrator rights are needed.
PrivilegesRequired=lowest
MinVersion=10.0
OutputDir=Output
OutputBaseFilename=TubbalSetup
SetupIconFile=..\tubal.ico
UninstallDisplayIcon={app}\Tubbal.exe
WizardStyle=modern
Compression=lzma2
SolidCompression=yes
CloseApplications=yes

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"

[Files]
Source: "{#BuildDir}\Tubbal.exe"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#BuildDir}\Tubbal.exe.config"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#BuildDir}\Bunifu_UI_v1.52.dll"; DestDir: "{app}"; Flags: ignoreversion
; SQLite database engine
Source: "{#BuildDir}\System.Data.SQLite.dll"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#BuildDir}\x86\SQLite.Interop.dll"; DestDir: "{app}\x86"; Flags: ignoreversion
; FastReport Open Source and the report layouts
Source: "{#BuildDir}\FastReport*.dll"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#BuildDir}\Reports\*.frx"; DestDir: "{app}\Reports"; Flags: ignoreversion
Source: "THIRD-PARTY-NOTICES.txt"; DestDir: "{app}"; Flags: ignoreversion

[Icons]
Name: "{group}\Tubbal"; Filename: "{app}\Tubbal.exe"
Name: "{autodesktop}\Tubbal"; Filename: "{app}\Tubbal.exe"; Tasks: desktopicon

[Run]
; Creates the database and asks for the administrator username and password.
; It does nothing if an administrator already exists (upgrade or reinstall).
Filename: "{app}\Tubbal.exe"; Parameters: "/setup"; StatusMsg: "Creating the administrator account..."; Flags: skipifsilent
Filename: "{app}\Tubbal.exe"; Description: "{cm:LaunchProgram,Tubbal}"; Flags: nowait postinstall skipifsilent

[Code]
function InitializeSetup(): Boolean;
var
  Release: Cardinal;
begin
  Result := RegQueryDWordValue(HKLM, 'SOFTWARE\Microsoft\NET Framework Setup\NDP\v4\Full', 'Release', Release) and (Release >= 528040);
  if not Result then
    SuppressibleMsgBox('Tubbal needs Microsoft .NET Framework 4.8. Please install it from Microsoft and run this setup again.', mbCriticalError, MB_OK, IDOK);
end;
