# Wybór dla dziesięciu osób

[Steam, App 10](https://store.steampowered.com/app/10/CounterStrike/?cc=pl) sprzedaje pełną grę. Nie znalazłem darmowej oficjalnej pełnej wersji. Najtaniej w odczytanej ofercie wypada sam tytuł w promocji (8,09 zł zamiast 40,49 zł). Strona może być z pamięci podręcznej, sprawdź koszyk. Każdy gracz potrzebuje swojej licencji.

| Host | Obsługa, stabilność, opóźnienie | Steam, dodatki i zmiana hosta |
|---|---|---|
| New Game / listen | najłatwiej, zerowe opóźnienie hosta, wyjście z gry kończy sesję | oficjalny klient, dodatki w prywatnej instalacji, trudniej powtórzyć |
| HLDS na PC | dodatkowy proces i pobieranie, klient może wyjść, mały narzut lokalny | oficjalny serwer, oddzielne pliki, każdy raz instaluje i może przejąć profil |
| [ReHLDS](https://github.com/rehlds/ReHLDS) i [ReGameDLL](https://github.com/rehlds/ReGameDLL_CS) | poprawki i opcje gry, dodatkowe zależności i testy zgodności binarnej | sprawdzić wersję HLDS i Steam przed wdrożeniem |
| [LinuxGSM](https://github.com/GameServerManagers/LinuxGSM) | automatyzacja konsolowa dla Linuksa | [konfiguracja CS](https://github.com/GameServerManagers/LinuxGSM/blob/master/lgsm/config-default/config-lgsm/csserver/_default.cfg) potwierdza App 90 i cstrike |

Koszt hostingu 0 zł poza prądem i łączem. Każdy wariant potrzebuje drogi UDP. Zmiana hosta oznacza nowy mecz i adres. Brak migracji aktywnej rundy.

| Sieć | Koszt i instalacja | Ryzyko, CGNAT i ping |
|---|---|---|
| LAN / publiczny IPv4 | bez aplikacji, publiczny adres może kosztować | LAN najkrócej, WAN wymaga dostępnego portu, zwykle odpada przy CGNAT, publiczna ekspozycja |
| [Radmin VPN](https://www.radmin-vpn.com/) | bezpłatny Windows, sterownik u każdego, jedna prywatna grupa | [P2P lub relay](https://www.radmin-vpn.com/help/), działa także za NAT zależnie od sieci, relay może zwiększyć ping |
| [ZeroTier](https://www.zerotier.com/pricing/) | bezpłatnie prywatnie 10 urządzeń, 1 sieć, akceptacja urządzeń | NAT traversal, możliwy relay, kontrola dostępu |
| [Tailscale](https://tailscale.com/pricing) | Personal 6 użytkowników, pełna grupa przekracza limit | logowanie, ACL, NAT traversal i relay |
| [playit](https://playit.gg/) | agent u hosta, sprawdź cenę Custom UDP | tunel za CGNAT, dodatkowy węzeł i publiczny adres |

VPN nie zmienia protokołu Steam ani pluginów. Używaj zaufanej grupy, ogranicz zaporę do HLDS i adresów graczy. Bez pomiarów nie prognozujemy pingów. Wirtualna sieć wymaga osobnej zgody na sterownik. Przy różnych podsieciach sv_lan 0 zachowuje uwierzytelnianie Steam.

[Metamod-R](https://github.com/rehlds/Metamod-R) rozwija klasyczną warstwę Metamod. [AMX Mod X](https://www.amxmodx.org/) pozwala podłączyć skrypty Pawn. [miscstats](https://github.com/alliedmodders/amxmodx/blob/master/plugins/miscstats.sma) obsługuje serie i pierwszą krew. Dla Round End Sounds i MVP planujemy jeden dispatcher zdarzeń rundy, precache WAV, kolejkę z limitem i wyciszenie per SteamID. Nie zweryfikowano gotowych paczek MVP/RES ani praw do map fy_, aim_, awp_, gg_, surf_. Nie redystrybuować bez licencji. Wiki Valve dla SteamCMD, listen i HLDS zwróciła stronę ochronną. Procedura Windows wymaga próby na żywo.
