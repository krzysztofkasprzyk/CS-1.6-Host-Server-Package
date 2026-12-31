# RC9 • kandydat do testów

- [Windows Server 2025, aa76aef](https://github.com/krzysztofkasprzyk/CS-1.6-Host-Server-Package/actions/runs/52967375014) • 127 PASS. Dodatkowo cicha instalacja, ponowna instalacja i usunięcie, przeniesienie ZIP i instalacja z porównaniem pliku portable przeszły. Test gry był w tym przebiegu wyłączony.
- Linux/Mono • 136 PASS, przegląd ekranów pod Xvfb, NSIS, porównanie wypakowanego Friends.exe i kontrola 19 plików po przeniesieniu ZIP. Dysk zawiera tę kompilację. Osobna kompilacja Windows ma inne bajty i 18 plików ze względu na inny font PDF. Zestawy testowe częściowo się pokrywają.
- [Próba rzeczywista, b86ab8e](https://github.com/krzysztofkasprzyk/CS-1.6-Host-Server-Package/actions/runs/52966185053) • 17 PASS, 1 FAIL, 5 BLOCKED. SteamCMD, App 90 i kopia izolowana przeszły. HLDS nasłuchiwał na UDP 27025 bez potwierdzonego A2S_INFO. Test izolowany używa tylko pętli lokalnej. Dodatkowa ścieżka przez kartę sieciową w zwykłej sesji nie została potwierdzona na rzeczywistym serwerze.
- Do wykonania na Windows 10/11 • kreator interaktywny, skalowanie, własny klient, uwierzytelnienie, dwie osoby w LAN i VPN, restart, zmiana map, pluginy podczas gry oraz dźwięk. [Procedura](docs/TEST-WINDOWS.txt).

# RC8

[Windows Server 2025](https://github.com/krzysztofkasprzyk/CS-1.6-Host-Server-Package/actions/runs/52963633501) • 121 PASS oraz instalacja, ponowna instalacja i usuwanie PASS. Odtworzono blokadę testowego pliku mapy przez FileShare.None. Zweryfikowano wskazanie blokady i sukces kolejnego kopiowania po zamknięciu pliku. Linux/Mono • 131 PASS. Instalator na Dysku powstał w Mono, porównano wypakowany EXE z produktem kompilacji.

Testowano dane przykładowe. Oryginalny IOException bez szczegółów nie identyfikuje blokady. Nie potwierdzono ponownie uruchomienia HLDS ani sesji dwóch klientów.

# RC7

[Windows Server 2025](https://github.com/krzysztofkasprzyk/CS-1.6-Host-Server-Package/actions/runs/52959516460) • 116 PASS oraz instalacja, ponowna instalacja i usuwanie PASS. Sprawdzono okno oddzielnego programu testowego o nazwie hl.exe w instalacji tymczasowej, odrzucenie innego folderu i zamknięcie okna. To nie jest klient gry. Testy poleceń startowych obu klientów nie wykonują poleceń. Sprawdzono obecność Graj u siebie oraz przełączanie i zapamiętywanie menu.

Linux/Mono • 128 PASS z cache. EXE na Dysku powstał w Mono z referencjami Microsoft. Po wypakowaniu porównano Friends.exe z wynikiem budowania. Brak nowej próby rzeczywistego HLDS, połączenia dwóch klientów i weryfikacji minimalizacji konsoli na komputerze gracza.

# RC6

[Windows Server 2025](https://github.com/krzysztofkasprzyk/CS-1.6-Host-Server-Package/actions/runs/52779419039) • 100 PASS, instalacja, ponowna instalacja i usuwanie PASS.

[Próba HLDS na Windows w trakcie prac](https://github.com/krzysztofkasprzyk/CS-1.6-Host-Server-Package/actions/runs/52778570589) • 9 PASS, 1 FAIL, 5 BLOCKED w raporcie serwera. SteamCMD zainstalował App 90. Classic nie odpowiedział na A2S_INFO przez 45 s pomimo nasłuchu UDP. Nie znaleziono komunikatu Unable to initialize Steam w qconsole.log. Próba diagnostyczna na kopii lokalnej z LAN, bez -nomaster. W wydaniu przywrócono -nomaster również dla testu i dodano wybór -sport. Pełny test wydania na komputerze gracza pozostaje wymagany.

114 PASS w Mono z cache. Testy obejmują zmianę zajętego portu pomocniczego i wykrycie brakującego lub uciętego steamclient.dll. Sprawdzenie nagłówków PE nie zastępuje walidacji przez SteamCMD. EXE na Dysku zbudowano lokalnie z referencjami .NET Framework i porównano po wypakowaniu z instalatora.

# RC5

[Windows Server 2025](https://github.com/krzysztofkasprzyk/CS-1.6-Host-Server-Package/actions/runs/52777316998) 94 PASS, instalacja, ponowna instalacja i usuwanie PASS. Mono 108 PASS z cache. Test kontrolowanego procesu z kodem 7, symulacja limitu czasu i wybór spośród dwóch plików PE. Kontrola wysokości pól i osobny podgląd w Mono z wymuszonym powiększeniem. Rzeczywisty klient, jego okno, Windows 10/11 przy wysokim DPI i połączenie z grą wymagają testów. Instalator na Dysku skompilowano w Mono i porównano jego zawartość z wynikiem kompilacji.


# RC4

[Windows Server 2025 • RC4](https://github.com/krzysztofkasprzyk/CS-1.6-Host-Server-Package/actions/runs/52774698807) • 88 kontroli PASS, cicha instalacja, porównanie pliku, ponowna instalacja i usuwanie PASS. Bez dodatkowych testów zależnych od cache. Instalator na Dysku powstał w Linux/Mono z tego samego kodu i przeszedł porównanie wypakowanego pliku. Próba na Windows 10/11 nadal potrzebna.

102 kontrole Linux/Mono z cache. Testy lokalnej gry używają plików PE testera, sprawdzają wykrywanie i argumenty bez uruchamiania klienta. Zrzuty GUI z Mono. [Próba rzeczywistego HLDS przed RC4](https://github.com/krzysztofkasprzyk/CS-1.6-Host-Server-Package/actions/runs/52773219336) zakończyła się timeoutem UDP. Start rundy w logu gracza nie potwierdza połączenia. Potrzebny test gry, LAN i dwóch klientów.

# RC3 • wyniki GitHub Actions

[Windows Server 2025, kompilacja i instalacja](https://github.com/krzysztofkasprzyk/CS-1.6-Host-Server-Package/actions/runs/52768557720) • sukces. Natywna kompilacja z main, 79 kontroli bez opcjonalnego cache, cicha instalacja, porównanie pliku, ponowna instalacja i deinstalacja. Na Dysku znajduje się osobny build RC3 z Linuksa skompilowany wobec referencji Microsoft. Wciąż potrzebna jest próba tego konkretnego instalatora na komputerze gracza.

[Test z prawdziwym HLDS](https://github.com/krzysztofkasprzyk/CS-1.6-Host-Server-Package/actions/runs/52768557168) • niepowodzenie. SteamCMD potwierdził instalację App 90. Kontrola plików serwera, dodatków i kopii przeszła. Nie uzyskano zgodnej odpowiedzi A2S_INFO dla Classic w 45 s. Nie rozstrzygnięto, czy nie przyszła odpowiedź, czy pola różniły się od oczekiwanych. Kolejne uruchomienia zgłosiły zajęty port. Przy sprzątaniu dostęp do crashhandler.dll był zablokowany. Raport odnotował też oczekiwany brak klienta na runnerze. Brak potwierdzenia załadowania pluginu i gry dwóch osób.

Do pierwszej próby wybierz zwykły Start → Uruchom własny serwer, Classic, de_dust2. Nie powtarzaj w pętli pełnego testu. Jeśli nie ma pingu, zapisz komunikat, widok konsoli bez haseł i liczbę procesów hlds.exe po zatrzymaniu.

# RC3 • zgodność .NET Framework

Zgłoszenie z Windows potwierdziło błąd uruchamiania RC2. W metadanych EXE wskazano String.Split(char, StringSplitOptions), niedostępne w .NET Framework. Test scripts/check-api.sh odrzucił RC2 i zaakceptował plik Friends.exe wypakowany z NSIS RC3. Kompilacja przeciwko Microsoft.NETFramework.ReferenceAssemblies.net45 1.0.3 wykryła również problem IDisposable w starszym API certyfikatów. Po poprawce 93 kontrole pod Mono przeszły. Natywny test RC3 czeka na wynik. Poniżej historyczny raport RC2.

# RC2 • raport testów

Jednostką jest kontrola automatyczna albo nazwany scenariusz systemowy. Nie sumujemy przebiegów pośrednich. 93 PASS, 1 FAIL, 12 BLOCKED, 6 NOT RUN. Łącznie 112 pozycji, 94 wykonane. Natywny Windows 0. Wyniki lokalne w docs/rc2-checks.txt.

## PASS

93 kontrole w tests/Tests.cs pod Mono 6.12, Xvfb 1366×768, Linux x86_64. Obejmują bazowe 44 z RC1 i dodatkowe 49. Wymagają FRIENDS_CACHE z trzema ZIP i FRIENDS_VENDOR z dwoma instalatorami oraz steamcmd.zip. Bez tych zmiennych testy zależne od cache są pomijane. Symulacja UDP A2S_INFO używa gniazd loopback, serwer odpowiada przygotowanymi pakietami. Syntetyczne próbki BSP i WAV służą kontroli walidatora. Naprawę AMXX wykonano na prawdziwych wypakowanych plikach bez ładowania DLL. Testy raportu potwierdzają FAIL i BLOCKED przy brakach, nie działanie gry.

Dodatkowe kontrole wydania poza licznikiem obejmują kompilację C# i Pawn, NSIS, actionlint, Ruff, sumy SHA-256 i porównanie plików. Zrzuty GUI z Xvfb obejmują Start, Ustawienia, Tryby gry oraz Muzykę. Przetestowano nawigację 12 ekranów i wybrane przyciski. Instalatory producentów sprawdzono osslsigncode z pominięciem niedostępnego sprawdzenia CRL. Pełna kontrola podpisu przez WinVerifyTrust w aplikacji wymaga Windows.

## FAIL

F01. Prawdziwy SteamCMD Linux w QEMU i386 pobrał aktualizacje, po czym dwukrotnie przerwał pracę przy inicjalizacji Steam API. Nie pobrano katalogu HLDS. Nie jest to wynik testu Windows.

## BLOCKED

1. Czysty Windows 10 x64, instalacja bez Pythona i konta administratora.
2. Czysty Windows 11 x64 i katalog na innym dysku.
3. Aktualizacja z 0.1.0, RC1, naprawa i deinstalacja.
4. Instalacja Steam, podpis i licencja App 10.
5. Sterownik i usługa Radmin VPN z UAC.
6. Windows SteamCMD i App 90.
7. Rzeczywiste HLDS, A2S_INFO, A2S_PLAYER, hasło i limit.
8. Zmiana mapy, restart rundy, restart i zamknięcie HLDS.
9. Ładowanie Metamod, AMXX i Friends, zmiana trybu i powrót do Classic.
10. Prawdziwy klient na hoście.
11. Drugi niezależny klient LAN.
12. Drugi komputer przez VPN i CGNAT.

## NOT RUN

1. Długotrwałe obciążenie i pomiar wycieków.
2. Zmiany Wi-Fi, uśpienie, odłączenie VPN w meczu.
3. Windows DPI 125%, 150% i 200%.
4. Pełny dysk i reset zasilania w trakcie aktualizacji.
5. Równoległe instalatory, wieloklik, zamknięcie podczas pobierania w Windows.
6. Pełny mecz dziesięcioosobowy, efekty, wszystkie ograniczenia broni i zmiana hosta.

## Test lokalny

Po instalacji HLDS zatrzymaj zwykły serwer. W Diagnostyce kliknij Uruchom pełny test systemu. Test wymaga miejsca na drugą kopię HLDS i korzysta z portu lokalnego. Sprawdza pliki, odpowiedź, mapę, listę graczy, znacznik inicjalizacji własnego pluginu przy zainstalowanych dodatkach i powrót do Classic. HTML i JSON trafiają do %LOCALAPPDATA%\\Friends16. Test nie symuluje logowania i nie potwierdza połączenia z Internetu. Brak opcjonalnych komponentów może dać FAIL dla danego składnika bez blokowania gry Classic.
