set -eu
mkdir -p dist
compile(){ mono "$MONO_PATH/mcs.exe" -r:System.ServiceProcess -resource:dependencies.tsv,dependencies.tsv -warnaserror -langversion:5 -r:System.Drawing -r:System.Windows.Forms -r:System.IO.Compression -r:System.IO.Compression.FileSystem -r:System.Web.Extensions src/*.cs "$@"; }
compile -resource:plugins/friends.amxx,friends.amxx -target:winexe -win32manifest:installer/app.manifest -out:dist/Friends.exe
if test -f tests/Tests.cs; then
 compile -resource:plugins/friends.amxx,friends.amxx -main:WindowsSmoke tests/WindowsSmoke.cs -out:dist/WindowsSmoke.exe
 compile -resource:plugins/friends.amxx,friends.amxx -main:Tests tests/Tests.cs -out:dist/Tests.exe
 mono dist/Tests.exe
fi
if test -f installer/setup.nsi; then makensis -V2 installer/setup.nsi; fi
