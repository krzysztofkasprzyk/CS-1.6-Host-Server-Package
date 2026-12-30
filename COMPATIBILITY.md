# Zgodność klienta i hosta

| Instalacja | LAN | Internet / VPN | Co zrobić |
|---|---|---|---|
| Aktualny Steam App 10 | docelowo tak | docelowo tak | osobna licencja, zalogowany Steam, aktualny HLDS App 90 |
| Starszy Steam, steam_legacy | niepotwierdzone | niepotwierdzone | ustaw standardową gałąź i sprawdź spójność plików |
| Dodatkowy dysk lub przeniesiony folder | jak aktywny Steam | jak aktywny Steam | dodaj bibliotekę w Steam, zainstaluj App 10 i pozwól Steam zweryfikować pliki |
| Kilka bibliotek | tylko gra uruchomiona przez Steam | jw. | launcher czyta libraryfolders.vdf i manifest 10. Wskazanie folderu nie przełącza aktywnej kopii Steam |
| Płyta, brak aktywacji, stary WON lub protokół 47 | poza zakresem | poza zakresem | spróbuj aktywacji klucza, w razie odmowy skorzystaj z pomocy Steam |
| Niekompletna gra lub brak Steam | nie | nie | Szybka • gracz, Zainstaluj przez Steam, Napraw grę |
| Sam HLDS | serwer | serwer | anonimowa instalacja SteamCMD, osobna licencja dopiero do grania |

[SteamDB](https://steamdb.info/app/10/depots/) wskazuje gałąź steam_legacy (Pre-25th Anniversary Build). To nie gwarantuje dostępności na danym koncie. [Steam Retail CD Keys](https://help.steampowered.com/en/faqs/view/0E71-0971-324A-1161) i [formularz aktywacji](https://store.steampowered.com/account/registerkey). Akceptację konkretnego klucza rozstrzyga Valve. Nie podawaj klucza w launcherze.

Wydanie testowe wymaga odpowiedzi cstrike z protokołem serwera 48 przed automatycznym połączeniem. Protokół w A2S nie identyfikuje wersji klienta, konta ani uprawnień. Steam sprawdza uwierzytelnienie. LAN również używa sv_lan 0, bez obietnicy gry offline. Serwer odrzucający zapytania A2S może być osiągalny w samej grze mimo odmowy launchera.

Windows 10/11 x64 z systemowym .NET Framework 4.5+ (zalecany 4.8). Steam, sterownik VPN i środowisko gry mają własne instalatory. Nie instalujemy dodatkowych pakietów Visual C++ i DirectX bez stwierdzenia potrzeby. Portable używa tego samego katalogu danych co instalator.

## RC2

Kreator pobierania kierujemy do Windows 10/11 AMD64, build od 10240. Wymagania bieżącego Steam mogą być wyższe. x86 systemu i ARM64 nie są kwalifikowane. 32-bitowe HLDS i biblioteki uruchamiają się przez warstwę zgodności Windows x64, co wymaga testu. Dostępność profilu klienta nie gwarantuje ważnej sesji ani licencji. Łączenie wymaga odpowiedzi UDP. Nie potwierdzono członkostwa w grupie VPN na podstawie samego IP.
