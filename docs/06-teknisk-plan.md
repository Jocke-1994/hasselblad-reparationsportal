# 06 Teknisk plan

Planen för Del B. Den bygger på storyerna i [04 User stories](04-user-stories.md) och antagandena i [02 Kundfrågor](02-kundfragor.md).

## Domänmodell (ER-diagram)

```mermaid
erDiagram
    ANVANDARE ||--o{ ARENDE : "äger (kund)"
    VERKSTAD ||--o{ ANVANDARE : "har tekniker"
    VERKSTAD |o--o{ ARENDE : "tilldelas"
    ARENDE ||--o{ STATUSHANDELSE : "har historik"
    ARENDE ||--o| OFFERT : "har högst en"
    ANVANDARE ||--o{ STATUSHANDELSE : "ändrade"

    ANVANDARE {
        guid Id PK
        string Epost "unik"
        string LosenordHash
        string Namn
        enum Roll "Kund | Tekniker | Koordinator"
        guid VerkstadId FK "bara för Tekniker"
    }
    VERKSTAD {
        guid Id PK
        string Namn "t.ex. Göteborg, Partner Stockholm"
        bool ArPartner
    }
    ARENDE {
        guid Id PK
        string Arendenummer "t.ex. R-2026-0042"
        guid KundId FK
        guid VerkstadId FK "tom tills koordinatorn valt"
        string Modell
        string Serienummer
        string Felbeskrivning
        bool Garanti
        date Inkopsdatum "krävs om Garanti"
        string Felorsak "skrivs av tekniker"
        enum Status
        datetime Skapad
    }
    STATUSHANDELSE {
        guid Id PK
        guid ArendeId FK
        enum Status
        string Kommentar
        guid AndradAv FK
        datetime Tid
    }
    OFFERT {
        guid Id PK
        guid ArendeId FK "unik"
        string Atgard
        int BeloppKr "hela kronor, >= 0"
        int BeraknadeDagar "1-365 arbetsdagar"
        bool Garanti "teknikerns bedömning, ger 0 kr"
        datetime Skickad
        enum Svar "Obesvarad | Godkand | Nekad"
        datetime Besvarad
    }
```

