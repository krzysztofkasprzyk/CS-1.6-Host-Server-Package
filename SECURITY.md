# Bezpieczeństwo

- Korzystaj z zaufanej grupy. Sieć VPN może udostępnić inne usługi Windows. Nie wyłączaj zapory. Ogranicz wyjątek do programu HLDS, portu UDP i adresów osób w grupie. Usuń regułę po sesji. Launcher nie zarządza zaporą.
- Zaproszenie zawiera jawne hasło. Może pozostać w historii schowka, argumentach procesu Steam, plikach Steam i friends.cfg wraz z .bak. Używaj jednorazowego hasła innego niż do kont i VPN. Nie wysyłaj katalogu danych ani surowych logów. RCON jest wyłączone. Tylko lokalny operator kontroluje serwer.
- Używaj osobnego katalogu instalacji i zachowaj kontrolę nad prawami zapisu. Nie uruchamiaj jako administrator. NSIS usuwa własne nazwy plików w wybranym folderze. Nie umieszczaj launchera w katalogu gry.
- SteamCMD ZIP pobieramy przez HTTPS i porównujemy SHA-256 przed ekstrakcją. Suma przypięta z pobrania CDN Valve, bez niezależnej atestacji. Późniejsze aktualizacje wykonuje sam SteamCMD. Nigdy nie pomijaj kontroli po zmianie paczki. Zweryfikuj źródło przed aktualizacją stałej w Install.cs. Nie uruchamiaj nieznanych BSP lub dodatków.
- Wydanie bez Authenticode. Porównuj skrót ZIP z niezależnym komunikatem od autora. Zgłaszaj problemy prywatnie właścicielowi projektu bez haseł, danych osobowych i IP.
