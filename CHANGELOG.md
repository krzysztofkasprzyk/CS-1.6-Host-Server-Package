# 0.2.0-rc.9

- Pięć ścieżek instalatora, lokalny instalator gry z kontrolą sumy i zaufania Windows.
- Start z podsumowaniem, Friends Classic, podgląd zaproszenia i test hosta oraz gościa.
- Instrukcja offline F1, osiem tematów. W paczce START.exe i Launcher/Friends.exe.
- Próba na adresie karty hosta po błędzie gniazda pętli lokalnej. Oddzielny test rozpoznania UDP.
- Automatyczna kontrola przeniesionej paczki i porównanie plików po instalacji w CI.

# 0.2.0-rc.8

Kopia testowa pomija logi, pliki zrzutów awarii i katalog steamapps. Przed kopiowaniem sprawdzamy wolne miejsce i ewentualny proces poprzedniej sesji. Dwie dodatkowe próby dla blokad, komunikat z kodem Windows i ścieżką względem HLDS. Usunięto pozorny sukces zamykania po nieudanej kopii.

# 0.2.0-rc.7

Lokalna kopia gry i ręczny wybór EXE są podstawową ścieżką. Osobny wskaźnik okna gry działa także po przekazaniu sterowania do drugiego procesu. Zachowano uruchamianie App 10 przez Steam.

Domyślnie pięć ekranów. Diagnostyka zapamiętuje przełącznik pełnego menu. Graj u siebie łączy start HLDS z próbą połączenia. Wklej zaproszenie i graj sprawdza format zaproszenia. W prostym widoku launcher prosi Windows o zminimalizowanie konsoli HLDS.

# 0.2.0-rc.6

Kontrola portu pomocniczego Steam UDP niezależnie od portu gry. Sprawdzenie poprzedniego procesu z tej samej lokalizacji przed uruchomieniem i walidacją SteamCMD. Opcja naprawy plików w panelu hosta. Bez automatycznego restartu po wczesnym nieudanym starcie.

# 0.2.0-rc.5

Wybór właściwego pliku lokalnego klienta, obserwacja procesu do 20 s po jego starcie oraz poprawione wysokości pól i układ na wąskich ekranach.

# 0.2.0-rc.4

Wybór lokalnej instalacji i uruchomienie po zgodzie. Instalacja Steam wyłącznie na życzenie. Nowa nawigacja, grafika, opcja LAN i bezpośrednia próba połączenia przy braku odpowiedzi A2S.

# 0.2.0-rc.3

Poprawka uruchamiania na Windows po zgłoszeniu MissingMethodException. Wymuszono String.Split(char[]), dodano kontrolę metadanych EXE i kompilację względem zestawu referencyjnego Microsoft .NET Framework 4.5. Poprawiono zgodność obsługi certyfikatów. Plugin i format profili zachowują wersję RC2.

# 0.2.0-rc.2

Instalator z wyborem roli, osadzony manifest, kontrola producenta Steam i Radmin VPN, wznowienie konfiguracji, naprawa profilu, awaryjne odzyskanie dodatków, panel sieci, uproszczony Start, lokalny test HTML/JSON i opcjonalny WindowsSmoke. Nadal brak potwierdzenia rozgrywki.

# 0.2.0-rc.1

Kontrola UDP, naprawa hosta i klienta, profile i walidacja, import map ZIP, WAV, opcjonalne AMXX, zrzuty GUI i testy regresji. Wymaga prób na Windows.

# 0.1.0 • wydanie do testów

Pierwszy kreator, SteamCMD, lokalny HLDS, zaproszenia, A2S, historia i ulubione, trzy profile zasad, import BSP, NSIS, portable, poradniki PDF i pipeline Windows. Stan weryfikacji w docs/Tests.md.
