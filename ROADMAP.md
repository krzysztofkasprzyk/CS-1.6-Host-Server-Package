# Kolejne wersje

- 0.1.0 testowe — potwierdzić Windows i sesję Steam wg docs/Tests.md przed uznaniem MVP za działające u graczy.
- 0.2.0 — wersjonowane zestawy zasobów z sumami i licencjami, dokładniejsza diagnostyka VPN i zapory, aktualizacje, status procesu, przenoszenie katalogu HLDS.
- 0.3.0 — testowane wersje Metamod i AMXX, zarządzanie SteamID adminów, zgodność pluginów, profile Deathmatch, GunGame i Only AWP. Dla każdej mapy lista wymaganych plików, rotacja, głosowanie, ulubione i miniatury. Kolejne tryby po testach konfliktów.
- 0.4.0 — dispatcher zdarzeń rund, wejść, broni, clutch i MVP. Własne WAV, podgląd, losowanie, wyciszanie i kolejka z cooldown. Sprawdzić limity precache i transferu na GoldSrc.
- 0.5.0 — SQLite u hosta. Każda sesja ma UUID, zdarzenia mają kolejny numer. Eksport zakończonych sesji do JSON z wersją i SHA-256. Import transakcyjny z unikalnym kluczem (session_id, seq), konflikt treści wymaga decyzji hosta. Ranking i odznaki liczone ponownie po SteamID. Bez współdzielenia otwartej bazy.
- 1.0.0 — testy z dziesięcioma graczami na obu systemach, przegląd bezpieczeństwa i praw do redystrybucji, podpisanie wydania po uzyskaniu certyfikatu.
