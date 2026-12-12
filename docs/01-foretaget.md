# 01 Företaget

> Fiktivt case inspirerat av Hasselblad och byggt på offentlig information. Företaget har inte beställt något, och caset påstår inte att de har just det här problemet. Alla personer i personas är påhittade.

## Företaget

Sedan 1941 har Hasselblad gjort högkvalitativa mellanformatskameror ([Mellanformat](https://www.hasselblad.com/learn/medium-format/), [Om Hasselblad](https://www.hasselblad.com/about/)). Tack vare att NASA-astronauten Walter Schirra var fotoentusiast, själv ägde en Hasselblad 500C och tipsade NASA om Hasselblads kameror, fick Hasselblad vara med när människan tog första klivet på månen ([Hasselblad i rymden](https://www.hasselblad.com/about/history/hasselblad-in-space/)). Sedan 2001 håller Hasselblad i tävlingen "Hasselblad Masters", där fotografer från hela världen får vara med och tävla om att vara en av de absolut bästa. Förutom ära vinner man 5 000 euro och en Hasselblad-kamera ([Hasselblad Masters 2026](https://www.hasselblad.com/inspiration/masters/2026/)).

Hasselblads kunder är allt från yrkesfotografer som brinner för att ta de bästa bilderna till hobbyfotografer som vill uppnå hög kvalitet. Vem som helst kan köpa en Hasselblad-kamera, till exempel i deras webbutik, men det är främst yrkesfotografer och människor med fotografering som seriös hobby som köper en, eftersom priset varierar mellan 7 200 och 8 700 euro för enbart kamerahuset, utan objektiv (webbutiken, december 2026).

## Service och reparation i dag

Supporten: i Europa kan man mejla, ringa eller chatta. På alla andra marknader (Kina, "The Americas") kan man ringa eller mejla.

Jag hittade inget sätt att följa ett ärende på nätet. Kontot "My Hasselblad" beskrivs så här: "Access firmware, software and manuals and manage your products". Där nämns inte reparationer. Det framgår inte heller hur kameran kommer till reparation.

Det stämmer med mejlet från kunden: när kameran är på reparation står fotografen utan sitt arbetsverktyg, och det enda sättet att få veta något är att mejla och fråga *"finns det något nytt?"*.

## Intressenter

| Intressent | Typ | Vad de vill ha ut av portalen |
|---|---|---|
| **Kund (fotograf)** | Direkt, använder portalen | Anmäla en reparation, följa statusen och godkänna eller neka offerten utan att mejla. |
| **Servicetekniker, verkstaden i Göteborg** | Direkt | Se verkstadens ärenden, logga framsteg och skriva offerter, så att kunden kan följa hanteringen. |
| **Servicepartner (extern verkstad)** | Direkt | Samma som teknikern i Göteborg, men bara för de ärenden partnern fått. |
| **Servicekoordinator (Jo)** | Direkt | Fördela ärenden till rätt verkstad, se att inget fastnar och slippa svara på statusmejl. |
| **Supporten** | Indirekt | Färre mejl och samtal om status. |
| **Hasselblads ledning** | Indirekt | Nöjdare kunder och kortare tid som en kamera står still. |

## Personas

En per användarroll. Servicetekniker och servicepartner är samma roll i systemet (**Tekniker**), med olika verkstad (se A-8 i [02 Kundfrågor](02-kundfragor.md)).

### Kund: Elin Bergström, 38, bröllops- och porträttfotograf

- Egen firma i Borås. Fotograferar 30–40 bröllop om året, främst maj–september.
- Har två kamerahus. När det ena är på reparation får hon jobba med reservkameran, och hon vågar inte ta stora uppdrag utan en reserv.
- **Mål:** veta *var kameran är, vad som är fel och vad det kostar*, så att hon kan planera sina bokningar.
- **Frustration:** hon har mejlat supporten tre gånger på två veckor och fått samma svar: "den är hos verkstaden".
- **Teknik:** van vid webben och mobilen. Vill inte ringa.

### Tekniker: Ahmed Karimi, 45, servicetekniker i Göteborg

- Har reparerat mellanformatskameror i 15 år. Tar emot 8–10 kameror i veckan.
- **Mål:** ha allt han behöver om kameran innan han öppnar paketet (modell, serienummer, felbeskrivning, garanti), och kunna skriva offerten direkt när felet är hittat.
- **Frustration:** avbryts av frågor från supporten om var en viss kamera står.
- **Teknik:** jobbar vid en dator i verkstaden. Vill ha få klick.

*Samma persona gäller en tekniker hos en servicepartner. Skillnaden är att partnern bara ser de ärenden som skickats till just dem.*

### Koordinator: Jo Lindqvist, 52, servicekoordinator

- Personen som skrev mejlet i caset. Tar emot alla anmälningar och avgör om de ska till Göteborg eller till en partner.
- **Mål:** se alla öppna ärenden på ett ställe, fördela nya snabbt och se vilka som har fastnat, till exempel offerter som kunden inte svarat på.
- **Frustration:** lägger stora delar av dagen på att svara på "finns det något nytt?".
- **Teknik:** jobbar i ett kalkylark och i mejlen i dag.

## Problemet i en mening

Fotografer som lämnat in sin kamera på reparation kan inte själva se var den är, vad som är fel eller vad det kostar, så de mejlar och frågar, vilket tar tid från både dem och servicen.

## Scope

Bygger på antagandena i [02 Kundfrågor](02-kundfragor.md), eftersom kunden inte hade svarat vid inlämningen.

**Med:**

- Kunden skapar konto, anmäler en reparation (en kamera per ärende) och ser sina ärenden med status och historik.
- Koordinatorn ser nya ärenden och väljer verkstad, Göteborg eller en servicepartner, innan kunden skickar kameran. Teknikern på verkstaden markerar kameran mottagen.
- Teknikern ser sin verkstads ärenden, uppdaterar status med en kommentar och skriver en offert.
- Kunden godkänner eller nekar offerten i portalen.
- Inloggning med tre roller (Kund, Tekniker, Koordinator), där varje roll bara ser sin egen data.

**Inte med:**

- Riktiga betalningar. Offerter är bara siffror (står i caset).
- Fraktbokning och spårning av paket (A-1).
- Flera kameror i ett ärende (A-5).
- Automatisk fördelning till verkstad (A-9).
- Riktiga kameror, serienummer eller kunder. All data är påhittad.
- Koppling till Hasselblads riktiga system eller kontot "My Hasselblad".
