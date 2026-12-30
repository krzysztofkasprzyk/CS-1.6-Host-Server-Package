# Rozwój

Windows PowerShell z katalogu repozytorium. Zainstaluj NSIS 3 w standardowym katalogu, .NET Framework 4.8 i Python 3.12 do pakowania.

```powershell
python -m pip install reportlab==4.4.9 ruff
ruff check scripts
./scripts/build.ps1
python scripts/package.py
```

Jenkins na agencie Windows może wykonać te same polecenia i archiwizować dist/*.zip oraz dist/*.sha256. Workflow GitHub Actions wykonuje kompilację z ostrzeżeniami jako błędami, testy, instalację i odinstalowanie w trybie cichym oraz pakowanie. Tag v* przygotowuje szkic wydania. Zmień wersje w App.cs, installer i package.py przed nowym tagiem.

Linux do testów wymaga Mono 6, WinForms, libgdiplus, NSIS, Xvfb, DejaVu Sans. W Debianie użyj `MONO_PATH=/usr/lib/mono/4.5 xvfb-run -a bash scripts/build.sh`, potem uruchom pakowanie. Brak podpisu cyfrowego. Nie publikuj bez macierzy testów.

## Publikacja prywatna

Po rozpakowaniu archiwum źródeł z bundle, z konta mającego prawo tworzenia repozytoriów:

```sh
git clone cs16-friends-launcher.bundle cs16-friends-launcher
cd cs16-friends-launcher
git remote remove origin
gh auth login
gh repo create cs16-friends-launcher --private --source=. --remote=origin --push
git push origin --tags
```

W oryginalnym lokalnym repozytorium bez zdalnego origin pomiń pierwsze trzy polecenia. Sprawdź prywatność i stan Actions przed dystrybucją. Nie dodawaj folderów danych do Git.

RC2 zawiera tests/WindowsSmoke.cs. Po publikacji prywatnej uruchom ręcznie workflow Windows MVP z opcją hlds. Tylko ten przebieg pobiera App 90 oraz testuje lokalny proces. Instalacja odbywa się w nowym katalogu tymczasowym. Raporty trafiają do artefaktu hlds-report. WindowsSmoke.exe jest narzędziem CI. W paczce graczy ten sam test uruchamia się przez Diagnostykę po zainstalowaniu serwera. W CI brak klienta Steam i drugiego gracza nie blokuje sprawdzenia HLDS.
