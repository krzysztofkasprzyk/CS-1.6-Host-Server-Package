import hashlib
import json
import shutil
import zipfile
from pathlib import Path

from reportlab.lib.utils import simpleSplit
from reportlab.pdfbase import pdfmetrics
from reportlab.pdfbase.ttfonts import TTFont
from reportlab.pdfgen.canvas import Canvas

dist = Path("dist")
base = dist / "package"
if base.exists():
    shutil.rmtree(base)
for name in [
    "Profiles",
    "Music",
    "Licenses",
    "Launcher",
    "Maps",
    "Documentation",
    "Server",
    "Installers/Dependencies",
]:
    (base / name).mkdir(parents=True)
for name in ["LICENSE", "THIRD_PARTY_LICENSES.md", "plugins/COPYING"]:
    shutil.copy(name, base / "Licenses")
shutil.copy("installer/source.txt", base / "Licenses/Friends-Source.txt")
shutil.copy(dist / "CS16-Friends-Setup.exe", base / "START.exe")
shutil.copy(dist / "Friends.exe", base / "Launcher")
for mode in ["Classic", "Competitive 5v5", "Casual"]:
    data = {"Version": 1, "Map": "de_dust2", "Mode": mode, "Port": 27015, "Slots": 10}
    if mode == "Competitive 5v5":
        data.update(Freeze=10, Round=1.75, Friendly=True, Rounds=30, Minutes=0)
    if mode == "Casual":
        data.update(Freeze=2, Round=3, Money=16000, Minutes=25)
    title = "FRIENDS CLASSIC" if mode == "Classic" else mode
    (base / "Profiles" / (title + ".json")).write_text(json.dumps(data), "utf8")
for d, note in {
    "Music": "Przeciągnij własny WAV PCM 16 bit do zakładki Muzyka i efekty.",
    "Maps": "Własne BSP lub ZIP zaimportuj w Mapach. Samo umieszczenie ich tutaj nie wystarczy.",
    "Server": "Launcher pobierze HLDS przez SteamCMD do profilu użytkownika przy pierwszym hostowaniu.",
    "Installers": "Gra nie jest dołączona. Opcjonalny zaufany instalator umieść jako cs_16_installer.exe. Sprawdź podpis i niezależną sumę wydawcy.",
    "Installers/Dependencies": "Potrzebne składniki pobiera launcher. Nie wstawiaj tutaj plików DLL.",
}.items():
    (base / d / "Czytaj.txt").write_text(note, "utf8")
font = Path("/usr/share/fonts/truetype/dejavu")
if font.exists():
    shutil.copy(
        "/usr/share/doc/fonts-dejavu-core/copyright", base / "Licenses/Font-License.txt"
    )
    fonts = [font / ("DejaVuSans" + suffix + ".ttf") for suffix in ["", "-Bold"]]
else:
    fonts = [Path("C:/Windows/Fonts") / f for f in ["arial.ttf", "arialbd.ttf"]]
for label, path in zip(["body", "title"], fonts):
    pdfmetrics.registerFont(TTFont(label, str(path)))

