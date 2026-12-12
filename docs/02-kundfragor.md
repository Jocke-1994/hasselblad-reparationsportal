# 02 Kundfrågor

Frågorna postades på Learnpoint ("Case: Hasselblad") före deadline onsdag 2 december. **Kunden hade inte svarat när Del A lämnades in (6 december)**, och frågestunden fredag 4 december blev inte av.

Därför har varje fråga ett **antagande**: det svar jag tror är rimligast utifrån caset och offentlig information om hur kameraservice brukar fungera. Lösningen bygger på antagandena, och varje rad säger vad antagandet ändrar. Kommer ett riktigt svar som säger något annat, ändras de delar som står i kolumnen "Påverkar".

Antagandena har id (A-1 … A-10) så att use cases, user stories och teknisk plan kan hänvisa till dem.

## Frågor, antaganden och vad de ändrar

| #   | Fråga                                                                                                                                                   | Antagande                                                                                                                                                                       | Svar                                                                                                                                              | Vad det ändrar                                                                                                    | Påverkar                          |
| --- | ------------------------------------------------------------------------------------------------------------------------------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------- | ----------------------------------------------------------------------------------------------------------------- | --------------------------------- |
| 1   | Hur får teknikern kameran?                                                                                                                              | **A-1:** Kunden skickar kameran själv efter anmälan. Koordinatorn markerar ärendet *Mottagen* när paketet kommit.                                                               | "Kunden skickar kameran till oss. Frakt ingår inte i systemet: teknikern markerar "Mottagen" när den kommer fram."                                | Statusen *Mottagen* finns. Fraktbokning är **Won't**.                                                             | UC-2, US-2.3, US-2.6              |
| 2   | Vad behöver en tekniker för att kunna hantera en serviceanmälan?                                                                                        | **A-2:** Modell, serienummer, felbeskrivning, om kunden tror att det är garanti (med inköpsdatum) och kundens kontaktuppgifter.                                                 | "Modell, serienummer, kundens felbeskrivning och köpdatum, för att se om det är garanti."                                                         | Fälten i anmälan och i domänmodellen.                                                                             | UC-1, US-1.1, 06                  |
| 3   | När ska en offert gå ut?                                                                                                                                | **A-3:** Efter felsökningen och innan reparationen börjar. Ingen reparation utan godkänd offert.                                                                                | "När teknikern har undersökt kameran. Kunden ska alltid få och godkänna en offert innan reparationen börjar, även när garantin gäller (då 0 kr)." | Statusordningen: *Felsökning → Offert skickad → Godkänd → Under reparation*.                                      | UC-3, UC-4, US-3.3                |
| 4   | Vad händer när offerten inte godkänns, oavsett om kunden säger nej eller inte svarar?                                                                   | **A-4:** Nej: kameran skickas tillbaka oreparerad och ärendet avslutas som *Nekad*. Inget svar: koordinatorn ser offerter som väntat mer än 14 dagar och påminner kunden.       | "Avböjd: kameran skickas tillbaka utan reparation. Inget svar på 14 dagar: koordinatorn ser det i en lista och kontaktar kunden."                 | Alternativa flöden i UC-4. Listan över gamla offerter (Should).                                                   | UC-4, US-1.4, US-2.5              |
| 5   | Om kunden har flera trasiga enheter, måste flera ärenden göras eller kan man göra ett ärende med flera?                                                 | **A-5:** Ett ärende per enhet (serienummer). Kunden kan ha flera ärenden samtidigt.                                                                                             | "Ett ärende per kamera eller objektiv. Kunden kan skapa flera ärenden på en gång."                                                                | Enklare modell: ett ärende har en kamera. Att samla flera enheter i ett ärende är **Won't** i den här versionen.  | 06 (domänmodell)                  |
| 6   | Vad är det för typer av frågor som kunder hör av sig om?                                                                                                | **A-6:** Mest *var är kameran*, *vad är fel* och *vad kostar det*, alltså samma tre saker som står i caset.                                                                     | ""Var är kameran?", "Vad kostar det?" och "När får jag tillbaka den?". Det är de frågorna portalen ska svara på."                                 | Ärendesidan visar status, felbeskrivning från teknikern och offert. Det är Must.                                  | UC-5, US-1.2, US-1.3              |
| 7   | Vad har en servicepartner tillgång till?                                                                                                                | **A-7:** Bara ärenden som koordinatorn tilldelat partnerns verkstad. Partnern ser kameran och felbeskrivningen, men inte kundens andra ärenden eller andra verkstäders ärenden. | "En servicepartner ser bara de ärenden vi skickat till den."                                                                                      | En egen rad i behörighetsmatrisen. Missbruksberättelse MB-2.                                                      | 06, MB-2                          |
| 8   | Vad har en tekniker i Göteborg tillgång till?                                                                                                           | **A-8:** Samma som en partner, fast för verkstaden i Göteborg. En tekniker hör alltid till en verkstad och ser verkstadens ärenden.                                             | "Tekniker i Göteborg ser alla ärenden som ligger i Göteborg."                                                                                     | Servicetekniker och servicepartner blir samma roll (**Tekniker**) med en verkstad. Skillnaden är vilken verkstad. | 06, US-3.1                        |
| 9   | "Vi skickar ärendet till verkstaden i Göteborg eller till en servicepartner": vem avgör, och vad avgör om man skickar ärendet till Göteborg eller inte? | **A-9:** Koordinatorn (Jo) avgör för varje ärende, utifrån modell och kö. Systemet föreslår inget själv.                                                                        | "Koordinatorn avgör. Regeln: Göteborg tar alla modeller, en servicepartner tar bara äldre och enklare modeller."                                  | Use caset *Fördela ärende* hör till koordinatorn. Automatisk fördelning är **Won't**.                             | UC-2, US-2.2                      |
| 10  | Vad är viktigast för dig med portalen?                                                                                                                  | **A-10:** Att kunden själv ser status och offert utan att behöva mejla och fråga.                                                                                               | "Att kunden själv kan se status och godkänna offerten, så att mejlen "finns det något nytt?" slutar."                                             | Det styr MoSCoW: allt som behövs för att kunden ska kunna följa ett ärende och svara på offerten är Must.         | 04 (prioritering), 06 (mätvärden) |

