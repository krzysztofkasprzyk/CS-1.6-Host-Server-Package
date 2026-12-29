# Weryfikacja 0.1.0

## Wykonano na Linux / Mono 6.12 / Xvfb

20 kontroli w tests/Tests.cs. Symulacja braku Steam i serwera, niekompletna gra, dodatkowa biblioteka w fikcyjnym VDF i ścieżka z polskimi znakami, profil i kopia, odrzucanie niepoprawnych wartości, brak hasła w eksporcie, błędna suma, zajęty lokalny port, rzeczywiste datagramy UDP z symulowanym A2S challenge, uszkodzony pakiet i otwarcie ośmiu widoków. Kompilacja C# i NSIS, oględziny kreatora, pobranie ZIP SteamCMD z Valve, kontrola PDF i archiwum. Bez wykonania Windows EXE instalatora.

## Do wykonania na Windows 10 i 11 x64

| Scenariusz | Warunek zaliczenia |
|---|---|
| Czyste konto standardowe bez Pythona i Steam, DPI 100/150/200%, mały ekran | Instalacja per-user bez UAC, dostępne przewijanie, kreator odsyła do Steam |
| Steam z CS na innym dysku, ścieżki z ą i spacjami | wykrycie, ręczne sprawdzenie, uruchomienie App 10 |
| Uszkodzenie profilu i brakujące pliki gry | komunikat, import .bak, weryfikacja Steam |
| Brak sieci i przerwanie SteamCMD | ponowienie dociąga HLDS i uruchamia mapę, zachowane ustawienia klienta |
| Zajęte 27015, wiele kart | ostrzeżenie, zmiana na 27016, zaproszenie z wybraną kartą |
| Dwa komputery z osobnymi licencjami | A uruchamia HLDS i gra, B widzi ping, złe hasło odrzucone, poprawne pozwala ukończyć rundę |
| LAN, VPN za CGNAT, hotspot | powtórzyć test dwóch graczy, odnotować ping, sprawdzić zaporę i działanie po zmianie IP |
| Administracja | status, kick, ban, restart rundy, zmiana mapy, restart w nowym trybie, automatyczny restart po awarii |
| Zmiana hosta | B importuje profil i hostuje, A dołącza nowym zaproszeniem |
| Aktualizacja, usunięcie | skróty i wpis deinstalacji poprawne, Steam i dane poza folderem aplikacji bez zmian |

Workflow Windows przygotowany, bez uruchomienia. Nie potwierdzono sesji Steam, działania konsoli Win32, pobierania App 90 ani zgodności silnika GoldSrc ze ścieżkami Unicode.