guides = {
    "START-TUTAJ": (
        "Pierwszy wieczór",
        [
            (
                "Rozpakuj cały ZIP",
                "Wybierz Wyodrębnij wszystkie. Uruchom START.exe. Po instalacji zostaw zaznaczone otwarcie programu. Klawisz F1 otwiera przewodnik offline.",
            ),
            (
                "Przygotuj grę",
                "Wybierz Mam grę i wskaż hl.exe lub cstrike.exe. Gry nie ma w ZIP. Instalacja Steam wymaga osobnego potwierdzenia.",
            ),
            (
                "Wybierzcie jednego hosta",
                "W LAN pomiń VPN. Przez Internet zaznacz Radmin VPN w instalatorze. Dokończ kreator sterownika i dołącz do prywatnej sieci grupy. Może być potrzebna zgoda administratora.",
            ),
            (
                "Zacznijcie od dwóch osób",
                "Host otwiera Instrukcję hosta, druga osoba Instrukcję gracza. To testowe wydanie bez podpisu cyfrowego. Sprawdź źródło i sumę ZIP u nadawcy. Nie wyłączaj zabezpieczeń Windows.",
            ),
        ],
    ),
    "Instrukcja-gracza": (
        "Dołącz do gry",
        [
            (
                "Sprawdź grę",
                "W zakładce Moja gra wybierz Wskaż plik EXE i Uruchom grę. Sprawdź, czy widzisz menu. Zamknij grę przed przyjęciem zaproszenia.",
            ),
            (
                "Połącz sieć",
                "Poza LAN w Radmin VPN wybierz Dołącz do sieci. Podaj nazwę i hasło sieci od hosta. Nie dołączaj do publicznych pokoi. Sprawdź, czy host jest online.",
            ),
            (
                "Wklej zaproszenie",
                "Skopiuj od hosta cały tekst adres:port|hasło. Wybierz Start → Graj ze znajomymi → Wklej zaproszenie → Połącz. Alternatywnie użyj Dołącz → Wpisz adres.",
            ),
            (
                "Wejdź do meczu",
                "Zaczekaj na grę. Podaj hasło meczu, jeśli gra o nie poprosi. Po zmianie hosta poproś o nowe zaproszenie.",
            ),
        ],
    ),
    "Instrukcja-hosta": (
        "Uruchom serwer",
        [
            (
                "Przygotuj sieć",
                "Przez Internet utwórz prywatną sieć w Radmin VPN. Przekaż jej nazwę i osobne silne hasło tylko grupie. W LAN pomiń VPN. Nie otwieraj portów routera dla tej metody.",
            ),
            (
                "Pobierz serwer",
                "Wybierz Utwórz serwer, Friends Classic i Graj u siebie. Potwierdź pobranie HLDS przy pierwszym meczu. Dodatkowe ustawienia włączysz w Diagnostyce, zaznaczając Pokaż opcje zaawansowane.",
            ),
            (
                "Zaproś znajomych",
                "Zostaw launcher i serwer otwarte. Wróć do launchera skrótem Alt+Tab. W Mój serwer wybierz kartę Radmin VPN albo LAN. Kliknij Kopiuj zaproszenie i wyślij je prywatnie.",
            ),
            (
                "Zakończ spotkanie",
                "Kliknij Zatrzymaj. Kolejny host instaluje HLDS u siebie i importuje ten sam profil. Dodatkowe mapy wymagają osobnego importu. Profil nie zawiera haseł ani plików map.",
            ),
        ],
    ),
    "Rozwiazywanie-problemow": (
        "Gdy coś nie działa",
        [
            (
                "Brak odpowiedzi",
                "Sprawdź ping na ekranie Start u hosta, adres właściwej karty i identyczny port. Jeśli port jest zajęty przed startem, wybierz np. 27016 w Trybach gry i wyślij nowe zaproszenie.",
            ),
            (
                "Zapora lub CGNAT",
                "W VPN użyj adresu VPN. Administrator może dopuścić ruch przychodzący tylko do hlds.exe na wybranym porcie UDP z adresów graczy. Po grze usuń tę regułę. Launcher nie zmienia zapory.",
            ),
            (
                "Pobieranie przerwane",
                "Sprawdź Internet i wolne miejsce. Wybierz Mój serwer → Napraw pliki HLDS. SteamCMD ponownie sprawdzi pliki. Przy błędzie SHA-256 nie uruchamiaj pobranego pliku. Poproś o aktualne wydanie.",
            ),
            (
                "Naprawa i usunięcie",
                "Napraw grę uruchamia weryfikację Steam. Zachowaj kopię modów. Launcher naprawisz, instalując ponownie w tym samym folderze. Odinstaluj w Aplikacjach Windows. Dane i HLDS pozostają w %LOCALAPPDATA%\\Friends16.",
            ),
        ],
    ),
}
for i, (filename, (title, sections)) in enumerate(guides.items(), 1):
    pdf = Canvas(
        str(
            (base if filename == "START-TUTAJ" else base / "Documentation")
            / (filename + ".pdf")
        ),
        pagesize=(595, 842),
    )
    pdf.setTitle(title)
    pdf.setFillColorRGB(0.09, 0.12, 0.12)
    pdf.rect(0, 694, 595, 148, fill=1, stroke=0)
    pdf.setFillColorRGB(1, 0.63, 0.28)
    pdf.setFont("title", 11)
    pdf.drawString(44, 794, "FRIENDS   /   16      +      PORADNIK    0" + str(i))
    pdf.setFillColorRGB(1, 1, 1)
    pdf.setFont("title", 30)
    pdf.drawString(43, 734, title)
    y = 645
    for j, (heading, content) in enumerate(sections, 1):
        pdf.setFillColorRGB(0.32, 0.39, 0.23)
        pdf.setFont("title", 16)
        pdf.drawString(43, y, f"0{j}    {heading}")
        y -= 26
        pdf.setFillColorRGB(0.1, 0.14, 0.14)
        pdf.setFont("body", 12)
        for line in simpleSplit(content, "body", 12, 498):
            pdf.drawString(44, y, line)
            y -= 18
        y -= 27
    assert y > 45
    pdf.setFont("title", 10)
    pdf.drawString(
        44, 35, "CS 1.6 FRIENDS LAUNCHER     /     0.2.0-rc.9     •     WYDANIE TESTOWE"
    )
    pdf.save()


def digest(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


files = sorted(p for p in base.rglob("*") if p.is_file())
sums = base / "SHA256SUMS.txt"
sums.write_text(
    "".join(f"{digest(p)}  {p.relative_to(base).as_posix()}\n" for p in files), "utf8"
)
archive = dist / "CS16-Friends-Full-v0.2.0-rc.9.zip"
with zipfile.ZipFile(archive, "w", zipfile.ZIP_DEFLATED) as out:
    for p in files + [sums]:
        out.write(p, "CS16-Friends/" + p.relative_to(base).as_posix())
with zipfile.ZipFile(archive) as check:
    assert check.testzip() is None
archive.with_suffix(".zip.sha256").write_text(f"{digest(archive)}  {archive.name}\n")
