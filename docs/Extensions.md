# Zasoby i rozszerzenia

[Metamod-R](https://github.com/rehlds/Metamod-R) deklaruje zgodność z oryginalnym HLDS i rekomenduje ReHLDS. [AMX Mod X](https://www.amxmodx.org/api/) udostępnia HamSandwich, Fun, Fakemeta i CStrike. Archiwa Windows są pobierane od autorów, z przypiętymi adresami i SHA-256 w src/Extensions.cs. Nie są dołączane do wydania. Launcher nie zmienia liblist.gam. Dla aktywnego trybu ładuje jeden własny plugin i jeden plik reguł. Przy wykryciu obcej instalacji addons przerywa operację. Nie rozszerzaj zarządzanego katalogu ręcznie. Naprawa zastępuje cały zestaw z zachowaniem starszego katalogu obok HLDS.

[Arkshine/CSDM](https://github.com/Arkshine/CSDM) jest kandydatem do pełnego Deathmatch. Nie potwierdzono zgodności binarnej i praw do konkretnej dystrybucji. Nie dołączono obcych pluginów GunGame lub Zombie. Własny kod Pawn na GPL-3.0-or-later można skompilować amxxpc z plugins/friends.sma i standardowymi include. Po zmianie źródła odtwórz plugins/friends.amxx przed budową EXE. Dostarcz razem z kodem i licencją.

Tryby testowe używają standardowych map. TDM działa jako odrodzenia w rundach, GunGame jako sześć poziomów broni. Ograniczenia ekwipunku dotyczą spawnu i podnoszenia, nie potwierdzono wszystkich zakupów przez aliasy. MVP oznacza najwięcej zabójstw, pięć zabójstw nie dowodzi ACE. Wybór właściciela SteamID dotyczy zdarzeń indywidualnych. Maksymalnie 24 przypisania, WAV mono 22050 Hz 16 bit, 1–12 sekund. Losowanie i priorytet w oknie 250 ms, następnie blokada na długość klipu z marginesem. GoldSrc może ograniczyć precache zależnie od mapy. Sprawdź pobieranie i odtwarzanie na drugim kliencie.

## Mapy do sprawdzenia

Lista pomysłów, nie oferta pobierania. Nazwa nie rozstrzyga o wersji, autorze, licencji ani liczbie spawnów. Używaj oryginalnych map z instalacji Valve lub plików z potwierdzoną zgodą na udostępnianie.

| Kategoria | Orientacyjna grupa | Propozycje |
|---|---|---|
| Klasyczne | 6–10 | de_dust2, de_inferno, de_nuke, de_train, de_aztec, de_dust, de_cbble, de_prodigy, de_torn, de_vertigo |
| Zakładnicy | 6–10 | cs_office, cs_assault, cs_italy, cs_mansion, cs_estate, cs_militia, cs_siege, cs_backalley |
| Małe | 2–6 | fy_pool_day, fy_iceworld, de_dust2_2x2, de_rats, 35hp_2, ka_lego |
| AIM | 2–8 | aim_map, aim_headshot, aim_ak-colt, aim_deagle |
| Snajperzy | 2–10 | awp_india, awp_map, scoutzknivez |

Nie potwierdzono licencji na publikowanie paczek społeczności. ZIP ma zawierać jedną mapę i ścieżki względne do cstrike. Obsługiwane BSP, RES, WAD, MDL, SPR, WAV i TGA nieba. Brak nadpisywania. RES jest listą jawną, nie pełnym grafem zależności. Serwer ustawia sv_allowdownload 1. Precache i RES umożliwiają transfer, jeśli klient na to pozwala. FastDL wymaga zewnętrznego katalogu HTTP zgodnego z układem cstrike i praw do hostowania. Brak usługi i automatycznej publikacji.
