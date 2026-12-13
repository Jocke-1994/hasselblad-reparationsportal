# Reparationsportal

Skoluppgift (Kunskapskontroll 1). Fiktivt case inspirerat av Hasselblad, byggt på offentlig information. Företaget har inte beställt något, och all data är påhittad.

## Del A: Förstå kunden

Kunden hade inte svarat på kundfrågorna vid inlämningen. Lösningen bygger därför på uttalade antaganden (A-1 … A-10), som står i [02 Kundfrågor](docs/02-kundfragor.md) tillsammans med vad varje antagande påverkar.

**Spårbarhet:** varje user story (US-x.y) hänvisar till ett use case (UC-x), en vy i prototypen (V-x) och en issue i GitHub Project.


1. [Företaget](docs/01-foretaget.md)
2. [Kundfrågor](docs/02-kundfragor.md)
3. [Use cases](docs/03-use-cases.md)
4. [User stories](docs/04-user-stories.md)
5. [Design](docs/05-design/README.md)
6. [Teknisk plan](docs/06-teknisk-plan.md)

- [AI-logg](docs/ai-logg.md)
- [Skärmdumpar av boardet](docs/board/README.md)
- **[Klickbar prototyp](https://jocke-1994.github.io/hasselblad-reparationsportal/05-design/prototyp/)** (huvudflödet för varje roll beskrivs i [05 Design](docs/05-design/README.md))
- [GitHub Project](https://github.com/users/Jocke-1994/projects/11). Fältet för ärendetyp heter `Typ`, eftersom GitHub reserverar namnet `Type`.

## Del B: Bygg och leverera

**[Appen i drift](https://hasselblad-reparationsportal.onrender.com)** (Render, gratisnivån: första anropet efter 15 minuter utan trafik tar runt en halv minut). Logga in med ett av [testkontona](#testkonton).

[Säkerhet](docs/sakerhet.md): vad som skyddas, hur, och vilket test som visar det (MB-1 … MB-5).

### Köra lokalt

Kräver .NET 10 SDK och Node 24.

Första gången: sätt nyckeln som signerar inloggningarna. Den sparas i din användarprofil, inte i repot.

```bash
dotnet user-secrets set "Jwt:Nyckel" "<minst 32 slumpade tecken>" --project src/Reparationsportal.Api
```

```bash
# API:t (http://localhost:5162). Databasen skapas och migreras vid start, och testkontona läggs in.
dotnet run --project src/Reparationsportal.Api

# Frontend (http://localhost:5173), i ett eget fönster. /api skickas vidare till API:t.
cd frontend
npm install
npm run dev
```

Tester: `dotnet test`

### Köra i Docker

Samma image som driftsätts: API:t serverar den byggda frontenden, så allt finns på en adress.

```bash
# .env (ignoreras av git):  JWT_NYCKEL=<minst 32 slumpade tecken>
docker compose up --build
# http://localhost:8080
```

### Driftsättning

- **Var:** Render, gratisnivån, som en Docker-tjänst (`render.yaml`). Databasen är en SQLite-fil i containern, så den nollställs vid varje driftsättning, och testkontona läggs in igen vid start. På gratisnivån somnar appen efter 15 minuter utan trafik, och första anropet tar då runt en halv minut.
- **CI** (`ci.yml`) bygger och testar backend, frontend och Docker-imagen i varje PR.
- **CD** (`deploy.yml`): när CI är grön på main startar GitHub Actions en driftsättning på Render och väntar tills den nya versionen svarar på `/api/halsa`.
- **Hemligheter:** JWT-nyckeln slumpas fram av Render och finns bara där. Adressen för att starta en driftsättning är en hemlighet i GitHub (`RENDER_DEPLOY_HOOK`). Inget av dem finns i repot.

### Testkonton

Alla konton är påhittade och har lösenordet `Testkonto-2026!`.

| Roll | E-post | Namn |
|---|---|---|
| Kund | elin@exempel.se | Elin Bergström |
| Kund | kalle@exempel.se | Kalle Nyström |
| Kund | nora@exempel.se | Nora Lund |
| Kund | oskar@exempel.se | Oskar Ek |
| Tekniker, Göteborg | ahmed@exempel.se | Ahmed Karimi |
| Tekniker, Partner Stockholm | sara.partner@exempel.se | Sara Holm |
| Koordinator | jo@exempel.se | Jo Lindqvist |

### Testdata

När appen startar med en tom databas läggs 12 påhittade ärenden in (`Testarenden.cs`), med historik bakåt i tiden från starten. Alla statusar finns: två i koordinatorns inkorg, ett som väntar på paketet, ett på varje steg hos verkstaden, offerter som väntar och som är besvarade, och två avslutade. Ärendena skapas med domänens egna metoder, så de följer samma regler som riktiga ärenden. Integrationstesterna lägger inte in dem, eftersom de skapar sina egna.

### Mätvärden

De två mätvärdena från Del A (06) räknas ur databasen av `GET /api/matvarden` och visas för koordinatorn längst ner i inkorgen.

| # | Mätvärde | Mål | Resultat 2026-12-12 | Når målet? |
|---|---|---|---|---|
| M-1 | Median från *Mottagen* till *Offert skickad* | högst 3 arbetsdagar (i dag cirka 10) | **2 arbetsdagar** (7 ärenden) | Ja |
| M-2 | Andel offerter som besvaras inom 48 timmar | minst 80 % | **57 %** (4 av 7) | Nej |

**Så räknas de**
- **M-1:** den första *Mottagen* och den första *Offert skickad* i varje ärendes historik. Arbetsdagar är måndag–fredag på svenska datum, och helgdagar räknas inte bort.
- **M-2:** alla besvarade offerter, plus obesvarade som är äldre än 48 timmar och alltså redan är för sena. En obesvarad offert som är yngre kan fortfarande hinna, så den räknas inte än.

**Vad resultatet säger:** siffrorna kommer från testdatan (`Testarenden.cs`), inte från riktiga kunder. De visar att mätningen fungerar och att den räknar rätt, men de säger inget om hur portalen påverkar Hasselblads riktiga ledtider. Tiderna i testdatan räknas bakåt från när appen startar, så M-1 kan skilja en arbetsdag beroende på vilken veckodag appen startar. Efter införandet ska M-1 jämföras med dagens cirka 10 arbetsdagar och M-2 följas varje vecka. M-2 under målet säger då att kunderna behöver en påminnelse om offerten, och den hör till notiserna (US-1.6).

### Struktur

| Mapp | Innehåll |
|---|---|
| `src/Reparationsportal.Api` | Controllers, start och konfiguration. Ingen logik. |
| `src/Reparationsportal.Application` | Tjänster, validering och behörighet per ärende. |
| `src/Reparationsportal.Domain` | Entiteter och statusregler. Beror inte på något annat lager. |
| `src/Reparationsportal.Infrastructure` | EF Core, migreringar och testdata. |
| `tests/Reparationsportal.UnitTests` | Enhetstester av domänen och tjänsterna. |
| `tests/Reparationsportal.IntegrationTests` | Hela API:t i minnet med WebApplicationFactory. |
| `frontend` | React + Vite (TypeScript). |
