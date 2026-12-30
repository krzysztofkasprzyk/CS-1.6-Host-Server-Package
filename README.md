# CS 1.6 Friends Launcher

**Prywatny mecz Counter-Strike 1.6 na komputerze jednego z graczy.** Host uruchamia serwer HLDS, wybiera mapę i wysyła zaproszenie. Reszta grupy dołącza przez Steam. Przy kolejnym spotkaniu hostem może być ktoś inny.

**Wydanie testowe · v0.2.0-rc.3 · Windows 10/11 x64 · interfejs polski**

> RC3 usuwa niezgodne wywołanie String.Split wykryte w RC2 na Windows. [Budowa i instalacja na Windows Server przeszły](https://github.com/krzysztofkasprzyk/CS-1.6-Host-Server-Package/actions/runs/52768557720). [Próba z HLDS](TEST_REPORT.md) nie potwierdziła gotowości serwera. Czekamy na test na komputerze gracza. Instalator nie jest podpisany.

[Instrukcja gracza i hosta](README_PL.md) · [Test na Windows](docs/TEST-WINDOWS.txt) · [Rozwiązywanie problemów](TROUBLESHOOTING.md) · [Historia wydań](CHANGELOG.md)

![Ekran główny launchera pod Mono](docs/Start.png)

## Pierwszy mecz

1. Wybierz instalator **CS16-Friends-Setup-v0.2.0-rc.3.exe**. Host wybiera instalację pełną, pozostali mogą wybrać opcję Gracz. Każdy potrzebuje konta Steam z licencją CS 1.6.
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
| v0.2.0-rc.3 | Kompilacja względem bibliotek referencyjnych Microsoft i kontrola zgodności gotowego EXE |

Tagi wskazują konkretne wersje źródeł. Numer rc oznacza kandydata do wydania. Nie zmieniamy historycznych tagów po wykryciu błędu.

[Budowanie i CI](CONTRIBUTING.md) · [Wyniki testów](TEST_REPORT.md) · [Zgodność](COMPATIBILITY.md) · [Zależności](DEPENDENCIES.md) · [Bezpieczeństwo](SECURITY.md)

Kod launchera jest objęty [licencją MIT](LICENSE), plugin Pawn [GPL-3.0-or-later](plugins/COPYING). Projekt społecznościowy. Repozytorium nie zawiera klienta gry, plików Valve ani danych graczy.
