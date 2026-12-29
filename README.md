# CS 1.6 Friends Launcher

[Polska instrukcja](README_PL.md) · [Research](docs/Research.md) · [Test matrix](docs/Tests.md) · [Progress](PROGRESS.md)

Experimental Windows desktop launcher for a private Steam Counter-Strike 1.6 group. Each host can install Valve HLDS using SteamCMD. Clients launch App 10 via Steam. No client assets, accounts, matchmaking backend or remote admin credentials bundled.

**0.1.0 is a test build.** Mono smoke tests cannot establish Windows compatibility or successful Steam authentication. Run the two-player acceptance test before distribution.

Build on Windows with .NET Framework 4.8, NSIS 3, Python 3.12 and ReportLab 4.4.9. Run `./scripts/build.ps1` then `python scripts/package.py` from the repository root. See CONTRIBUTING.md and SECURITY.md. MIT.
