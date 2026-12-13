# Säkerhet

Vad portalen skyddar, hur, och vilket test som visar att det fungerar. Missbruksberättelserna MB-1 … MB-5 står i [04 User stories](04-user-stories.md), och behörighetsmatrisen i [06 Teknisk plan](06-teknisk-plan.md).

## Vad som ska skyddas

- **Kundens ärenden.** Namn, kamera, serienummer, felbeskrivning och offertens belopp. En kund ska bara se sina egna.
- **Verkstädernas ärenden från varandra.** Servicepartnerna är fristående företag och kan vara konkurrenter. En verkstad ska bara se de ärenden som koordinatorn har gett den.
- **Offerten.** Bara kunden kan godkänna eller neka, och bara teknikern på rätt verkstad kan skriva den. Ingen kan ändra beloppet efteråt.

## Fem lager

| # | Lager | Hur | Var i koden |
|---|---|---|---|
| 1 | **Inloggning** | ASP.NET Core Identity sparar lösenorden hashade. Lösenordet ska vara minst 12 tecken, inga andra regler: längd skyddar bättre än krav på siffror och tecken, som får folk att välja `Sommar2026!`. | `Infrastructure/DependencyInjection.cs` |
| 2 | **Token** | Efter inloggning får klienten en JWT som är giltig i 60 minuter. API:t kontrollerar signaturen, utfärdare, mottagare och tiden vid varje anrop. Token bär `sub` (användaren), `role` och för tekniker `verkstad`. | `Infrastructure/Auth/TokenUtfardare.cs`, `Api/Program.cs` |
| 3 | **Roller** | Varje endpoint har `[Authorize(Roles = …)]` enligt behörighetsmatrisen. Fel roll ger 403. | `Api/Controllers/*` |
| 4 | **Dataavgränsning** | Vem som frågar tas alltid från token, aldrig från anropet. Kundens frågor filtreras på `KundId`, teknikerns på `VerkstadId` (metoden `Synliga`). Ett ärende utanför det man får se behandlas som om det inte fanns: **404, inte 403**, så att ett gissat id inte avslöjar att ärendet finns. | `Infrastructure/Arenden/ArendeLager.cs` |
| 5 | **Domänregler** | Statusbyten följer en fast ordning i `Arende`, så API:t säger nej (409) till hopp som Felsökning → Avslutad, vem som än anropar. Kundens svar på offerten tar bara emot ja eller nej, så ett belopp i anropet ignoreras. | `Domain/Arende.cs` |

## Missbruksberättelser → skydd → test

Alla tester körs i CI vid varje PR, mot API:t med en riktig databas (integrationstester) eller direkt mot klassen (enhetstester).

| MB | Försök | Skydd | Svar | Test |
|---|---|---|---|---|
| **MB-1** | Kund läser en annan kunds ärende genom att byta id | Filter på `KundId` från token | 404, och listan visar bara egna ärenden | `ArendetsSidaTester.Annan_kunds_arende_ger_404_som_ett_som_inte_finns`, `MinaArendenTester.Andra_kunders_arenden_syns_inte` |
| **MB-2** | Tekniker läser, söker, ändrar status eller skriver offert på en annan verkstads ärende | Filter på `VerkstadId` från token, i lista, sökning, status och offert | 404, och ingenting ändras | `VerkstadensArendenTester`, `MottagenTester`, `StatusTester.Tekniker_pa_annan_verkstad_far_404_och_inget_andras`, `OffertTester` |
| **MB-3** | Kund ändrar status eller sänker beloppet via API:t | Statusändring bara för Tekniker. Svaret på offerten har bara fältet `godkann` | 403 på status, beloppet ignoreras | `OffertSvarTester.MB3_kund_far_403_pa_statusandring`, `OffertSvarTester.MB3_kund_som_skickar_nytt_belopp_far_det_ignorerat` |
| **MB-4** | Tekniker godkänner sin egen offert | Svar på offert bara för Kund | 403, offerten är obesvarad | `OffertSvarTester.MB4_personal_far_403_och_offerten_ar_obesvarad` |
| **MB-5** | Gissa lösenord på en känd e-post | Fem misslyckade försök inom 15 minuter spärrar e-postadressen. En okänd e-post spärras på samma sätt, så svaret avslöjar inte vilka konton som finns | 429 med `Retry-After`, även med rätt lösenord | `GissaLosenordTester`, `InloggningsgransTester` |

## Hemligheter

| Hemlighet | Lokalt | I drift | I repot |
|---|---|---|---|
| JWT-nyckeln | `dotnet user-secrets` (i användarprofilen) | Render slumpar fram den (`generateValue` i `render.yaml`) och sparar den hos sig | Nej |
| Adressen som startar en driftsättning | – | GitHub-hemligheten `RENDER_DEPLOY_HOOK` | Nej |
| Testkontonas lösenord | – | – | Ja, med flit: de är påhittade och står i README så att läraren kan logga in |

## Övrigt

- **Felmeddelanden.** Okända fel blir `ProblemDetails` (500) utan stacktrace, så att interna detaljer inte läcker.
- **SQL-injektion.** All databasåtkomst går via EF Core, som skickar värden som parametrar.
- **XSS.** React visar text som text. Ingenting renderas som rå HTML.
- **Containern** körs som användaren `app`, inte som root.
- **HTTPS** sköts av Render framför appen.

## Kända brister och nästa version

| Brist | Varför den finns | Nästa steg |
|---|---|---|
| Spärren mot lösenordsgissning ligger i minnet | Räcker för en instans. Den nollställs när appen startar om och delas inte mellan flera instanser. | Lägg den i databasen eller i en delad cache. |
| Token sparas i `sessionStorage` | Enkelt och försvinner när fliken stängs. Men ett XSS-fel skulle kunna läsa den. | En `HttpOnly`-cookie med skydd mot CSRF. |
| Ingen utloggning på servern | En JWT gäller tills den går ut, efter högst 60 minuter. | Kortare token och en refresh-token som kan återkallas. |
| Ingen verifiering av e-post vid nytt konto | Fanns inte i någon Must-story. | Bekräftelsemejl innan kontot kan användas. |
| Databasen nollställs vid varje driftsättning | Gratisnivån på Render har ingen disk. Okej för en demo med påhittad data. | En riktig databas med backup innan riktiga kunder. |
