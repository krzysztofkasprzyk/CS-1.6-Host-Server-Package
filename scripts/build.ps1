$ErrorActionPreference = 'Stop'
Set-Location "$PSScriptRoot\.."
New-Item -ItemType Directory dist -Force | Out-Null
$csc = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
$flags = @('/resource:docs/Game.png,Game.png','/resource:docs/Join.png,Join.png','/resource:docs/Host.png,Host.png','/resource:docs/Vpn.png,Vpn.png','/resource:docs/Tryby-gry.png,Modes.png','/resource:docs/Muzyka-i-efekty.png,Music.png','/resource:docs/Diagnostyka.png,Diagnostics.png','/resource:assets/dusk.png,dusk.png','/r:System.ServiceProcess.dll','/resource:dependencies.tsv,dependencies.tsv','/resource:plugins/friends.amxx,friends.amxx','/nologo','/warnaserror','/codepage:65001','/r:System.Drawing.dll','/r:System.Windows.Forms.dll','/r:System.Web.Extensions.dll','/r:System.IO.Compression.dll','/r:System.IO.Compression.FileSystem.dll')
& $csc @flags /target:winexe /win32manifest:installer/app.manifest /out:dist/Friends.exe 'src\*.cs'
if ($LASTEXITCODE) {throw 'Build failed'}
& $csc @flags /main:Tests /out:dist/Tests.exe 'src\*.cs' 'tests\*.cs'
if ($LASTEXITCODE) {throw 'Tests did not compile'}
& .\dist\Tests.exe
if ($LASTEXITCODE) {throw 'Tests failed'}
& "${env:ProgramFiles(x86)}\NSIS\makensis.exe" /INPUTCHARSET UTF8 installer\setup.nsi
if ($LASTEXITCODE) {throw 'NSIS failed'}
& $csc @flags /target:winexe /main:WindowsSmoke /out:dist/WindowsSmoke.exe 'src\*.cs' 'tests\WindowsSmoke.cs'
if ($LASTEXITCODE) {throw 'Windows smoke runner build failed'}
