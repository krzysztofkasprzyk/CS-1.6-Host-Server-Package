1. Wybrano HLDS, C# WinForms, NSIS. GitHub createRepository odmówił, lokalne Git.
2. Moduły profili, Steam, SteamCMD, HLDS i A2S. Do spięcia z GUI i testami.
3–5. GUI skompilowane i wyświetlone (Mono/Xvfb). Steam i HLDS na Windows jeszcze nieprzetestowane.
6. EXE i instalator NSIS zbudowane. 20 kontroli Mono, w tym UDP i nawigacja. Następnie pakowanie i Windows CI.
7. Classic, Competitive 5v5 i Casual jako profile cvar. Import BSP bez dodatkowych zależności.
8. Audio, pluginy i osiągnięcia pozostają w planie ROADMAP.md.
9. Zbudowano wydanie testowe 0.1.0, wygenerowano PDF i ZIP, sprawdzono SHA-256. Workflow Windows przygotowany. GitHub nie przyznał createRepository. Publikacja wg CONTRIBUTING.md.
Następny krok: docs/Tests.md na Windows, w pierwszej kolejności pobranie App 90, logowanie Steam i dwóch graczy w LAN, następnie VPN. Nie wdrażać pluginów przed potwierdzeniem bazowej sesji.
Audyt 0.1.0 zakończony. Punkt startowy 7f6c084 i zgodne archiwa, ryzyka w AUDIT.md.

0.2.0-rc.1 • 44 kontrole lokalne z cache, 4 zrzuty, opcjonalne komponenty z sumami, źródło Pawn, audyt i procedura testów. Pierwszeństwo ma TEST_REPORT.md. Zweryfikować prawdziwe uruchomienie i konsolę HLDS na Windows, potem plugin. Pozostałe prace obejmują pełną diagnostykę zapory, cofanie aktualizacji HLDS, FastDL, katalog map z licencjami, dodatkowe formaty dźwięku i statystyki. GitHub nadal nie pozwala utworzyć repozytorium.

RC2 • zachowano tag i zweryfikowano trzy sumy RC1. Brak runnera Windows i odmowa createRepository. Rzeczywisty SteamCMD Linux 1797911874 po aktualizacji dwukrotnie przerwał pracę w QEMU i386 podczas Loading Steam API. Manifest, kontrola podpisów instalatorów i odzyskanie addons-pending wprowadzone.
RC2 • 88 kontroli Mono/Xvfb z cache. Dodano kreator ról, tryb --system-test, raporty i izolowaną kopię HLDS oraz znacznik inicjalizacji pluginu. Sprawdzono cztery zrzuty GUI przy 1366×768.
RC2 • 93 PASS z cache oraz 1 FAIL SteamCMD Linux, 12 BLOCKED, 6 NOT RUN. Następny krok to workflow Windows MVP z opcją hlds i test dwóch kont. Szczegóły w TEST_REPORT.md oraz BUG_REPORT.md. Nie promować do stabilnej.
RC3 • błąd startowy zgłoszony na Windows dla RC2, usunięto odwołanie w EXE. Test negatywny RC2 i pozytywny RC3, 93 kontrole Mono. Następne kroki w docs/TEST-WINDOWS.txt. Użytkownik wskazał repozytorium CS-1.6-Host-Server-Package. Zdalny origin ustawiony.
GitHub • wypchnięto historię i tagi do wskazanego repozytorium po zgodzie na publikację. Pierwszy Windows Runner zaliczył 79 kontroli, NSIS nie rozpoznał ścieżki z ukośnikiem. Poprawiono ścieżki instalatora.
Windows Server 2025 • 79 kontroli, budowa, instalacja, ponowna instalacja i usunięcie zakończone sukcesem (52767979596). SteamCMD pobrał App 90, lecz test startu nie potwierdził A2S i zablokowany katalog zasłonił wynik. Dodano raport na stdout, ponowienie sprzątania i śledzenie procesu wyłącznie w kopii testowej.
Windows 52768557168 • App 90 i kontrola plików poprawne, Classic bez zgodnej odpowiedzi w 45 s. Kolejne starty zgłosiły zajęty port, crashhandler.dll zablokowany przy sprzątaniu. Kolejny krok: obserwacja zwykłego uruchomienia Classic u gracza oraz rozdzielenie diagnozy A2S i własności procesu potomnego.

