"""Verify a clean, relocated copy of the distribution against build outputs."""

import hashlib
import tempfile
import zipfile
from pathlib import Path

dist = Path("dist")
version = "0.2.0-rc.9"
archive = dist / f"CS16-Friends-Full-v{version}.zip"
assert (
    hashlib.sha256(archive.read_bytes()).hexdigest()
    == archive.with_suffix(".zip.sha256").read_text().split()[0]
)
with tempfile.TemporaryDirectory() as work:
    root = Path(work) / "Próba po przeniesieniu"
    with zipfile.ZipFile(archive) as z:
        names = z.namelist()
        assert len({n.casefold() for n in names}) == len(names)
        for n in names:
            assert n.startswith("CS16-Friends/") and not set(n.split("/")) & {
                "",
                ".",
                "..",
            }
            assert ":" not in n and "\\" not in n
        z.extractall(work)
    (Path(work) / "CS16-Friends").rename(root)
    manifest = (root / "SHA256SUMS.txt").read_text("utf8").splitlines()
    actual = {
        f.relative_to(root).as_posix(): hashlib.sha256(f.read_bytes()).hexdigest()
        for f in root.rglob("*")
        if f.is_file() and f != root / "SHA256SUMS.txt"
    }
    assert sorted(manifest) == sorted(f"{v}  {k}" for k, v in actual.items())
    assert {
        "START-TUTAJ.pdf",
        "Profiles/FRIENDS CLASSIC.json",
        "Licenses/COPYING",
        "Installers/Dependencies/Czytaj.txt",
        "Documentation/Instrukcja-hosta.pdf",
        "Documentation/Instrukcja-gracza.pdf",
        "Documentation/Rozwiazywanie-problemow.pdf",
    } <= actual.keys()
    assert {
        n for n in actual if n.lower().endswith((".exe", ".dll", ".cs", ".sma"))
    } == {"START.exe", "Launcher/Friends.exe"}
    for packed, built in [
        ("START.exe", "CS16-Friends-Setup.exe"),
        ("Launcher/Friends.exe", "Friends.exe"),
    ]:
        data = (root / packed).read_bytes()
        assert (
            data == (dist / built).read_bytes() and version.encode("utf-16le") in data
        )
    print("OK relocated ZIP", len(actual), "verified payload files")
