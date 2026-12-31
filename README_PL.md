# CS 1.6 Friends Launcher • 0.2.0-rc.9

**Gra otwarta** w prawym dolnym rogu potwierdza obecność okna z wybranej instalacji. Sprawdź dołączenie na mapie. Aby zmienić kopię gry lub przyjąć zaproszenie, najpierw zamknij otwartą grę.

Wydanie testowe na Windows 10/11 x64. Wymaga systemowego .NET Framework 4.5 lub nowszego, docelowo 4.8. Gracze nie potrzebują Pythona. Zobacz [wyniki i testy do wykonania](TEST_REPORT.md).

**Diagnostyka → Pokaż opcje zaawansowane** przywraca pełne menu, w tym mapy, tryby, sieć i dodatki. Odznacz, aby wrócić do sześciu ekranów.

1. Rozpakuj ZIP. Otwórz START-TUTAJ.pdf. Zainstaluj EXE we własnym pustym katalogu lub uruchom wersję portable. Wersja portable omija instalator, ale zapisuje dane lokalnie.
2. W zakładce Moja gra wskaż folder gry lub wybierz **Wskaż plik EXE** i podaj hl.exe albo cstrike.exe. Kliknij Uruchom grę. Jeśli to wersja Steam, zaloguj się na konto z licencją.
3. LAN wymaga wspólnej sieci. W Internecie zainstalujcie [Radmin VPN](https://www.radmin-vpn.com/), utwórzcie prywatną sieć i dołączcie do niej. Wymagana może być zgoda administratora. Nie konfigurujcie usług zdalnego pulpitu. [Porównanie](docs/Research.md).
4. Host wybiera Start → Graj u siebie. SteamCMD pobiera App 90 bez konta. Nie przerywaj instalacji.
5. Aby zmienić reguły, włącz opcje zaawansowane. W tej samej sieci można zaznaczyć Tylko sieć lokalna (sv_lan 1). Przy VPN zostaw domyślne sv_lan 0. Wybrany adres dotyczy zaproszenia. Zmień ujawnione hasło przed startem. Host wybiera Graj u siebie.
6. Gracze z zamkniętym CS wybierają Graj ze znajomymi → Wklej zaproszenie → Połącz. Test UDP nie sprawdza uwierzytelnienia. Jeśli zapora blokuje, patrz PDF. Przy publicznym IPv4 można użyć ręcznego przekierowania UDP i ręcznie wpisać publiczny adres hosta. Nie polecamy wystawiania HLDS do Internetu.
7. W konsoli HLDS polecenie status pokazuje userid gracza do wyrzucenia lub zbanowania. Zmiana trybu wymaga restartu. 5v5 to zestaw ustawień, bez automatycznej zmiany stron. Zmiana mapy działa przez konsolę. Możesz importować BSP lub ZIP z zasobami.
8. Nowy host pobiera HLDS raz i importuje profil JSON w Trybach gry. Profile przenoszą tylko podstawowe ustawienia. Automatyczna synchronizacja zasobów nie jest dostępna.
9. Naprawa launchera i aktualizacja przez ponowne uruchomienie instalatora po zamknięciu programu. Odinstalowanie z Aplikacji Windows zachowuje %LOCALAPPDATA%\Friends16 (profil, kopie .bak, historia, SteamCMD, HLDS i logi). Po zachowaniu potrzebnych danych można osobno usunąć własny folder Friends16.

[Zakres kolejnych wersji](ROADMAP.md) · [Bezpieczeństwo](SECURITY.md) · [Budowanie i GitHub](CONTRIBUTING.md)

## Zmiany w kandydacie do wydania

Ustawienia oferują instalację szybką, wybór komponentów i naprawę. W Stan i naprawa wybierz osobno Gracz lub Host. Napraw wszystko uzupełnia wykryte braki. Weryfikuj przez Valve wymusza sprawdzenie danych serwera. Konto Steam i instalacja sterownika VPN wymagają osobnego działania.

Tryby gry zawierają siedem gotowych profili oraz ustawienia szczegółowe poniżej przycisków. W Muzyka i efekty wybierz zdarzenie i przeciągnij własny WAV. Włączenie efektów lub eksperymentalnego trybu uruchamia instalację dodatków przy starcie. [Ograniczenia trybów, muzyki i map](docs/Extensions.md).

Zrzuty z testów GUI pod Mono są w docs. Szczegóły działania i dalszych testów w TEST_REPORT.md.

## Jeden instalator RC3

Zastosuj wybór przygotowuje dodatkowe składniki. Steam jest proponowany tylko przy braku gry po wybraniu instalacji przez Steam. Radmin wymaga ręcznego dołączenia do sieci.

[Składniki](DEPENDENCIES.md) · [Test systemowy i wyniki](TEST_REPORT.md) · [Otwarte problemy](BUG_REPORT.md). Wersja testowa bez podpisu Authenticode. Przed uruchomieniem sprawdź źródło i sumę instalatora.
