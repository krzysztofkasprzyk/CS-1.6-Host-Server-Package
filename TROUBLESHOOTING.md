# RC9 • brak odpowiedzi

Diagnostyka → Test dwóch komputerów. Host wybiera Testuj mój serwer. Jeśli test lokalny nie przejdzie, zatrzymaj poprzednie instancje HLDS i sprawdź raport pełnego testu. Jeśli przejdzie, wyślij prywatnie nowe zaproszenie z adresem właściwej karty. Gość wybiera Testuj zaproszenie. Sprawdź wspólną sieć i regułę przychodzącą UDP dla hlds.exe na wybranym porcie. Nie wyłączaj zapory. Nie publikuj zaproszenia ani logów z hasłem.

# 0.2.0-rc.8

## Kopia izolowana

Pełny test systemu tworzy osobny folder na dysku z danymi launchera. Przy błędzie kopiowania serwer testowy jeszcze nie działał. Zamknij grę, poprzedni HLDS i SteamCMD. Ponów test przez Diagnostyka → Pełny test systemu. Przy braku miejsca zwolnij wskazaną ilość na dysku z danymi Friends16. Nie usuwaj katalogu gry. Przy ponownym błędzie przekaż treść wiersza Kopia izolowana po sprawdzeniu, czy nazwa pliku nie zawiera danych prywatnych.

# 0.2.0-rc.7

Brak przycisku na starcie? Wybierz Moja gra → Wskaż plik EXE. Wejdź w Mój serwer → Graj u siebie. Jeżeli serwer nie odpowiada na test UDP, launcher zapyta o próbę połączenia bezpośrednio z gry. Dostęp do dawnych ekranów przywraca Diagnostyka → Pokaż opcje zaawansowane.

# 0.2.0-rc.6

## HLDS • Unable to initialize Steam

1. Kliknij Przerwij w oknie błędu HLDS. Zamknij grę i poprzednie konsole tego serwera.
2. Wybierz **Hostuj serwer → Napraw pliki HLDS** i poczekaj na weryfikację przez SteamCMD. Zachowaj kopię własnych zmian w plikach Valve.
3. Wybierz Classic i de_dust2. Uruchom sam serwer. Po potwierdzeniu odpowiedzi UDP kliknij Graj u siebie.
4. Gdy problem wraca, zatrzymaj HLDS i wybierz **Diagnostyka → Uruchom pełny test systemu**. Przekaż raport, bez haseł i zaproszeń. Nie pobieraj osobnych DLL. LAN również wymaga bibliotek serwerowych Valve.

Port pomocniczy wybierany jest od 26900 UDP. Nie przekierowuj go na routerze. Wybór -sport oparto na [kodzie porównawczym ReHLDS](https://github.com/rehlds/ReHLDS/blob/master/rehlds/engine/sv_steam3.cpp). Projekt nadal używa HLDS Valve.

# 0.2.0-rc.5

Jeśli gra się nie otwiera, sprawdź, czy działa poza launcherem. W Ustawieniach wybierz Wskaż plik EXE i ten sam plik hl.exe lub cstrike.exe. Uruchom grę bez serwera. Po zamknięciu procesu przed wykryciem okna zapisz kod wyjścia. Po 20 sekundach bez okna sprawdź Menedżer zadań. Nie uruchamiaj drugiej kopii. Programy przekazujące start innemu procesowi mogą zamknąć się pomimo otwarcia gry.

# Co zrobić, gdy gra nie startuje

| Objaw | Rozwiązanie |
|---|---|
| Brak Steam, validation rejected, invalid protocol lub version mismatch | Zaloguj się na konto z grą, wyjdź z wersji beta, zaktualizuj Steam i grę. Host wybiera Stan i naprawa → SteamCMD i HLDS → Weryfikuj przez Valve. |
| Connection timed out, failed after 4 retries, server not responding | Host sprawdza mapę i ping na Start. Gracz wkleja aktualne zaproszenie i wybiera Test połączenia. Wynik UDP potwierdza tylko tę trasę w chwili testu. |
| LAN servers restricted | Uruchom serwer z launchera z sv_lan 0. Upewnij się, że nie działa drugi serwer. |
| Nieprawidłowe hasło, serwer pełny | Poproś o nowe zaproszenie po restarcie. Przy 10 graczach poczekaj na zwolnienie miejsca. |
| Port zajęty | Zatrzymaj poprzedni HLDS albo wybierz 27016 w Trybach gry, zapisz i wyślij nowe zaproszenie. |
| NAT, CGNAT, hotspot, zmiana Wi-Fi, uśpienie | Sprawdź wspólną prywatną sieć Radmin VPN, wróć na ekran hosta i wybierz jej adres. Po zmianie adresu ponów zaproszenie. Zapora powinna dopuścić wyłącznie hlds.exe na jednym porcie UDP od znajomych. |
| Missing map, map differs, missing models, sounds, resource download failed | Host sprawdza BSP i RES. Gracz włącza pobieranie plików serwera w grze. Zachowaj kopię konfliktującej mapy, użyj zgodnej wersji z zaufanego źródła. Nie nadpisuj zasobów Valve. |
| Host_Error lub reliable channel overflow | Zatrzymaj serwer, w Pluginach wybierz Classic bez dodatków, uruchom de_dust2. Włączaj pojedyncze zmiany, skróć listę efektów. |
| Brak dźwięku | WAV PCM 16 bit, maksymalnie 64 MB wejścia. Sprawdź Efekty AMXX, uruchom serwer ponownie i sprawdź wyciszenie /mute oraz pobieranie zasobów. |
| Błąd SHA-256 | Nie używaj zmienionego pliku. Zaktualizuj launcher po sprawdzeniu wersji przez opiekuna projektu. |
| Błąd zapisu | Sprawdź wolne miejsce, prawa użytkownika do %LOCALAPPDATA%\\Friends16 i czy HLDS jest zamknięty. Przywróć profile.json.bak przez Importuj. |

Nie wyłączaj zapory ani antywirusa. Program nie zmienia reguł. Nie wysyłaj logów i folderów z hasłami.
