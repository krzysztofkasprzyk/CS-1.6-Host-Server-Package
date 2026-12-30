# CS 1.6 Friends Launcher

Host uruchamia HLDS na swoim komputerze, wybiera mapę i wysyła zaproszenie. Każdy może zostać hostem.

**Wydanie testowe · v0.2.0-rc.6 · Windows 10/11 x64 · interfejs polski**

> **Masz własną kopię?** Zainstaluj z zaufanego źródła i wybierz **Ustawienia → Wskaż folder** lub wybierz **Wskaż plik EXE** i podaj hl.exe albo cstrike.exe. Launcher poprosi o zgodę przed uruchomieniem lokalnego pliku. Zgodność z HLDS zależy od wersji i autoryzacji. Instalator jest niepodpisany.

[Instrukcja gracza i hosta](README_PL.md) · [Test na Windows](docs/TEST-WINDOWS.txt) · [Rozwiązywanie problemów](TROUBLESHOOTING.md) · [Historia wydań](CHANGELOG.md)

![Ekran główny launchera pod Mono](docs/Start.png)

## Pierwszy mecz

1. Uruchom **CS16-Friends-Setup-v0.2.0-rc.6.exe**. Po wykryciu gry wybierz **Uruchom grę**. Instalację Steam możesz wybrać przy braku gry.
2. W LAN pomiń VPN. Przez Internet dołączcie do jednej prywatnej sieci Radmin VPN. Aktualizację i instalację sterownika zatwierdza użytkownik.
3. Host wybiera **Classic → de_dust2 → Uruchom serwer**. Po pojawieniu się pingu kopiuje zaproszenie z adresem właściwej karty sieciowej.
4. Drugi gracz wybiera **Graj ze znajomymi → Wklej zaproszenie → Test połączenia → Połącz**. Zaproszenie zawiera hasło. Przekazuj je tylko prywatnie.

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
| v0.2.0-rc.6 | Kontrola startu HLDS, pomocniczego portu Steam i naprawa z panelu hosta |
| v0.2.0-rc.5 | Wybór konkretnego EXE, obserwacja okna gry, poprawka obciętych opisów |
| v0.2.0-rc.4 | Lokalne kopie gry, zgoda na Steam, nowy interfejs i opcja LAN |

Tagi wskazują konkretne wersje źródeł. Numer rc oznacza kandydata do wydania. Nie zmieniamy historycznych tagów po wykryciu błędu.

[Budowanie i CI](CONTRIBUTING.md) · [Wyniki testów](TEST_REPORT.md) · [Zgodność](COMPATIBILITY.md) · [Zależności](DEPENDENCIES.md) · [Bezpieczeństwo](SECURITY.md)

Kod launchera jest objęty [licencją MIT](LICENSE), plugin Pawn [GPL-3.0-or-later](plugins/COPYING). Projekt społecznościowy. Repozytorium nie zawiera klienta gry, plików Valve ani danych graczy.
