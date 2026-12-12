# 03 Use cases

Aktörerna är de tre rollerna från [01 Företaget](01-foretaget.md): **Kund**, **Tekniker** (i Göteborg eller hos en servicepartner) och **Koordinator**. Antagandena (A-x) står i [02 Kundfrågor](02-kundfragor.md).

## Diagram

Mermaid har ingen egen typ för use case-diagram, så diagrammet är ritat som ett flödesschema: aktörerna till vänster och höger, use casen i mitten inom systemgränsen.

```mermaid
flowchart LR
    Kund(["👤 Kund"])
    Koordinator(["👤 Koordinator"])
    Tekniker(["👤 Tekniker<br/>(Göteborg eller partner)"])

    subgraph Portal["Reparationsportal"]
        UC0((UC-0 Logga in))
        UC1((UC-1 Anmäla reparation))
        UC5((UC-5 Följa ärende))
        UC4((UC-4 Besvara offert))
        UC2((UC-2 Fördela och ta emot ärende))
        UC6((UC-6 Uppdatera status))
        UC3((UC-3 Skriva offert))
    end

    Kund --- UC0
    Kund --- UC1
    Kund --- UC5
    Kund --- UC4
    Koordinator --- UC0
    Koordinator --- UC2
    UC2 --- Tekniker
    Koordinator --- UC5
    UC0 --- Tekniker
    UC6 --- Tekniker
    UC3 --- Tekniker
    UC3 -. "&lt;&lt;include&gt;&gt; UC-6" .-> UC6
```

| Use case | Aktör | User stories |
|---|---|---|
| UC-0 Logga in | Alla | US-4.1, US-4.2, MB-5 |
| UC-1 Anmäla reparation | Kund | US-1.1 |
| UC-2 Fördela och ta emot ärende | Koordinator, Tekniker (vald verkstad) | US-2.1, US-2.2, US-2.3, US-2.4 |
| UC-3 Skriva offert | Tekniker | US-3.3 |
| UC-4 Besvara offert | Kund | US-1.4, US-2.5 |
| UC-5 Följa ärende | Kund (och Koordinator) | US-1.2, US-1.3, US-1.5, US-1.6 |
| UC-6 Uppdatera status | Tekniker | US-3.1, US-3.2 |

## Ärendets statusar

Use casen flyttar ärendet mellan de här statusarna (A-1, A-3, A-4). Att välja verkstad ändrar inte status: ärendet är *Anmält* tills kameran har kommit fram (svaret 2026-12-11 i 02).

```mermaid
stateDiagram-v2
    [*] --> Anmäld: UC-1
    Anmäld --> Mottagen: UC-2 (tekniker på vald verkstad, koordinator som reserv)
    Mottagen --> Felsökning: UC-6 teknikern börjar felsöka
    Felsökning --> OffertSkickad: UC-3
    OffertSkickad --> UnderReparation: UC-4 godkänd
    OffertSkickad --> KlarForRetur: UC-4 nekad, skickas tillbaka oreparerad
    UnderReparation --> KlarForRetur: UC-6
    KlarForRetur --> Avslutad: UC-6 skickad till kund
    Avslutad --> [*]
```

---

## UC-1 Anmäla reparation

| | |
|---|---|
| **Aktör** | Kund |
| **Mål** | Få in kameran på reparation och få ett ärende att följa. |
| **Förvillkor** | Kunden är inloggad (UC-0). |
| **Slutvillkor** | Ett ärende med status *Anmäld* och utan verkstad finns, syns i kundens lista och i koordinatorns inkorg. |

**Huvudflöde**

1. Kunden väljer *Ny anmälan*.
2. Kunden fyller i modell, serienummer och felbeskrivning (A-2).
3. Kunden anger om hen tror att det är ett garantiärende, och i så fall inköpsdatum.
4. Kunden skickar anmälan.
5. Systemet skapar ärendet med status *Anmäld* och ett ärendenummer.
6. Systemet visar ärendenumret och ber kunden vänta med att skicka: adressen visas i ärendet när koordinatorn har valt verkstad (UC-2, svaret 2026-12-11 i 02). Numret ska skrivas på en lapp i paketet (ny fråga 2).

**Alternativa flöden**

- **3a. Inte garanti:** kunden lämnar garanti tomt och går vidare till steg 4.
- **4a. Flera kameror:** kunden gör en anmälan per kamera (A-5). Efter steg 6 kan kunden välja *Ny anmälan* igen.

**Felflöden**

