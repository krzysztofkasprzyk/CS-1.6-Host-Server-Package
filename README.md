# CS 1.6 Friends Launcher

Host uruchamia HLDS na swoim komputerze, wybiera mapę i wysyła zaproszenie. Każdy może zostać hostem.

**Wydanie testowe · v0.2.0-rc.9 · Windows 10/11 x64 · interfejs polski**

> **Masz własną kopię?** Zainstaluj z zaufanego źródła i wybierz **Moja gra → Wskaż folder** lub wybierz **Wskaż plik EXE** i podaj hl.exe albo cstrike.exe. Launcher poprosi o zgodę przed uruchomieniem lokalnego pliku. Zgodność z HLDS zależy od wersji i autoryzacji. Instalator jest niepodpisany.

[Instrukcja gracza i hosta](README_PL.md) · [Test na Windows](docs/TEST-WINDOWS.txt) · [Rozwiązywanie problemów](TROUBLESHOOTING.md) · [Historia wydań](CHANGELOG.md)

![Ekran główny launchera pod Mono](docs/Start.png)

## Pierwszy mecz

Rozpakuj cały ZIP. **F1** otwiera osiem tematów ze zdjęciami interfejsu. [Instrukcja](docs/Guide.png) · [Dołączanie](docs/Join.png) · [Moja gra](docs/Game.png)

**Status RC9** • Instalacja przeszła test Windows Server. Rzeczywisty HLDS w próbie CI nie odpowiedział na A2S_INFO. Brakuje potwierdzenia meczu dwóch osób. [Wyniki](TEST_REPORT.md) · [SHA-256 paczki gracza](docs/players-rc9.sha256)

1. Uruchom **START.exe**. Po wykryciu gry wybierz **Uruchom grę**. Instalację Steam możesz wybrać przy braku gry.
2. W LAN pomiń VPN. Przez Internet dołączcie do jednej prywatnej sieci Radmin VPN. Aktualizację i instalację sterownika zatwierdza użytkownik.
3. Host wybiera **Start → Graj u siebie**. Po uruchomieniu gry wraca do launchera przez Alt+Tab i wybiera **Mój serwer → Kopiuj zaproszenie**. Sprawdź najpierw, czy wybrana jest wspólna sieć.
4. Drugi gracz wybiera **Graj ze znajomymi → Wklej zaproszenie → Połącz**. Zaproszenie zawiera hasło. Przekazuj je tylko prywatnie.

W **Diagnostyce** zaznacz **Pokaż opcje zaawansowane**, aby przywrócić 12 zakładek. Launcher zapamięta wybór. [Panel hosta](docs/Host.png) · [Przełącznik widoku](docs/Diagnostyka.png)

## Co zawiera projekt

| Obszar | Zakres |
|---|---|
| Gra i serwer | Wykrywanie bibliotek Steam, SteamCMD, App 90, profile JSON, import BSP i ZIP |
| Sieć | Zaproszenia, historia serwerów, zapytania UDP A2S_INFO i A2S_PLAYER |
| Diagnostyka | Test lokalny na kopii katalogu serwera, raporty HTML i JSON |
| Eksperymentalne | Metamod-R, AMX Mod X, tryby broni i efekty WAV przypisane do zdarzeń |

<details>
<summary>Konfiguracja serwera i dźwięków</summary>

![Ustawienia rozgrywki](docs/Tryby-gry.png)
![Efekty WAV](docs/Muzyka-i-efekty.png)
</details>

## Wersje i rozwój

| Tag Git | Najważniejsza zmiana |
|---|---|
| v0.1.0 | Pierwszy instalator i podstawowy cykl hostowania |
| v0.2.0-rc.1 | Profile, walidacja map, eksperymentalny plugin i dźwięki |
| v0.2.0-rc.2 | Instalacja zależności, panel VPN i diagnostyka. Znany błąd uruchamiania na Windows |
| v0.2.0-rc.3 | Kontrola zgodności EXE z .NET Framework |
| v0.2.0-rc.9 | Kreator, test dwóch komputerów, instrukcja F1 i kontrola ZIP |
| v0.2.0-rc.8 | Diagnostyka błędów kopii testowej HLDS |
| v0.2.0-rc.7 | Pięć ekranów, Graj u siebie i opcje zaawansowane w Diagnostyce |
| v0.2.0-rc.6 | Kontrola startu HLDS, pomocniczego portu Steam i naprawa z panelu hosta |
| v0.2.0-rc.5 | Wybór konkretnego EXE, obserwacja okna gry, poprawka obciętych opisów |
| v0.2.0-rc.4 | Lokalne kopie gry, zgoda na Steam, nowy interfejs i opcja LAN |

Tagi wskazują konkretne wersje źródeł. Numer rc oznacza kandydata do wydania. Nie zmieniamy historycznych tagów po wykryciu błędu.

[Budowanie i CI](CONTRIBUTING.md) · [Wyniki testów](TEST_REPORT.md) · [Zgodność](COMPATIBILITY.md) · [Zależności](DEPENDENCIES.md) · [Bezpieczeństwo](SECURITY.md)

Kod launchera jest objęty [licencją MIT](LICENSE), plugin Pawn [GPL-3.0-or-later](plugins/COPYING). Projekt społecznościowy. Repozytorium nie zawiera klienta gry, plików Valve ani danych graczy.