## Följdfrågor som inte hann ställas

Frågestunden blev inte av. De här frågorna står kvar till kunden och tas upp när det går:

1. ~~Om ni bara hann få en sak på plats i portalen, vad skulle det vara?~~ Besvarad i fråga 10.
2. Vad ska absolut inte vara med i portalen?
3. ~~Vilka steg går ett ärende igenom, från anmälan till att kameran är tillbaka hos kunden?~~ Besvarad i fråga 1, 3 och 4.
4. ~~Vem får ändra status på ett ärende?~~ Besvarad i fråga 1 och 8 (teknikern, koordinatorn som reserv).
5. ~~Hur ska kunden bli uppdaterad?~~ Besvarad 2026-12-11 (notis i ärendet, mejl är Could).
6. ~~Hur många mejl om status får ni i veckan i dag?~~ Besvarad 2026-12-11 (ungefär 40).
7. ~~Hur lång tid tar det i dag från att kameran kommer in till att offerten går ut?~~ Besvarad 2026-12-11 (ungefär 10 arbetsdagar).
8. ~~Vad skiljer en garantireparation från en vanlig reparation?~~ Besvarad i fråga 3 (offert på 0 kr).

Fråga 5–7 skickades till Jo 2026-12-09 och besvarades 2026-12-11, se "Till Jo" nedan. Fråga 6 och 7 behövs för att få ett utgångsläge till mätvärdena i [06 Teknisk plan](06-teknisk-plan.md).

## Om svaren kommer

När kunden svarar fylls kolumnen **Svar** i. Om ett svar går emot antagandet ändras de delar som står under **Påverkar**, och ändringen noteras här med datum.

