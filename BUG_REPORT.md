# 0.2.0-rc.9

P0 otwarty • Proces HLDS i otwarty port nie dowodzą gotowości. Brak A2S_INFO w rzeczywistej próbie. Nie potwierdzono przyczyny. Klient sprawdza odpowiedź przed połączeniem.

P1 • Uszkodzone zaproszenia oraz zmieniony instalator lokalny są odrzucane. Testy regresji obejmują błędne hasła, brak sumy i zmianę pliku. Zabezpieczono zwalnianie podglądu przy opuszczaniu instrukcji.

# 0.2.0-rc.8

W raporcie użytkownika z RC7 kopia izolowana zwróciła IOException bez kodu i pliku. Test serwera był pominięty. Nie ustalono przyczyny na konkretnym komputerze. Dodano testy blokady i czytelności raportu.

# 0.2.0-rc.7

Po zamknięciu procesu startowego RC6 mógł nie zauważyć osobnego okna klienta. RC7 sprawdza widoczne okna wybranego folderu również po starcie, niezależnie od stanu serwera.

RC6 pokazywał Graj u siebie dopiero na ekranie uruchomionego serwera. RC7 pokazuje akcję na starcie po wybraniu gry, w panelu serwera i Diagnostyce. Wciąż wymagany test wejścia klienta do meczu na docelowym komputerze.

# 0.2.0-rc.6

P0. Na Windows po uruchomieniu klienta pojawiło się Unable to initialize Steam w HLDS oraz okno asercji filesystem_stdio.dll. RC5 kontrolował wyłącznie port gry. Nie potwierdzono, czy przyczyną był konflikt portu pomocniczego, poprzedni proces czy stan plików serwera. Wymagany test na komputerze zgłaszającego.

# 0.2.0-rc.5

RC4 pomijał wybór cstrike.exe przy obecności hl.exe. Po wywołaniu Process.Start brakowało kontroli procesu. Pola wyboru miały domyślną wysokość Windows mimo skalowania czcionki. W RC5 poprawiono te trzy miejsca. Powód braku startu konkretnej gry pozostaje do sprawdzenia.

# RC4

P1. Wykrywanie wymagało biblioteki Steam. Dodano wyszukiwanie i ręczny wybór klienta. P1. Wyłączono domyślne logowanie HLDS mogące ujawnić hasło. Zmień wcześniej ujawnione hasła. P0 otwarte. Brak odpowiedzi A2S w teście HLDS, gra dwóch klientów niepotwierdzona.

# RC2 • wykryte problemy

| ID | Priorytet | Objaw i przyczyna | Zmiana i zakres weryfikacji |
|---|---|---|---|
| 01 | P0 | Limit 32 MB blokował oficjalny instalator Radmin większy niż 50 MB | 96 MiB i przypięta suma. Rozmiar i skrót rzeczywistego pliku potwierdzone. |
| 02 | P1 | Uszkodzony JSON powodował użycie ustawień domyślnych mimo dobrej kopii | Odzysk z .bak i zachowanie uszkodzonego oryginału. Testy pustego i błędnego pliku. |
| 03 | P1 | Przerwanie między dwoma przeniesieniami addons pozostawiało pustą instalację | Stała nazwa przejściowa i odzyskanie katalogu przy starcie. Symulacja przerwy. |
| 04 | P1 | Zajęty port wymagał ręcznej edycji przed ponowieniem | Napraw wszystko dla hosta sprawdza do 16 portów. Test zajętego i wolnego UDP. |
| 05 | P1 | Zablokowany EXE mógł przerwać kontrolę PE wyjątkiem | Kontrola zwraca brak dostępu. Test blokady pliku. |
| 06 | P1 | Brak rozpoznania flagi ochrony hasłem w A2S | Odczyt flagi i kontrola w teście izolowanym. Test bajtów pakietu, nie próba logowania. |
| 07 | P2 | Stop i restart blokowały wątek okna podczas oczekiwania na HLDS | Obsługa asynchroniczna, blokada interakcji. Przegląd kodu, wymaga Windows. |
| 08 | P2 | Zegar i dynamiczne kontrolki nie były zwalniane przy zmianach stron i zamykaniu | Dispose, ponowne otwarcia stron pod Mono. Nie jest to pełny pomiar wycieku. |
| 09 | P1 | Ponowny instalator mógł zapisywać pliki podczas działania launchera | Mutex instalatora oraz sprawdzenie mutexu launchera. Kompilacja NSIS, próba równoległa blokowana do czasu Windows. |
| 10 | P0 | Prawdziwy SteamCMD Linux 1797911874 kończy się SIGSEGV w emulacji i386 przy Loading Steam API | Otwarte ograniczenie środowiska. Aktualizacje pobrane, dwie próby różnych sposobów załadowania, brak potwierdzenia App 90. |
| 11 | P2 | Nie wszystkie przerwane operacje są odwracalne | Otwarte. Istnieje odzyskiwanie profili i addons, ale brak pełnego rollbacku aktualizacji HLDS i instalatora. |

Dziewięć poprawek w kodzie, dwie pozycje otwarte. Potwierdzenie pod Windows pozostaje osobnym kryterium.

## RC3 • poprawka P0 po teście użytkownika

Zgłoszenie MissingMethodException na Windows potwierdzone przez odczyt metadanych RC2. Kompilator Mono dobrał przeciążenie Split(Char, StringSplitOptions) nieobecne w Microsoft .NET Framework. W RC3 zastosowano char[], przypięte biblioteki referencyjne na Linuksie i kontrolę gotowej binarki. Zamknięcie zgłoszenia po potwierdzeniu startu na Windows.