## RC4 — lokalny klient
Wybór gry poza biblioteką Steam, osobna zgoda na instalację Steam, nowy interfejs i opcjonalny LAN. 102 kontrole Mono. Potrzebny test rzeczywistej kopii gry i drugiego klienta.
Pierwszy przebieg Windows ujawnił mieszane separatory w oczekiwanej ścieżce testu. Poprawiono fixture na Path.Combine.

[Windows Server 2025 • RC4](https://github.com/krzysztofkasprzyk/CS-1.6-Host-Server-Package/actions/runs/52774698807) • 88 kontroli PASS, cicha instalacja, porównanie pliku, ponowna instalacja i usuwanie PASS. Bez dodatkowych testów zależnych od cache. Instalator na Dysku powstał w Linux/Mono z tego samego kodu i przeszedł porównanie wypakowanego pliku. Próba na Windows 10/11 nadal potrzebna.

## RC5
Ręczny wybór dokładnego EXE i wykrywanie zakończenia procesu lub braku okna. Wysokość pól wyboru zależna od tekstu i DPI. 108 kontroli z cache na Mono. Do sprawdzenia na komputerze zgłaszającego.
Windows Server 2025 • 94 PASS i cykl instalacji PASS. Wydanie testowe RC5.

## RC6
Zgłoszenie startu klienta po ręcznym wskazaniu EXE. Awaria HLDS podczas inicjalizacji Steam. Dodano sprawdzenie poprzedniego procesu, wybór portu pomocniczego, obsługę wczesnej awarii i naprawę przez SteamCMD.
Kontrola nagłówków ośmiu bibliotek Valve z listy plików App 90 oraz testy regresji. 114 PASS Mono. Próba HLDS w trakcie prac nie potwierdziła A2S_INFO.
Windows Server 2025 • 100 PASS oraz cykl instalacji PASS.

## RC7
Widok uproszczony, pięć pozycji, zapamiętywanie przełącznika w Diagnostyce. Graj u siebie uruchamia serwer i inicjuje połączenie. Wymaga próby na docelowym komputerze.
Wykrywanie okien lokalnego klienta niezależne od inicjującego procesu i komunikatów HLDS. 116 PASS Windows Server, 128 PASS Mono. Sprawdzić na właściwej grze i oddzielnie zweryfikować połączenie z HLDS.

## RC8
Raport RC7 urwał test na kopii izolowanej. Dodano sprawdzenie miejsca, ograniczenie liczby prób dla blokad pliku, pomijanie plików roboczych, raport kodu i ścieżki względem HLDS. Wycofano mylący wynik sprzątania procesu po braku startu.
Windows Server 2025 • 121 PASS, w tym rzeczywista blokada pliku testowego i kopiowanie po jej zwolnieniu. Mono 131 PASS. Pozostaje test komputera zgłaszającego.

## RC9 • etap 1
Rozszerzono instalator, dodano przewodnik offline, wybór trybu i mapy, kontrolę autentyczności lokalnego instalatora oraz test zaproszenia. Próba HLDS 52966185053 • kopia i pliki OK, brak A2S. Instalator gry pozostaje poza dystrybucją.

RC9 • Windows 127 PASS, Mono 136 PASS. ZIP z instalatorem i przewodnikiem. Natywna kopia HLDS PASS, A2S_INFO FAIL. Priorytetem jest sprawdzenie odpowiedzi na karcie hosta i sesji drugiego klienta. Szczegóły w TEST_REPORT.md.
Tag v0.2.0-rc.9 • Windows CI 52967627792 PASS. Szkic wydania GitHub. Potwierdzono sumy trzech plików dystrybucyjnych na Dysku. Porównaj z docs/SHA256SUMS-rc9.txt.
