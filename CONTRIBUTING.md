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

## Repozytorium i wersje

Repozytorium projektu jest pod adresem https://github.com/krzysztofkasprzyk/CS-1.6-Host-Server-Package. Podstawowa gałąź to main. Aby odtworzyć pełną historię offline z paczki źródłowej, użyj `git clone cs16-friends-launcher.bundle cs16-friends-launcher`. Przed wypchnięciem zmian ustaw właściwy origin zamiast ścieżki do pliku bundle.

Tagi v0.1.0, v0.2.0-rc.1 i v0.2.0-rc.2 są historyczne. RC3 poprawia uruchamianie klienta Windows. Nie przesuwaj istniejących tagów. Przed kolejnym wydaniem sprawdź wersję w App.cs, installer i package.py. Wersja pluginu zmienia się niezależnie od wersji aplikacji.

RC2 zawiera tests/WindowsSmoke.cs. Po publikacji prywatnej uruchom ręcznie workflow Windows MVP z opcją hlds. Tylko ten przebieg pobiera App 90 oraz testuje lokalny proces. Instalacja odbywa się w nowym katalogu tymczasowym. Raporty trafiają do artefaktu hlds-report. WindowsSmoke.exe jest narzędziem CI. W paczce graczy ten sam test uruchamia się przez Diagnostykę po zainstalowaniu serwera. W CI brak klienta Steam i drugiego gracza nie blokuje sprawdzenia HLDS.

Wydanie RC3 na Linux wymaga również curl, unzip, mono-utils (monodis) i System.ServiceProcess. scripts/framework.sh pobiera do lokalnego cache pakiet referencyjny Microsoft i sprawdza jego SHA-256. Kompilator otrzymuje jawne referencje z -nostdlib. scripts/check-api.sh sprawdza wynikowe wywołania String.Split. Windows korzysta z kompilatora Framework. Nie buduj paczki dystrybucyjnej bez sprawdzenia gotowego pliku EXE.
