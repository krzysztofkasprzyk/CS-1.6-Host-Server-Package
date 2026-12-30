Unicode true
RequestExecutionLevel user
!include "MUI2.nsh"
!define APP "CS 1.6 Friends Launcher"
!define KEY "Software\Microsoft\Windows\CurrentVersion\Uninstall\CS16Friends"
Name "${APP} 0.2.0-rc.2"
OutFile "../dist/CS16-Friends-Setup.exe"
InstallDir "$LOCALAPPDATA\Programs\CS16Friends"
InstallDirRegKey HKCU "${KEY}" "InstallLocation"
BrandingText "Friends   /   0.2.0-rc.2"
!define MUI_ABORTWARNING
!insertmacro MUI_PAGE_WELCOME
!insertmacro MUI_PAGE_DIRECTORY
!insertmacro MUI_PAGE_INSTFILES
!define MUI_FINISHPAGE_RUN "$INSTDIR\Friends.exe"
!insertmacro MUI_PAGE_FINISH
!insertmacro MUI_UNPAGE_CONFIRM
!insertmacro MUI_UNPAGE_INSTFILES
!insertmacro MUI_LANGUAGE "Polish"
Function .onInit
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
 IfFileExists "$INSTDIR\Friends-Plugin.sma" collision
 IfFileExists "$INSTDIR\Friends-GPL.txt" collision
 IfFileExists "$INSTDIR\Uninstall-Friends.exe" collision install
 collision:
 MessageBox MB_ICONSTOP|MB_OK "W tym folderze są pliki o tej samej nazwie. Wybierz pusty katalog." /SD IDOK
 Abort
 install:
 SetOutPath "$INSTDIR"
 File "../dist/Friends.exe"
 File /oname=Friends-License.txt "../LICENSE"
 File /oname=Friends-Plugin.sma "../plugins/friends.sma"
 File /oname=Friends-GPL.txt "../plugins/COPYING"
 WriteUninstaller "$INSTDIR\Uninstall-Friends.exe"
 CreateShortcut "$DESKTOP\${APP}.lnk" "$INSTDIR\Friends.exe"
 CreateShortcut "$SMPROGRAMS\${APP}.lnk" "$INSTDIR\Friends.exe"
 WriteRegStr HKCU "${KEY}" "DisplayName" "${APP}"
 WriteRegStr HKCU "${KEY}" "DisplayVersion" "0.2.0-rc.2"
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
 Delete "$INSTDIR\Friends-Plugin.sma"
 Delete "$INSTDIR\Friends-GPL.txt"
 Delete "$INSTDIR\Uninstall-Friends.exe"
 DeleteRegKey HKCU "${KEY}"
 RMDir "$INSTDIR"
SectionEnd
