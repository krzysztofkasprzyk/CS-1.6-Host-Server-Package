Unicode true
RequestExecutionLevel user
!include "MUI2.nsh"
!define APP "CS 1.6 Friends Launcher"
!define KEY "Software\Microsoft\Windows\CurrentVersion\Uninstall\CS16Friends"
Name "${APP} 0.2.0-rc.9"
VIProductVersion "0.2.0.9"
VIAddVersionKey "ProductName" "${APP}"
VIAddVersionKey "FileDescription" "Instalator Friends"
VIAddVersionKey "LegalCopyright" "Friends contributors"
VIAddVersionKey "FileVersion" "0.2.0-rc.9"
VIAddVersionKey "ProductVersion" "0.2.0-rc.9"
OutFile "..\dist\CS16-Friends-Setup.exe"
InstallDir "$LOCALAPPDATA\Programs\CS16Friends"
InstallDirRegKey HKCU "${KEY}" "InstallLocation"
BrandingText "Friends   /   0.2.0-rc.9"
!include "nsDialogs.nsh"
!include "LogicLib.nsh"
!include "x64.nsh"
Var ProfileFull
Var ProfilePlayer
Var ProfileHost
Var VpnCheck
Var Flags
Var Guard
Var LocalSetup
Var RepairChoice
Function Options
 nsDialogs::Create 1018
 Pop $0
 ${NSD_CreateLabel} 0 0 100% 18u "Jak chcesz przygotować grę? Po instalacji otworzy się kreator."
 Pop $0
 ${NSD_CreateRadioButton} 0 20u 100% 15u "Mam grę • wyszukaj lub wskaż plik EXE"
 Pop $ProfileFull
 ${NSD_Check} $ProfileFull
 ${NSD_CreateRadioButton} 0 38u 100% 15u "Mam własny podpisany instalator gry i sumę SHA-256"
 Pop $LocalSetup
 ${NSD_CreateRadioButton} 0 56u 100% 15u "Mam Counter-Strike na Steam"
 Pop $ProfilePlayer
 ${NSD_CreateRadioButton} 0 74u 100% 15u "Tylko serwer • pobierz HLDS przez SteamCMD"
 Pop $ProfileHost
 ${NSD_CreateRadioButton} 0 92u 100% 15u "Sprawdź i napraw istniejącą instalację"
 Pop $RepairChoice
 ${NSD_CreateCheckbox} 0 114u 100% 16u "Dodaj Radmin VPN • wymaga potwierdzenia sterownika"
 Pop $VpnCheck
 ${NSD_CreateLabel} 0 134u 100% 18u "Gra nie jest dołączona. Serwer można dodać później."
 Pop $0
 nsDialogs::Show
FunctionEnd
Function SaveOptions
 StrCpy $Flags "--existing"
 ${NSD_GetState} $LocalSetup $0
 ${If} $0 == ${BST_CHECKED}
 StrCpy $Flags '--local "$EXEDIR\Installers\cs_16_installer.exe"'
 ${EndIf}
 ${NSD_GetState} $ProfilePlayer $0
 ${If} $0 == ${BST_CHECKED}
 StrCpy $Flags "--library"
 ${EndIf}
 ${NSD_GetState} $ProfileHost $0
 ${If} $0 == ${BST_CHECKED}
 StrCpy $Flags "--server-only"
 ${EndIf}
 ${NSD_GetState} $RepairChoice $0
 ${If} $0 == ${BST_CHECKED}
 StrCpy $Flags "--repair"
 ${EndIf}
 ${NSD_GetState} $VpnCheck $0
 ${If} $0 == ${BST_CHECKED}
 StrCpy $Flags "$Flags --vpn"
 ${EndIf}
