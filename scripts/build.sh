set -eu
mkdir -p dist
source scripts/framework.sh
compile(){ mono "$MONO_PATH/mcs.exe" -noconfig -nostdlib "${refs[@]}" -resource:docs/Game.png,Game.png -resource:docs/Join.png,Join.png -resource:docs/Host.png,Host.png -resource:docs/Vpn.png,Vpn.png -resource:docs/Tryby-gry.png,Modes.png -resource:docs/Muzyka-i-efekty.png,Music.png -resource:docs/Diagnostyka.png,Diagnostics.png -resource:assets/dusk.png,dusk.png -resource:dependencies.tsv,dependencies.tsv -warnaserror -langversion:5 src/*.cs "$@"; }
compile -resource:plugins/friends.amxx,friends.amxx -target:winexe -win32manifest:installer/app.manifest -out:dist/Friends.exe
bash scripts/check-api.sh dist/Friends.exe
if test -f tests/Tests.cs; then
 compile -resource:plugins/friends.amxx,friends.amxx -main:WindowsSmoke tests/WindowsSmoke.cs -out:dist/WindowsSmoke.exe
 compile -resource:plugins/friends.amxx,friends.amxx -main:Tests tests/Tests.cs -out:dist/Tests.exe
 mono dist/Tests.exe
fi
if test -f installer/setup.nsi; then makensis -V2 installer/setup.nsi; fi
