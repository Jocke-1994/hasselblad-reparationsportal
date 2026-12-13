# AI-logg

Jag har använt Claude (Anthropic) som hjälpmedel. Här står vad jag använde det till och vad jag själv gjorde eller ändrade.

| Datum | Del | Vad AI gjorde | Vad jag gjorde |
|---|---|---|---|
| 2026-12-01 | Kundfrågor | Bedömde mina tio frågor mot kriterierna (öppna, en sak, svaret ändrar något) och föreslog småfixar i språket. | Skrev alla tio frågor själv och valde vilka som skulle med. |
| 2026-12-03 | Följdfrågor | Bedömde mina följdfrågor och skrev om fem av dem till öppna frågor med minsta möjliga ändring. | Skrev följdfrågorna själv. Omskrivningarna är markerade som AI:ns i mina anteckningar. |
| 2026-12-03 | 01 Företaget | Granskade mitt utkast och pekade på vad som saknades. | Skrev texten om företaget, supporten och intressenterna själv. |
| 2026-12-06 | 01 Företaget | Skrev utkast till personas, problemet i en mening och scope utifrån mitt utkast. Lade in mina källor i texten. | Min text om företaget och supporten står kvar som jag skrev den. Gick igenom personas och scope. |
| 2026-12-06 | 02 Kundfrågor | Kunden hade inte svarat. AI föreslog att göra varje fråga till ett uttalat antagande, och skrev utkast till antagandena och vad de ändrar. | Frågorna är mina. Jag beslutade att gå vidare med antaganden. |
| 2026-12-06 | 03–06 | Skrev utkast till use cases, user stories med acceptanskriterier och missbruksberättelser, teknisk plan (ER-diagram, arkitektur, endpoints, behörighetsmatris, mätvärden) och den klickbara prototypen i HTML. | Gick igenom utkasten och fick varje val förklarat. |
| 2026-12-06 | GitHub Project | Skapade epics och story-issues med fält och sub-issues via `gh`. | Skapade projektet, fälten och iterationerna. Gjorde vyerna och slog på automatiseringarna. |
| 2026-12-07 | 02 Kundfrågor | Formulerade ny fråga 2 (följesedel eller annan koppling mellan paket och ärende). | Ställde frågan till kunden och beslutade prioriteringen utifrån svaret. |
| 2026-12-09 | Del B: skelett | Skrev projektskelettet (lager, EF Core med SQLite, ProblemDetails, React + Vite, testprojekt och CI) och förklarade valen i PR:en. | Gick igenom valen och mergade. |
| 2026-12-11 | Del B: US-4.1 | Skrev inloggningen (Identity, JWT, testkonton, inloggningssida och tester) och förklarade valen i PR:en. | Gick igenom valen och mergade. |
| 2026-12-11 | Del B: US-1.1 | Skrev anmälan (ärende med nummer och historik, API, formulär, kvitto och tester) och förklarade valen i PR:en. | Gick igenom valen och mergade. |
| 2026-12-11 | Del B: US-1.2 | Skrev listan Mina ärenden (API, sida med tomt läge och tester) och förklarade valen i PR:en. | Gick igenom valen och mergade. |
| 2026-12-11 | Del B: US-1.3 | Skrev ärendets sida (API med 404 för andras ärenden, historik, felorsak och tester) och förklarade valen i PR:en. | Gick igenom valen och mergade. |
| 2026-12-11 | Del B: US-2.3 | Skrev sökning på ärendenummer och Mottagen (domänregel, behörighet per verkstad, personalens vy och tester) och förklarade valen i PR:en. | Gick igenom valen och mergade. |
| 2026-12-11 | Kundsvar från Jo | Förde in svaren ordagrant i 02 och listade vad de ändrar, bland annat att A-11 inte stämmer. | Skickade frågorna, tog emot svaren och mergade. |
| 2026-12-12 | Del B: A-11 ändras | Tog bort att nya ärenden hamnar i Göteborg (domän, migrering, sidor och tester) och skrev om UC-2, US-2.1, US-2.2 och US-2.3 efter svaret. | Bestämde att göra det före US-2.1 och gick igenom ändringen. |
| 2026-12-12 | Del B: US-2.1 | Skrev om issue #26 och #27 efter Jos svar och byggde inkorgen (API för koordinatorn, lista äldst först och tester) och förklarade valen i PR:en. | Gick igenom valen och mergade. |
| 2026-12-12 | Del B: US-2.2 | Skrev valet av verkstad (domänregel mot byte efter Mottagen, API, väljare för koordinatorn och tester) och förklarade valen i PR:en. | Gick igenom valen och mergade. |
| 2026-12-12 | Del B: US-3.1 | Skrev verkstadens lista (API med samma filter per verkstad, gemensam listkomponent och tester) och förklarade valen i PR:en. | Gick igenom valen och mergade. |
| 2026-12-12 | Del B: US-3.2 | Skrev statusändringen (tillåtna steg i domänen, API, formulär för teknikern och tester) och förklarade valen i PR:en. | Gick igenom valen och mergade. |
| 2026-12-12 | Del B: US-3.3 | Skrev offerten (regler i domänen, tabell med en offert per ärende, API, formulär för teknikern, visning för kund och personal och tester) och förklarade valen i PR:en. | Gick igenom valen och mergade. |
| 2026-12-12 | Del B: US-1.4 | Skrev kundens svar på offerten (regel i domänen, API bara för kunden, knappar med bekräftelse, tester för MB-3 och MB-4) och förklarade valen i PR:en. | Gick igenom valen och mergade. |
| 2026-12-12 | Del B: US-4.2 | Skrev kontoskapandet (rollen Kund sätts alltid i tjänsten, 409 för upptagen e-post, lösenord minst 12 tecken), sidan Skapa konto och testerna. Förklarade valen i PR:en. | Gick igenom valen och mergade. |
| 2026-12-12 | Del B: MB-5 | Skrev spärren efter fem misslyckade inloggningar inom 15 minuter (per e-post, i minnet, 429 med Retry-After) och testerna. Förklarade valen i PR:en. | Gick igenom valen och mergade. |
| 2026-12-12 | Del B: drift | Skrev Dockerfile, docker compose, render.yaml och flödet för CD i GitHub Actions, och testade imagen lokalt. | Gick igenom valen och mergade. Satte upp Render-kontot själv. |
| 2026-12-12 | Del B: testdata | Skrev 12 påhittade ärenden i alla statusar med historik bakåt i tiden, och tester för dem. | Gick igenom och mergade. |
| 2026-12-12 | Del B: mätvärden | Skrev beräkningen av M-1 och M-2, endpointen och rutorna i inkorgen, och redovisningen i README. | Gick igenom definitionerna och resultatet och mergade. |
| 2026-12-13 | Del B: säkerhet | Skrev docs/sakerhet.md utifrån koden och testerna. Körde curl-genomgången av appen i drift med frågorna från vecka 3, hittade G-1 (massanrop) och G-2 (säkerhetsrubriker), och skrev röda tester och lagningar för dem (PR #79). | Bad om genomgången och lagningarna, gick igenom fynden och valen och mergade. |
| 2026-12-12 | Del B: reflektion | Skrev ett utkast till docs/reflektion utifrån valen i PR:erna och kundsvaren. Gav sedan synpunkter på min omskrivning och förde in rättelserna. | Skrev om utkastet med egna ord och tog bort AI-texten. |

## Vad jag tar med mig

- Kundens svar kom inte i tid. Att skriva antagandena som egna rader (A-1 … A-10), med vad de påverkar, gör att jag vet exakt vad som ska ändras när svaren kommer.
- Allt i Del A ska gå att spåra: story → use case → vy i prototypen → issue. Id:na (US-x.y, UC-x, V-x, MB-x) är det som håller ihop det.