**Status** (enum): `Anmald`, `Mottagen`, `Felsokning`, `OffertSkickad`, `UnderReparation`, `KlarForRetur`, `Avslutad`. Tillåtna steg står i statusdiagrammet i [03 Use cases](03-use-cases.md#ärendets-statusar). Reglerna ligger i domänen (en metod på `Arende`), inte i controllern, så att de går att enhetstesta.

**Varför så här:**

- Ett ärende har en kamera (A-5), så kameran är fält på ärendet och ingen egen tabell.
- Tekniker i Göteborg och hos partner är samma roll med olika verkstad (A-8). Därför räcker en `VerkstadId` på användaren för att avgöra vad teknikern får se.
- Ett nytt ärende har ingen `VerkstadId`. Koordinatorn väljer verkstad innan kunden skickar kameran (svaret 2026-12-11 i 02, ersätter A-11). Ett ärende utan verkstad syns bara för koordinatorn, och det går inte att markera mottaget eftersom kunden inte har fått någon adress.
- Historiken är en egen tabell, så att kunden ser varje steg (US-1.3) och mätvärdena kan räknas fram ur den.

## Arkitektur

```mermaid
flowchart LR
    subgraph Webbläsare
        R["React + Vite (TypeScript)<br/>vyer V-1–V-8"]
    end
    subgraph API[".NET 10 Web API"]
        C["Controllers<br/>(tunna: tar emot DTO:er, svarar)"]
        S["Application<br/>tjänster, validering, behörighet per ärende"]
        D["Domän<br/>Arende, Offert, statusregler"]
        I["Infrastruktur<br/>EF Core, migreringar"]
    end
    DB[("SQLite lokalt<br/>PostgreSQL i drift")]

    R -- "HTTPS, JSON, JWT" --> C
    C --> S --> D
    S --> I --> DB
```

- **Lager:** Controllers → Application → Domain, och Infrastructure för databasen. Controllers innehåller ingen logik.
- **DTO:er** in och ut. Entiteterna skickas aldrig direkt, så att t.ex. `KundId` eller `LosenordHash` aldrig läcker.
- **Validering** med data annotations eller FluentValidation på inkommande DTO:er. Felen kommer som `ProblemDetails` (400).
- **Inloggning:** JWT med rollen och (för tekniker) verkstaden som claims.
- **Behörighet:** rollen kontrolleras med `[Authorize(Roles = …)]`. Att ett ärende tillhör rätt kund eller verkstad kontrolleras i Application. Ett ärende man inte får se ger **404**, inte 403, så att ingen kan ta reda på vilka id:n som finns (MB-1, MB-2).
- **Drift:** Docker-image som byggs och testas i GitHub Actions och driftsätts på en publik adress (Del B).

## API-endpoints

| Metod | Endpoint | Roll | Story | Svar vid fel |
|---|---|---|---|---|
| POST | `/api/auth/registrera` | Ingen (anonym) | US-4.2 | 400, 409 |
| POST | `/api/auth/logga-in` | Ingen (anonym) | US-4.1, MB-5 | 401, 429 |
| GET | `/api/arenden/mina` | Kund | US-1.2, MB-1 | 401 |
| POST | `/api/arenden` | Kund | US-1.1 | 400, 401, 403 |
| GET | `/api/arenden/{id}` | Kund (egna), Tekniker (verkstadens), Koordinator (alla) | US-1.3, MB-1, MB-2 | 401, 404 |
| POST | `/api/arenden/{id}/offert/svar` | Kund (egna) | US-1.4, MB-3, MB-4 | 400, 403, 404, 409 |
| GET | `/api/arenden/inkorg` (anmälda utan verkstad, äldst först) | Koordinator | US-2.1 | 401, 403 |
| GET | `/api/arenden?status=&verkstadId=` | Koordinator | US-2.4 | 401, 403 |
| GET | `/api/arenden/vantande-offerter` (sorterad, längst väntan först) | Koordinator | US-2.5 | 401, 403 |
| POST | `/api/arenden/{id}/mottagen` | Tekniker (verkstadens), Koordinator | US-2.3, MB-2 | 403, 404, 409 |
| PUT | `/api/arenden/{id}/verkstad` | Koordinator | US-2.2 | 400, 403, 404, 409 |
| GET | `/api/verkstader` | Koordinator | US-2.2 | 401, 403 |
| GET | `/api/matvarden` (M-1 och M-2) | Koordinator | Mätvärden | 401, 403 |
| GET | `/api/verkstad/arenden` (pågående, äldst först) och `?nummer=` (sökning) | Tekniker (verkstadens), Koordinator (alla, reserv enligt A-1) | US-3.1, US-2.3, MB-2 | 401, 403 |
| GET | `/api/arenden/{id}/foljesedel` | Kund (egna) | US-1.9, MB-1 | 401, 404, 409 |
| POST | `/api/arenden/{id}/status` | Tekniker (verkstadens) | US-3.2, MB-2, MB-3 | 400, 403, 404, 409 |
| POST | `/api/arenden/{id}/offert` | Tekniker (verkstadens) | US-3.3, MB-2 | 400, 403, 404, 409 |

409 betyder att ärendet har fel status för åtgärden, till exempel en offert som redan är besvarad.

## Behörighetsmatris

**Vad varje roll får göra:**

| Åtgärd | Kund | Tekniker | Koordinator |
|---|---|---|---|
| Skapa konto | ✅ (bara som Kund) | ❌ | ❌ |
| Anmäla reparation | ✅ | ❌ | ❌ |
| Se ett ärende | ✅ egna | ✅ verkstadens | ✅ alla |
| Lista ärenden | ✅ egna | ✅ verkstadens | ✅ alla, med filter |
| Markera mottagen | ❌ | ✅ verkstadens, status *Anmäld* | ✅ (reserv, A-1), om ärendet har en verkstad |
| Fördela till verkstad | ❌ | ❌ | ✅ |
| Skriva ut följesedel | ✅ egna, status *Anmäld* | ❌ | ❌ |
| Ändra status | ❌ | ✅ verkstadens, bara tillåtna steg | ❌ (Won't i v1) |
| Skriva offert | ❌ | ✅ verkstadens | ❌ |
| Godkänna eller neka offert | ✅ egna | ❌ (MB-4) | ❌ |
| Se väntande offerter | ❌ | ❌ | ✅ |

**Vilken data varje roll ser:**

| Data | Kund | Tekniker | Koordinator |
|---|---|---|---|
| Kamera, serienummer, felbeskrivning | Egna ärenden | Verkstadens ärenden | Alla |
| Status och historik | Egna ärenden (kommentarer, inte vem som ändrade) | Verkstadens ärenden | Alla |
| Felorsak och offert | Egna ärenden | Verkstadens ärenden | Alla |
| Kundens namn och e-post | Sitt eget | Namn på verkstadens ärenden, **inte** e-post | Alla |
| Kundens andra ärenden | Ja (egna) | ❌ | Ja |
| Vilken verkstad ärendet ligger på | ❌ (ser bara status) | Sin egen | Alla |
| Andra användares konton | ❌ | ❌ | ❌ (ingen användaradmin i v1) |

Allt som inte står som tillåtet ger 401 (inte inloggad), 403 (fel roll) eller 404 (rätt roll men inte ditt ärende).

## Mätvärden

Två mätvärden som visar om portalen hjälper kunden, som i vecka 2. Båda kan räknas fram ur databasen, eftersom varje statusändring sparas med tid.

| # | Mätvärde | Hur det mäts | Mål | Varför |
|---|---|---|---|---|
| M-1 | **Tid från mottagen kamera till skickad offert** (median i dagar) | Tid mellan *Mottagen* och *Offert skickad* i statushistoriken | I dag cirka 10 arbetsdagar från att paketet kommit. Mål: 3 arbetsdagar (svaret 2026-12-11 i 02). | Kunden står utan sitt arbetsverktyg. Det är den väntan kunden frågar om. |
| M-2 | **Andel offerter som besvaras inom 48 timmar** | `Besvarad − Skickad` på offerterna | Minst 80 % | Visar att kunden faktiskt hittar och kan svara på offerten i portalen i stället för att mejla. |

Problemet i caset är mejlen "finns det något nytt?". De går inte att mäta i portalen, eftersom de kommer till supportens mejl. Antalet statusmejl per vecka före och efter är det bästa beviset. I dag är det cirka 40 i veckan, de flesta "var är min kamera?" (svaret 2026-12-11 i 02), så det är siffran att jämföra med efter införandet. M-1 och M-2 går att mäta från dag ett.

I Del B mäts båda med testdata av `GET /api/matvarden` (bara koordinatorn), och resultatet redovisas i README (krav för VG).
