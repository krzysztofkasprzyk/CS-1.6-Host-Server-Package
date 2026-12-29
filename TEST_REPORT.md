# Raport 0.2.0-rc.1

Linux, Mono 6.12, Xvfb 1280×900. Bazowe 20 kontroli, następnie 44 w rozszerzonej serii (w tym 3 z lokalnym cache paczek). Źródła w tests/Tests.cs. Sprawdzono rzeczywisty ruch UDP z lokalnym symulatorem A2S i zajęty port. Dane testowe obejmują fikcyjny VDF, błędne JSON, nazwy, tryby, zakresy, protokół 47, jedenastego gracza, uszkodzony ZIP, ścieżki archiwum, syntetyczny nagłówek BSP, brak WAD, uszkodzony i nadmiernie duży WAV, konwersję ciszy, deduplikację i nieprawidłowy SteamID.

Sprawdzono wypakowanie pobranych archiwów Windows Metamod-R i AMXX, sumy, usunięcie friends.amxx i ponowną instalację w folderze tymczasowym. Kompilacja Pawn bez ostrzeżeń (amxxpc 1.10.5474, Linux i386 przez QEMU). Nie wykonano DLL. Test GUI otwiera 12 pozycji menu. Cztery zrzuty z testów są w docs w archiwum źródłowym. Nie zweryfikowano każdego przycisku na Windows. actionlint jest kontrolą statyczną, nie wykonaniem workflow.

## Próby wymagające Windows

1. Czyste 10 i 11 x64, bez Pythona, Steam i admina, DPI 100–200%, ścieżki Łódź na D/E. Instalacja, naprawa, aktualizacja z 0.1.0, zachowanie danych po deinstalacji. Powtórzyć na dysku pełnym, tylko do odczytu i po restarcie podczas aktualizacji.
2. Przerwać pobieranie, zamknąć okno w trakcie, odłączyć sieć i ponowić. Zweryfikować brak pojedynczego DLL, uszkodzony server.cfg, własne dodatki i uszkodzone mapy. Potwierdzić rollback lub udokumentować ręczne odzyskiwanie.
3. Dwa launchery i dwukrotny Start. Tylko jeden proces na porcie. Awaria HLDS podczas gry, limit jednego restartu, zamknięcie i zmiana hosta.
4. Dwa konta Steam, najpierw LAN, potem VPN przez CGNAT. Zweryfikować logowanie, ping, zaproszenie, zły klucz, pełny serwer, brakujące zasoby, zmianę hosta i trybu.
5. Sprawdzić ładowanie metamod.dll przez -dll, moduły i logi AMXX, restrykcje broni, odrodzenia, zmianę wyposażenia, głos, rundy, pobranie WAV, priorytet, /mute i powrót do Classic. Do tego czasu wszystkie rozszerzenia są eksperymentalne.