- **4b. Fält saknas eller är ogiltiga** (t.ex. tom felbeskrivning eller inköpsdatum i framtiden): systemet visar vad som är fel vid varje fält och sparar inget.
- **4c. Kunden är inte längre inloggad:** systemet skickar kunden till inloggningen och sparar inget.
- **4d. Servern svarar inte:** systemet visar att anmälan inte kunde skickas och behåller det kunden skrivit.

---

## UC-2 Fördela och ta emot ärende

| | |
|---|---|
| **Aktör** | Koordinator (fördelar), Tekniker på den valda verkstaden (tar emot) |
| **Mål** | Kameran ska skickas direkt till rätt verkstad och tas emot där. |
| **Förvillkor** | Ärendet har status *Anmäld* och ingen verkstad (UC-1). |
| **Slutvillkor** | Ärendet har status *Mottagen* och ligger på den verkstad som ska laga kameran. |

Paketen går inte via Göteborg: koordinatorn väljer verkstad innan kunden skickar (svaret 2026-12-11 i 02, ersätter A-11).

**Huvudflöde**

1. Ärendet syns i koordinatorns inkorg.
2. Koordinatorn öppnar ärendet och ser kamera, felbeskrivning och garanti.
3. Koordinatorn väljer verkstad: Göteborg eller en servicepartner (A-9).
4. Systemet sparar verkstaden. Kunden ser verkstadens adress i ärendet (UC-5), och ärendet syns hos teknikerna där.
5. Kunden skickar kameran med ärendenumret på en lapp.
6. Paketet kommer fram. Teknikern på verkstaden söker på ärendenumret från lappen.
7. Teknikern markerar ärendet *Mottagen* (A-1).
8. Kunden ser den nya statusen (UC-5).

**Alternativa flöden**

- **3a. Fel verkstad:** så länge kameran inte är mottagen kan koordinatorn byta verkstad. Ärendet försvinner från den första, och kunden ser den nya adressen.
- **6a. Teknikern hinner inte:** koordinatorn markerar ärendet *Mottagen* i stället (A-1).
- **6b. Lapp med ärendenummer saknas:** teknikern söker inte fram något ärende och lämnar paketet till koordinatorn, som letar fram ärendet med kundens namn eller serienummer.

**Felflöden**

- **3b. Ingen verkstad vald:** systemet sparar inte och ber koordinatorn välja.
- **3c. Någon annan har redan fördelat ärendet:** systemet visar att ärendet har ändrats och laddar om det.
- **3d. Kameran är redan mottagen:** verkstaden går inte att byta, eftersom paketen inte skickas vidare.
- **7a. Ärendet har ingen verkstad:** det går inte att markera mottaget, eftersom kunden inte har fått någon adress.

---

## UC-3 Skriva offert

| | |
|---|---|
| **Aktör** | Tekniker |
| **Mål** | Kunden ska få veta vad som är fel och vad det kostar. |
| **Förvillkor** | Teknikern är inloggad. Ärendet är tilldelat teknikerns verkstad och har status *Felsökning*. |
| **Slutvillkor** | Ärendet har status *Offert skickad* och offerten syns för kunden. |

**Huvudflöde**

1. Teknikern öppnar ärendet från verkstadens lista.
2. Teknikern skriver vad som är fel (felorsak).
3. Teknikern fyller i offerten: vad som ska göras, belopp i kronor och beräknad tid.
4. Teknikern skickar offerten.
5. Systemet sätter status *Offert skickad* (inkluderar UC-6) och visar offerten för kunden.

**Alternativa flöden**

- **3a. Garantiärende:** teknikern kryssar i *Täcks av garantin*, och offerten blir 0 kr. Kunden godkänner eller avböjer som vanligt (kundsvar 3).
- **3b. Går inte att laga:** teknikern skriver det i felorsaken och skickar en offert på 0 kr för retur. Kunden godkänner eller nekar som vanligt.

**Felflöden**

- **4a. Belopp saknas eller är negativt:** systemet sparar inte och visar felet.
- **4b. Ärendet hör inte till teknikerns verkstad:** systemet svarar som om ärendet inte fanns (404), se MB-2.
- **4c. Offert finns redan:** systemet visar den befintliga offerten i stället för att skapa en ny.

---

## UC-4 Besvara offert

| | |
|---|---|
| **Aktör** | Kund |
| **Mål** | Bestämma om reparationen ska göras. |
| **Förvillkor** | Kunden är inloggad och äger ärendet. Ärendet har status *Offert skickad*. |
| **Slutvillkor** | Offerten är godkänd (status *Under reparation*) eller nekad (status *Klar för retur*). |