FunctionEnd
!define MUI_ABORTWARNING
!insertmacro MUI_PAGE_WELCOME
Page custom Options SaveOptions
!insertmacro MUI_PAGE_DIRECTORY
!insertmacro MUI_PAGE_INSTFILES
!define MUI_FINISHPAGE_RUN "$INSTDIR\Friends.exe"
!define MUI_FINISHPAGE_RUN_PARAMETERS "$Flags"
!insertmacro MUI_PAGE_FINISH
!insertmacro MUI_UNPAGE_CONFIRM
!insertmacro MUI_UNPAGE_INSTFILES
!insertmacro MUI_LANGUAGE "Polish"
Function .onInit
 System::Call 'kernel32::CreateMutexW(p 0,i 0,w "Local\CS16FriendsSetup")p.r0 ?e'
 Pop $1
 StrCpy $Guard $0
 ${If} $1 == 183
 MessageBox MB_OK "Instalator jest już otwarty." /SD IDOK
 Abort
 ${EndIf}
 System::Call 'kernel32::OpenMutexW(i 0x100000,i 0,w "Local\FriendsLauncher16")p.r0'
 ${If} $0 != 0
 MessageBox MB_OK "Zamknij launcher przed aktualizacją." /SD IDOK
 Abort
 ${EndIf}
 ${IfNot} ${RunningX64}
 MessageBox MB_OK "Wymagany system Windows x64." /SD IDOK
 Abort
 ${EndIf}
 SetRegView 64
 ReadRegDWORD $0 HKLM "SOFTWARE\Microsoft\NET Framework Setup\NDP\v4\Full" "Release"
 SetRegView 32
 IntCmp $0 378389 ready missing ready
 missing:
 MessageBox MB_OK|MB_ICONSTOP "Wymagany .NET Framework 4.5 lub nowszy. Zaktualizuj system Windows." /SD IDOK
 Abort
 ready:
FunctionEnd
Section
 SetShellVarContext current
 ReadRegStr $0 HKCU "${KEY}" "InstallLocation"
 StrCmp $0 "$INSTDIR" install
 IfFileExists "$INSTDIR\Friends.exe" collision
 IfFileExists "$INSTDIR\Friends-License.txt" collision
 IfFileExists "$INSTDIR\Friends-Source.txt" collision
 IfFileExists "$INSTDIR\Friends-GPL.txt" collision
 IfFileExists "$INSTDIR\Uninstall-Friends.exe" collision install
 collision:
 MessageBox MB_ICONSTOP|MB_OK "W tym folderze są pliki o tej samej nazwie. Wybierz pusty katalog." /SD IDOK
 Abort
 install:
 SetOutPath "$INSTDIR"
 File "..\dist\Friends.exe"
 File /oname=Friends-License.txt "..\LICENSE"
 File /oname=Friends-Source.txt "source.txt"
 File /oname=Friends-GPL.txt "..\plugins\COPYING"
 WriteUninstaller "$INSTDIR\Uninstall-Friends.exe"
 CreateShortcut "$DESKTOP\${APP}.lnk" "$INSTDIR\Friends.exe"
 CreateShortcut "$SMPROGRAMS\${APP}.lnk" "$INSTDIR\Friends.exe"
 WriteRegStr HKCU "${KEY}" "DisplayName" "${APP}"
 WriteRegStr HKCU "${KEY}" "DisplayVersion" "0.2.0-rc.9"
 WriteRegStr HKCU "${KEY}" "DisplayIcon" "$INSTDIR\Friends.exe"
 WriteRegStr HKCU "${KEY}" "InstallLocation" "$INSTDIR"
 WriteRegStr HKCU "${KEY}" "UninstallString" '$\"$INSTDIR\Uninstall-Friends.exe$\"'
SectionEnd
Section "Uninstall"
 SetShellVarContext current
 Delete "$DESKTOP\${APP}.lnk"
 Delete "$SMPROGRAMS\${APP}.lnk"
 Delete "$INSTDIR\Friends.exe"
 Delete "$INSTDIR\Friends-License.txt"
 Delete "$INSTDIR\Friends-Source.txt"
 Delete "$INSTDIR\Friends-GPL.txt"
 Delete "$INSTDIR\Uninstall-Friends.exe"
 DeleteRegKey HKCU "${KEY}"
 RMDir "$INSTDIR"
SectionEnd