Nya frågor:
1. Hur skickar kunden den till verkstan, paket med följesedel eller på ett annat sätt?
2. När kunden har skapat ett ärende, ska portalen ta fram en följesedel som läggs i paketet, eller kopplar ni paketet till ärendet på något annat sätt? *(Om portalen ska ta fram följesedeln blir det en ny user story med prioritet Should.)*
   **Svar (2026-12-07):** "Ärendenumret är kopplingen. När kunden skapat ett ärende visar portalen ärendenumret och adressen till verkstaden, och kunden skriver numret på en lapp i paketet. Teknikern söker på numret och markerar ärendet "Mottagen". En utskrivbar följesedel med ärendenummer och kamerans serienummer är en "bra att ha". Fraktsedlar och fraktbolag ingår inte."

Nytt: 
A-1. Teknikern markerar som mottagen, SK har det inte som primär arbetsuppgift men kan göra det vid behov.
A-4. Ärenden som närmar sig 14 dagar är "should". 
Ny fråga 2. Ärendenummer, adress och sökning på ärendenummer är Must. Följesedel är Should.
~~A-11. Alla paket skickas till Göteborg, SK skickar vidare vid behov enligt rutin.~~ Gäller inte längre, se svaret 2026-12-11 nedan.
Fråga 3. Alltid offert, även vid garanti (0 kr). US-3.4 struken, garanti blir ett kryss i US-3.3.

Till Jo (skickat 2026-12-09, svar 2026-12-11).
- Hur många mail om status på ärenden får ni per vecka?
  **Svar (2026-12-11):** "Ungefär 40 mejl i veckan, och de flesta är "var är min kamera?"."
- Om status ändras, ska en notis gå ut till kund? Om ja, hur?
  **Svar (2026-12-11):** "Ja. Kunden får ett mejl när ärendet är Mottaget, när offerten är klar och när reparationen är klar. I v1 räcker det att notisen syns i ärendet, riktigt mejl är Could."
- För bekräftelse, alla paket går till Göteborg, service koordinator ska sen skicka vidare paketen till rätt plats?
  **Svar (2026-12-11):** "Nej, vi skickar inte vidare. Koordinatorn väljer verkstad innan kunden skickar, och kunden ser adressen i ärendet. Göteborg tar alla modeller, partnern bara äldre och enklare."
- För att kunna se en skillnad, hur lång tid tar det idag från att utrustning skickas, till att en offert går ut? Hur lång tid borde det ta?
  **Svar (2026-12-11):** "I dag tar det ungefär 10 arbetsdagar från att vi fått paketet till offert. Målet är 3 arbetsdagar från Mottagen."

### Vad svaren 2026-12-11 ändrar

- **A-11 stämmer inte.** Paketen går inte via Göteborg. Koordinatorn väljer verkstad medan ärendet är *Anmält*, och först då ser kunden adressen att skicka till. Det ändrar ordningen i UC-2: *Fördela* (US-2.2) kommer före *Mottagen* (US-2.3), och den som markerar mottagen är teknikern på den valda verkstaden, även en partner. Inkorgen (US-2.1) visar anmälda ärenden som inte är fördelade. Påverkar 03 (UC-1, UC-2), 04 (US-1.1, US-2.1, US-2.2, US-2.3, US-3.2) och 06 (VerkstadId vid anmälan). **Ändrat 2026-12-12**, och i koden: ett nytt ärende har ingen verkstad.
- **Notiser:** vid *Mottagen*, *Offert skickad* och *Klar för retur* ska kunden se en notis i ärendet. Det är v1. Riktigt mejl är Could, och US-1.6 smalnar av till de tre händelserna. Påverkar 04 och UC-5.
- **Utgångsläge för mätvärdena:** ungefär 40 statusmejl i veckan, och ungefär 10 arbetsdagar från att paketet kommit till offert. Målet är 3 arbetsdagar från *Mottagen*. Påverkar 06 (mätvärden). **Ändrat 2026-12-12.**