**Huvudflöde**

1. Kunden öppnar ärendet och ser felorsak, belopp och beräknad tid.
2. Kunden väljer *Godkänn offert*.
3. Systemet sparar svaret med tid och sätter status *Under reparation*.
4. Teknikern ser att offerten är godkänd.

**Alternativa flöden**

- **2a. Kunden nekar:** kunden väljer *Neka offert*. Systemet sätter status *Klar för retur*, och kameran skickas tillbaka oreparerad (A-4).
- **2b. Kunden svarar inte:** ärendet står i koordinatorns lista över väntande offerter, som är sorterad med längst väntan överst. Koordinatorn kontaktar kunden innan 14 dagar har gått (A-4, US-2.5).

**Felflöden**

- **2c. Offerten är redan besvarad:** systemet visar svaret som redan finns och ändrar inget.
- **2d. Någon annan än ärendets kund försöker svara:** systemet nekar (404), se MB-1 och MB-4.

---

## UC-5 Följa ärende

| | |
|---|---|
| **Aktör** | Kund (koordinatorn kan se samma vy för alla ärenden) |
| **Mål** | Veta var kameran är, vad som är fel och vad det kostar, utan att mejla (A-6, A-10). |
| **Förvillkor** | Kunden är inloggad och har minst ett ärende. |
| **Slutvillkor** | Inget ändras. |

**Huvudflöde**

1. Kunden öppnar *Mina ärenden* och ser alla sina ärenden med kamera och nuvarande status.
2. Kunden öppnar ett ärende.
3. Systemet visar status, historik (varje statusändring med datum och kommentar), felorsak och offert, om den finns.

**Alternativa flöden**

- **1a. Inga ärenden:** systemet visar att det inte finns några ärenden och en länk till *Ny anmälan*.
- **3a. Beräknat klart-datum finns:** systemet visar det (US-1.5).

**Felflöden**

- **2a. Ärendet tillhör någon annan:** systemet svarar som om ärendet inte fanns (404), se MB-1.
- **3b. Servern svarar inte:** systemet visar ett fel och en knapp för att försöka igen.

---

## UC-6 Uppdatera status

| | |
|---|---|
| **Aktör** | Tekniker |
| **Mål** | Kunden och koordinatorn ska se hur långt reparationen har kommit. |
| **Förvillkor** | Teknikern är inloggad. Ärendet är tilldelat teknikerns verkstad. |
| **Slutvillkor** | Ärendet har en ny status och en ny rad i historiken. |

**Huvudflöde**

1. Teknikern öppnar ärendet.
2. Teknikern väljer nästa status (bara de steg som är tillåtna från nuvarande status).
3. Teknikern skriver en kort kommentar till kunden.
4. Systemet sparar statusen och kommentaren med tid och vem som ändrade.
5. Kunden ser den nya statusen (UC-5).

**Alternativa flöden**

- **3a. Ingen kommentar:** kommentaren är frivillig. Historiken visar bara statusen.

**Felflöden**

- **2a. Otillåten statusändring** (t.ex. från *Felsökning* direkt till *Avslutad*): systemet nekar och visar vilka steg som är tillåtna.
- **2b. Väntar på kundens svar på offerten:** teknikern kan inte flytta ärendet förbi *Offert skickad*. Det gör bara kunden (UC-4).
- **4a. Ärendet hör inte till teknikerns verkstad:** 404, se MB-2.

---

## UC-0 Logga in

| | |
|---|---|
| **Aktör** | Kund, Tekniker, Koordinator |
| **Förvillkor** | Användaren har ett konto. Kunder skapar konto själva. Tekniker- och koordinatorkonton skapas av Hasselblad (testdata i Del B). |
| **Slutvillkor** | Användaren är inloggad och ser startsidan för sin roll. |

**Huvudflöde:** användaren anger e-post och lösenord, systemet kontrollerar dem och visar startsidan för rollen (Kund: *Mina ärenden*, Tekniker: *Verkstadens ärenden*, Koordinator: *Inkorg*).

**Alternativt flöde:** ny kund väljer *Skapa konto* (US-4.2).

**Felflöden:** fel e-post eller lösenord ger samma meddelande i båda fallen, så att ingen kan ta reda på vilka konton som finns. För många misslyckade försök låser kontot en stund (MB-5).
