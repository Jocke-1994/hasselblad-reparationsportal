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

## Egen genomgång av appen i drift (13 december 2026)

Gjord med curl mot `https://hasselblad-reparationsportal.onrender.com`, med de sex frågorna från vecka 3. Kommandona nedan använder `$U` för adressen och `$ELIN`, `$AHMED` … för en token från `POST /api/auth/logga-in` med respektive testkonto.

| # | Fråga | Försök | Resultat |
|---|---|---|---|
| 1 | Gäller avgränsningen också ett enskilt ärende? | `curl $U/api/arenden/<Noras id> -H "Authorization: Bearer $ELIN"` | 404. Håller (MB-1) |
| 1 | | `curl $U/api/arenden/<Saras id> -H "Authorization: Bearer $AHMED"`, och `POST …/status` på samma ärende | 404 på båda. Håller (MB-2) |
| 1 | | Samma anrop utan token, med en token där `role` bytts till Koordinator, och med `alg: none` | 401 på alla tre. Håller |
| 2 | Går det att skicka fält som formuläret inte visar? | `curl -X POST $U/api/arenden -H "Authorization: Bearer $ELIN" -d '{…, "status":"Avslutad", "kundId":"…", "verkstadId":"…"}'` | Ärendet blev Elins, med status Anmäld och utan verkstad. De extra fälten ignorerades. Håller |
| 2 | | `curl -X POST $U/api/arenden/<id>/status -H "Authorization: Bearer $NORA" -d '{"status":"Avslutad"}'` | 403. Håller (MB-3) |
| 3 | Vad händer med en konstig sökning? | `curl "$U/api/verkstad/arenden?nummer=%25"`, med `'`, och med 5 000 tecken | Tom lista (200). Håller |
| 3 | | `?nummer=' OR 1=1--` | 403 från Cloudflare framför Render. Anropet når aldrig appen |
| 4 | Vad berättar felmeddelandena? | Okänd adress, ogiltigt id, fel lösenord | `ProblemDetails` utan stacktrace. Okänd e-post och fel lösenord ger samma svar. Håller |
| 4 | | Trasig JSON | 400 med parserns felmeddelande och parameternamnet `dto`. Ingen stacktrace, men mer än nödvändigt. **Känd brist**, se nedan |
| 4 | | `curl -I $U/api/halsa` | **Inga säkerhetsrubriker.** Sidan kunde bäddas in i en annan sajt (clickjacking). **Hål G-2** |
| 5 | Vilka webbplatser får anropa API:t från en webbläsare? | `curl -X OPTIONS … -H "Origin: https://ond.example"` | Inga `Access-Control`-rubriker, så webbläsaren stoppar andra webbplatser. Håller |
| 6 | Vad händer vid massanrop? | 60 sökningar i rad med Ahmeds token | 60 × 200. **Ingen gräns. Hål G-1** |
| 6 | | 6 inloggningar med samma okända e-post | 401 × 5, sedan 429. Håller (MB-5) |

### Det som lagades (PR #79)

Med rytmen från vecka 3: ett test som visar hålet och blir rött, den minsta lagningen, sedan alla tester gröna. En commit per hål. Testerna finns i `SakerhetsgranskningTester` och är märkta `[Trait("Abuse", "G-1")]` och `G-2`.

| Hål | Lagning | Test |
|---|---|---|
| **G-1** Massanrop | ASP.NET Cores rate limiter: 100 anrop per minut per inloggad användare (räknat på `sub` i token), sedan 429 med `Retry-After`. Per användare och inte per IP, eftersom appen ligger bakom en proxy där alla kan se ut att ha samma adress. | `Massanrop_nekas_med_429_och_galler_per_anvandare` |
| **G-2** Säkerhetsrubriker | `X-Content-Type-Options: nosniff`, `X-Frame-Options: DENY`, `Content-Security-Policy: frame-ancestors 'none'` och `Referrer-Policy: no-referrer` på varje svar, också på fel och på frontenden. | `Varje_svar_har_sakerhetsrubriker` |

## Kända brister och nästa version

| Brist | Varför den finns | Nästa steg |
|---|---|---|
| Ingen full Content-Security-Policy för skript och stilar | Bara `frame-ancestors` är satt. En full policy kräver att allt frontenden laddar gås igenom, och det hanns inte. | En CSP med `script-src 'self'` och test i webbläsaren. |
| Trasig JSON ger parserns felmeddelande | Standardbeteendet i ASP.NET Core. Ingen stacktrace, men det visar parameternamn. | Ett eget, kort felmeddelande för 400. |
| Anrop utan inloggning har ingen allmän gräns | Inloggningen har sin egen spärr (MB-5), men att skapa konton har ingen. | En gräns per IP för `registrera`, eller en CAPTCHA. |
| Spärren mot lösenordsgissning ligger i minnet | Räcker för en instans. Den nollställs när appen startar om och delas inte mellan flera instanser. | Lägg den i databasen eller i en delad cache. |
| Token sparas i `sessionStorage` | Enkelt och försvinner när fliken stängs. Men ett XSS-fel skulle kunna läsa den. | En `HttpOnly`-cookie med skydd mot CSRF. |
| Ingen utloggning på servern | En JWT gäller tills den går ut, efter högst 60 minuter. | Kortare token och en refresh-token som kan återkallas. |
| Ingen verifiering av e-post vid nytt konto | Fanns inte i någon Must-story. | Bekräftelsemejl innan kontot kan användas. |
| Databasen nollställs vid varje driftsättning | Gratisnivån på Render har ingen disk. Okej för en demo med påhittad data. | En riktig databas med backup innan riktiga kunder. |
