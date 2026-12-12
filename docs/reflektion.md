# Reflektion

> **Utkast.** Skrivet med AI utifrån besluten i PR:erna (se [ai-logg](ai-logg.md)). Ska skrivas om med mina egna ord innan inlämningen, och den här rutan tas bort.

Portalen ska få mejlen "finns det något nytt?" att sluta (svar 10 i [02](02-kundfragor.md)). Kunden ska se var kameran är, vad som är fel och vad det kostar, och godkänna offerten själv. Allt nedan går tillbaka till det målet.

## De viktigaste designbesluten

**1. Reglerna ligger i domänen, inte i controllers eller i React.** `Arende` äger statusflödet. Det är `MarkeraMottagen`, `UppdateraStatus`, `SkickaOffert` och `SvaraPaOffert` som avgör vad som är tillåtet, och de kastar `StatusFel` (409) eller `RegelFel` (400) annars. Därför kan ett ärende inte hoppa över offerten, få två offerter eller få ett nytt svar efter att kunden har svarat, oavsett vem som anropar API:t. Det gav också de flesta enhetstesterna gratis: reglerna går att pröva utan databas. Frontenden visar bara de knappar som `NastaSteg` säger är möjliga, men den skyddar ingenting.

**2. Dataavgränsningen sker i frågan, inte efteråt.** Varje fråga från personalen går genom `Synliga(synlighet)`. En tekniker får bara sin verkstads ärenden, och kunden bara sina egna. Någon annans ärende ger 404, inte 403, så att ingen kan pröva sig fram till vilka ärenden som finns (MB-1, MB-2). Jag valde 404 framför 403 för att inte avslöja något. Priset är att felet blir svårare att felsöka för den som borde ha haft åtkomst.

**3. Rollen kommer bara från servern.** Ett nytt konto blir alltid Kund, och anropet har inget fält för roll (US-4.2). Kundens svar på offerten tar bara emot beslutet. Ett belopp i anropet ignoreras (MB-3), och personalen får 403 på svaret (MB-4). Det som inte tas emot kan inte gå fel.

**4. Historiken är en egen tabell.** Varje statusändring sparas med tid, kommentar och vem som gjorde den. Det var först till för kunden (US-1.3), men det gjorde också att mätvärdena kunde räknas ur befintlig data utan extra loggning (M-1).

**5. En image, en adress.** API:t serverar den byggda React-appen. Det behövs ingen CORS, och samma image körs lokalt, i CI och på Render.

## Vad kundsvaren ändrade

- **A-11 var fel, och det var den största ändringen.** Jag hade antagit att alla paket går till Göteborg och skickas vidare därifrån. Jo svarade att koordinatorn väljer verkstad *innan* kunden skickar. Det vände på ordningen i UC-2: *Fördela* kommer före *Mottagen*. Ett nytt ärende har ingen verkstad, kunden får inte adressen förrän en verkstad är vald, och en tekniker kan inte ta emot ett ärende som inte är fördelat. Det påverkade fem stories, datamodellen (`VerkstadId` blev nullbar) och en migrering. Det var bra att det kom innan statusflödet och offerten byggdes, men det visar att antaganden om flödet är de dyraste att ha fel på.
- **Garanti betyder inte att kunden slipper svara.** Svar 3 säger att kunden alltid godkänner, även när offerten är 0 kr. Därför är garanti teknikerns kryss på offerten och inte en genväg förbi kundens svar.
- **Mätvärdena fick ett utgångsläge.** I dag är det cirka 10 arbetsdagar till offert och 40 statusmejl i veckan, och målet är 3 arbetsdagar. Utan det hade M-1 bara varit en siffra utan något att jämföra med.
- **Mejl blev Could.** En notis i ärendet räcker i v1. Det höll Must-listan liten.

## Avvägningar

- **SQLite och Render gratis i stället för Azure och en riktig databas.** Det är enkelt, gratis och samma motor i testerna. Men databasen nollställs vid varje driftsättning. Det duger för en demo, inte för drift.
- **Spärren för inloggningsförsök ligger i minnet.** Den räknar per e-post, så att en okänd e-post spärras likadant och inget konto avslöjas. Den nollställs vid omstart och fungerar bara med en instans.
- **409 när e-posten redan används vid kontoskapande.** Det avslöjar att e-posten finns, vilket inloggningen medvetet inte gör. Utan riktiga mejl fanns inget bättre sätt att förklara för kunden vad som hände.
- **Mätvärdena räknas när någon frågar.** Inget sparas, så siffrorna stämmer alltid med datan, men det finns ingen historik över tid.
- **Testerna går genom API:t.** Integrationstesterna når varje status med de riktiga anropen, från anmälan till svar, i stället för att skriva rader direkt i databasen. De blev längre, men de bevisar flödet och behörigheten på samma gång.

## Nästa version

1. **Notiser och mejl (US-1.6).** M-2 ligger på 57 % i testdatan, långt under målet på 80 %. En påminnelse om offerten är det som troligast flyttar den.
2. **Listan över väntande offerter för koordinatorn (US-2.5),** så att offerter som har väntat i 14 dagar syns (A-4).
3. **En riktig databas med en disk som överlever driftsättningar,** och nycklar för Data Protection som delas.
4. **Gräns per IP-adress för inloggning,** mot den som provar samma lösenord mot många e-poster.
5. **Mäta antalet statusmejl före och efter,** eftersom det är det egentliga målet. Det går inte att mäta i portalen, utan kräver supportens siffror.
