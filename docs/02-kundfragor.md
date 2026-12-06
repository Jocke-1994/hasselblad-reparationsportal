# 02 Kundfrågor

Frågorna postades på Learnpoint ("Case: Hasselblad") före deadline onsdag 2 december. **Kunden hade inte svarat när Del A lämnades in (6 december)**, och frågestunden fredag 4 december blev inte av.

Därför har varje fråga ett **antagande**: det svar jag tror är rimligast utifrån caset och offentlig information om hur kameraservice brukar fungera. Lösningen bygger på antagandena, och varje rad säger vad antagandet ändrar. Kommer ett riktigt svar som säger något annat, ändras de delar som står i kolumnen "Påverkar".

Antagandena har id (A-1 … A-10) så att use cases, user stories och teknisk plan kan hänvisa till dem.

## Frågor, antaganden och vad de ändrar

| # | Fråga | Svar | Antagande | Vad det ändrar | Påverkar |
|---|---|---|---|---|---|
| 1 | Hur får teknikern kameran? | Inget svar än | **A-1:** Kunden skickar kameran själv efter anmälan. Koordinatorn markerar ärendet *Mottagen* när paketet kommit. | Statusen *Mottagen* finns. Fraktbokning är **Won't**. | UC-2, US-2.3, US-2.6 |
| 2 | Vad behöver en tekniker för att kunna hantera en serviceanmälan? | Inget svar än | **A-2:** Modell, serienummer, felbeskrivning, om kunden tror att det är garanti (med inköpsdatum) och kundens kontaktuppgifter. | Fälten i anmälan och i domänmodellen. | UC-1, US-1.1, 06 |
| 3 | När ska en offert gå ut? | Inget svar än | **A-3:** Efter felsökningen och innan reparationen börjar. Ingen reparation utan godkänd offert. | Statusordningen: *Felsökning → Offert skickad → Godkänd → Under reparation*. | UC-3, UC-4, US-3.3 |
| 4 | Vad händer när offerten inte godkänns, oavsett om kunden säger nej eller inte svarar? | Inget svar än | **A-4:** Nej: kameran skickas tillbaka oreparerad och ärendet avslutas som *Nekad*. Inget svar: koordinatorn ser offerter som väntat mer än 14 dagar och påminner kunden. | Alternativa flöden i UC-4. Listan över gamla offerter (Should). | UC-4, US-1.4, US-2.5 |
| 5 | Om kunden har flera trasiga enheter, måste flera ärenden göras eller kan man göra ett ärende med flera? | Inget svar än | **A-5:** Ett ärende per enhet (serienummer). Kunden kan ha flera ärenden samtidigt. | Enklare modell: ett ärende har en kamera. Att samla flera enheter i ett ärende är **Won't** i den här versionen. | 06 (domänmodell) |
| 6 | Vad är det för typer av frågor som kunder hör av sig om? | Inget svar än | **A-6:** Mest *var är kameran*, *vad är fel* och *vad kostar det*, alltså samma tre saker som står i caset. | Ärendesidan visar status, felbeskrivning från teknikern och offert. Det är Must. | UC-5, US-1.2, US-1.3 |
| 7 | Vad har en servicepartner tillgång till? | Inget svar än | **A-7:** Bara ärenden som koordinatorn tilldelat partnerns verkstad. Partnern ser kameran och felbeskrivningen, men inte kundens andra ärenden eller andra verkstäders ärenden. | En egen rad i behörighetsmatrisen. Missbruksberättelse MB-2. | 06, MB-2 |
| 8 | Vad har en tekniker i Göteborg tillgång till? | Inget svar än | **A-8:** Samma som en partner, fast för verkstaden i Göteborg. En tekniker hör alltid till en verkstad och ser verkstadens ärenden. | Servicetekniker och servicepartner blir samma roll (**Tekniker**) med en verkstad. Skillnaden är vilken verkstad. | 06, US-3.1 |
| 9 | "Vi skickar ärendet till verkstaden i Göteborg eller till en servicepartner": vem avgör, och vad avgör om man skickar ärendet till Göteborg eller inte? | Inget svar än | **A-9:** Koordinatorn (Jo) avgör för varje ärende, utifrån modell och kö. Systemet föreslår inget själv. | Use caset *Fördela ärende* hör till koordinatorn. Automatisk fördelning är **Won't**. | UC-2, US-2.2 |
| 10 | Vad är viktigast för dig med portalen? | Inget svar än | **A-10:** Att kunden själv ser status och offert utan att behöva mejla och fråga. | Det styr MoSCoW: allt som behövs för att kunden ska kunna följa ett ärende och svara på offerten är Must. | 04 (prioritering), 06 (mätvärden) |

## Följdfrågor som inte hann ställas

Frågestunden blev inte av. De här frågorna står kvar till kunden och tas upp när det går:

1. Om ni bara hann få en sak på plats i portalen, vad skulle det vara?
2. Vad ska absolut inte vara med i portalen?
3. Vilka steg går ett ärende igenom, från anmälan till att kameran är tillbaka hos kunden?
4. Vem får ändra status på ett ärende?
5. Hur ska kunden bli uppdaterad?
6. Hur många mejl om status får ni i veckan i dag?
7. Hur lång tid tar det i dag från att kameran kommer in till att offerten går ut?
8. Vad skiljer en garantireparation från en vanlig reparation?

Fråga 6 och 7 behövs för att få ett utgångsläge till mätvärdena i [06 Teknisk plan](06-teknisk-plan.md).

## Om svaren kommer

När kunden svarar fylls kolumnen **Svar** i. Om ett svar går emot antagandet ändras de delar som står under **Påverkar**, och ändringen noteras här med datum.
