# Audyt v0.1.0 → 0.2.0-rc.1

Punktem odniesienia jest 7f6c084. Porównano wszystkie pliki śledzone ze źródłowym ZIP w shared/downloads, referencje bundle, sumy paczki gracza i bajty Friends.exe wyciągnięte przez 7-Zip z NSIS, portable oraz dist. Zgodne. git fsck i 20 testów bazowych Mono przeszły. Nie znaleziono TODO ani atrap przycisków. Testy używają sztucznej biblioteki i odpowiedzi UDP. Nie potwierdzają działania Valve na Windows.

| Waga | Usterka lub ryzyko w 0.1.0 | Postępowanie |
|---|---|---|
| P0 | Przerwanie rozpakowania SteamCMD mogło pozostawić uszkodzony EXE, którego obecność blokowała naprawę | ekstrakcja do pliku tymczasowego, kontrola PE, wymiana po sukcesie |
| P0 | Brak weryfikacji serwera Steam i poleceń konsoli w Windows | blokada wydania stabilnego do testu dwóch klientów |
| P1 | Start procesu wystarczał do zaproszenia i gry lokalnej. Restart zatrzymywał mecz przed walidacją mapy | sprawdzenie A2S i zasobów, osobne stany procesu i sieci |
| P1 | Ścieżka ręczna mogła wskazywać inną grę niż uruchamiana przez Steam | kontrola rejestracji przed startem, ścieżka aktywacji klucza |
| P1 | Mapy BSP sprawdzane tylko po nazwie. Brak kontroli zasobów i archiwów | nagłówek GoldSrc, RES, walidacja ścieżek i limitów |
| P1 | Odczyt starego profilu bez rygorystycznej walidacji. Brak kontroli miejsca i zapisu | walidacja i migracja, test katalogu |
| P1 | Instalator wymagał systemowego .NET bez sprawdzenia. Brak obsługi porzuconego mutexu | kontrola instalatora i odzyskanie blokady |
| P2 | 5v5 i Casual były tylko zestawami cvar. Brak pluginów i audio mimo folderu Custom-Sounds | jawny tryb eksperymentalny i osobna instalacja |
| P2 | Diagnostyka używała ogólnego komunikatu SocketException. Hasło mogło pozostać po zmianie adresu | błędy UDP, czyszczenie hasła |
| P3 | Stałe napisy wersji i instrukcje dla starych ekranów | przebudowa instrukcji i kontrola paczki |

Ocena przycisków bazuje na przeglądzie handlerów, nawigacji i wybranych interakcjach. Testy instalacji, kont, gry i poleceń serwera pozostają otwarte. Zakres w TEST_REPORT.md.
