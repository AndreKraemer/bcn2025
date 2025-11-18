# Beispiele für Vortrag: Cross-platform Entwicklung mit .NET MAUI 10.0

Dieses Repository enthält Beispielprojekte, die ich in meinem Vortrag über Neues in der Cross-platform-Entwicklung mit .NET MAUI 10.0 verwendet habe.

## Referenzen
- Vortrag-Abstract: https://net.bettercode.eu/veranstaltung-83711-se-0-neuigkeiten-bei-der-cross-platform-entwicklung-mit-.net-maui-10.0.html
- Veranstaltungsseite: https://net.bettercode.eu/index.php
- Kontakt bei Fragen:
  - https://andrekraemer.de
  - https://qualitybytes.de
  - https://linkedin.com/in/andrekraemer

## Was ist im Repository?
- Mehrere .NET- und MAUI-Beispiele (MAUI-Apps, Blazor-Hybrid, Beispiele für Web/Server)
- Ein Vue.js UI-Frontend (Ordner `MiracleListVue`) zur Demonstration von .NET MAUI Hybrid JavaScript Apps
- Verschiedene Demo-Projekte für Cross-Plattform-Workflows

## Wichtige Hinweise
- Das Repo verwendet .NET 10 (TargetFramework net10.0 in einigen Projekten). Installiere die passende .NET SDK (v10.x) bevor du versuchst, die MAUI oder Blazor Hybrid-Projekte zu bauen.
- Für die MAUI-Apps empfiehlt sich Visual Studio 2026 oder eine aktuelle Rider Version, oder VSCode mit der .NET MAUI Extensino mit dem MAUI-Workload oder das neueste .NET SDK samt erforderlichen Toolsets.

## Schnellstart (Windows PowerShell)

1) .NET-Projekte bauen / ausführen

- Alle Abhängigkeiten wiederherstellen
```powershell
# im Root
dotnet restore
```

- Web/Blazor-Projekt starten
```powershell
# Beispiel: Blazor Server/Web-Projekt
dotnet run --project .\BlazorHybridDemo\BlazorHybridDemo\BlazorHybridDemo.Web\BlazorHybridDemo.Web.csproj
```

- MAUI-App öffnen und starten
  - Nutze Visual Studio (MAUI workload) und starte das gewünschte Projekt (z. B. `BlazorHybridDemo`), oder
  - Versuche `dotnet build` und `dotnet run` für einen bestimmten Ziel-FWK/Plattform mit passenden CLI-Parametern (nicht alle Kombinationen sind per CLI auf allen Plattformen möglich):

```powershell
# Beispiel: allgemeiner Build (plattformabhängig)
dotnet build .\BlazorHybridDemo\BlazorHybridDemo.slnx -c Debug
```

2) Vue.js-Projekt (MiracleListVue)

- Node.js (empfohlen: Node 18+), NPM oder pnpm installiert
- Im `MiracleListVue`-Ordner:

```powershell
cd MiracleListVue
npm ci
npm run dev         # startet dev server (Vite)
# oder
npm run build       # builds production bundle
```

3) Blazor Hybrid / Static assets

- Bootstrap und andere statische Artefakte werden unter `wwwroot/lib/...` gehalten. Die `README.md` und `.gitignore` sind so eingerichtet, dass die `wwwroot/dist`-Ordner der Blazor-Shared-Projekte (z. B. `BlazorHybridDemo.Shared/wwwroot/lib/bootstrap/dist`) **nicht ignoriert** werden, damit vorgefertigte Dist-Dateien (z. B. Bootstrap) unter Quellkontrolle bleiben.

Du kannst das kontrollieren mit:

```powershell
# prüft ob eine Datei ignoriert wird
git check-ignore -v .\BlazorHybridDemo\BlazorHybridDemo\BlazorHybridDemo.Shared\wwwroot\lib\bootstrap\dist\bootstrap.min.js

# listet ignorierte Dateien
git status --ignored
```

## Beispiele & Demo-Projekte
- `BlazorHybridDemo` — Blazor Hybrid Beispiel mit MAUI
- `MiracleListVue` — Vue3 + Vite Beispielclient mit Tests

## Contributing
- Änderungen sind willkommen. Bitte PRs für fixes oder Aktualisierungen einreichen.
- Wenn du neue externe Libraries bewusst eincheckst (z.B. `wwwroot/lib/...`), dokumentiere sie kurz im PR warum.

## Support / Fragen
- Verweise auf https://net.bettercode.eu und die Veranstaltung (oben) — ich nutze diese Repository für die Demo-Codes. Wenn du spezifische Fragen zu einem Demo-Projekt hast, öffne bitte ein Issue mit einer kurzen Beschreibung.

