# Reflektion

Portalen ska få mejlen "finns det något nytt?" att sluta (svar 10 i [02](02-kundfragor.md)). Kunden ska se var kameran är, vad som är fel och vad det kostar, och godkänna offerten själv. Allt nedan går tillbaka till det målet.

## De viktigaste designbesluten

**1. Reglerna finns i domänen, inte i controllers eller i React.** Metoder som `MarkeraMottagen` och `SkickaOffert` avgör vad som är tillåtet, och svarar annars med felkod 409 eller 400. De säkerställer att ett ärende till exempel inte kan hoppa över offerten eller råka få två offerter, oavsett vem som anropar API:t. Eftersom reglerna ligger i domänen kan de dessutom enhetstestas utan någon databas.

**2. Dataavgränsningen sker i frågan, inte efteråt.** Varje anrop som någon i personalen gör går genom metoden `Synliga`. Den lägger in ett filter på verkstaden i själva databasfrågan, så att en tekniker bara får sin verkstads ärenden och vi aldrig hämtar allt för att sålla efteråt. Kunden filtreras på samma sätt på sitt eget kund-id. Försöker man komma åt någon annans ärende möts man av 404, inte 403. Varför? 404 säger att det inte finns något där, medan 403 säger att det finns något och kan uppmana till försök att kringgå skyddet. Nackdelen är att det blir svårare att felsöka för den som faktiskt borde ha behörighet.

**3. Rollen kommer bara från servern.** För att säkerställa rollhanteringen kan ett nytt konto bara bli kund. Det finns inget sätt att välja en annan roll när man skapar konto (US-4.2). Kundens svar på offerten har två skydd. Kunden kan bara svara ja eller nej, och försöker man manipulera anropet med till exempel ett belopp så läses det inte (MB-3). Och bara kunden får svara: personalen får 403 oavsett vad de skickar, eftersom beslutet är kundens (MB-4).

**4. Historiken är en egen tabell.** Syftet med portalen är att kunder ska slippa höra av sig för att få veta status på sitt ärende. Därför sparas varje statusändring i en egen tabell, med vem som gjorde vad, när och en kommentar, så att kunden kan följa sitt ärende (US-1.3). En bonus blev att mätvärdena kan räknas ut ur samma data, utan någon extra loggning (M-1).

**5. En image, en adress.** API:t serverar också React-appen, så sidan och API:t har samma adress. Därför behövs ingen CORS, som bara behövs när en sida anropar en annan adress. Samma image körs lokalt, i CI och på Render.

## Vad kundsvaren ändrade

- **A-11 var fel, och det var den största ändringen.** Innan jag fick klarhet i hur kunden ville ha flödet antog jag att alla paket först går till Göteborg och skickas vidare när koordinatorn har avgjort vart de ska. Jo meddelade att koordinatorn avgör innan kunden skickar in paketet, och det ändrade en hel del (UC-2). Ett nytt ärende har ingen adress att skicka utrustningen till förrän verkstaden är vald, och en tekniker kan inte ta emot ett ärende som inte är fördelat. Det påverkade fem stories, datamodellen och en migrering. Jag tänkte ursprungligen inte ens ställa frågan, men när påverkan blir så här omfattande är man glad att man rett ut det oklara. Eftersom frågan ställdes tidigt slapp jag bygga om statusflödet och offertdelen.

- **Garanti betyder inte att kunden slipper svara.** Jag antog att en kund inte behöver godkänna en offert som täcks av garanti, eftersom den inte kostar kunden något. Men kunden måste godkänna ändå. I efterhand känns det självklart: man ska alltid kunna neka eller ångra sig och få tillbaka sin utrustning.

- **Mätvärdena fick ett utgångsläge.** När portalen följer ärendena kan man samtidigt få ut mätvärden. I dag tar det ungefär 10 arbetsdagar att få en offert, och det vill man sänka till 3. Supporten får också cirka 40 mejl i veckan som bara handlar om status, och de ska minska över tid. Utan utgångsläget hade M-1 inte kunnat visa att portalen har förbättrat hanteringen.

- **Mejl blev Could.** Genom att bara visa en notis i ärendet i första versionen hålls Must-listan så liten som möjligt.

## Avvägningar

- **SQLite och Render gratis i stället för Azure och en riktig databas.** Hade detta varit mer än ett skolprojekt med testdata hade Azure och en riktig databas använts. Nu räcker en gratis version av Render och SQLite. Nackdelen är att databasen nollställs för varje version som driftsätts, men det är okej för en demo.

- **Spärren för inloggningsförsök ligger i minnet.** Portalen räknar antalet inloggningsförsök per e-post, och räknaren ligger i minnet. En okänd e-post spärras på samma sätt som en känd, så inget konto avslöjas. Men räknaren nollställs när appen startar om, och den fungerar bara med en instans.

- **409 när e-posten redan används vid kontoskapande.** Försöker man skapa ett konto med en e-post som redan finns svarar portalen 409, och då avslöjas att e-posten finns. Det gör inte inloggningen. Men utan riktiga mejl finns inget bättre sätt att förklara för kunden vad som hände.

- **Mätvärdena räknas när någon frågar.** Mätvärdena räknas fram varje gång, och resultatet sparas inte. Siffrorna stämmer därför alltid med datan, men det finns ingen historik att se över tid.

- **Testerna går genom API:t.** Integrationstesterna gör riktiga anrop, hela vägen från anmälan till svar, i stället för att skriva direkt i databasen. Testerna blir längre, men de bevisar flödet och behörigheten på samma gång.

## Nästa version

1. **Notiser och mejl (US-1.6).** M-2 ligger på 57 % i testdatan, och målet är 80 %. En påminnelse om offerten skulle kunna höja den.
2. **Listan över väntande offerter för koordinatorn (US-2.5).** Offerter som har väntat i 14 dagar hamnar överst i listan (A-4).
3. **En riktig databas med en disk som överlever nya versioner,** och sparade nycklar för Data Protection.
4. **Gräns per IP-adress för inloggning,** så att ingen kan testa samma lösenord mot många e-postadresser.
5. **Mäta antalet statusmejl före och efter.** Syftet med portalen är att minska statusmejlen. För att visa att den gör nytta måste man mäta mejlen före och efter, och de siffrorna måste komma från supporten.
