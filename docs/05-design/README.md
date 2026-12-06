# 05 Design

## Klickbar prototyp

**[Öppna prototypen](https://jocke-1994.github.io/hasselblad-reparationsportal/05-design/prototyp/)** (källkod: [prototyp/index.html](prototyp/index.html))

Prototypen är en wireframe i HTML: grå och enkel med flit, så att den visar flödet och innehållet, inte färger och form. Den kör helt i webbläsaren med påhittad data. Det du gör som en roll syns för de andra tills du laddar om sidan.

**Huvudflödet för varje roll:**

| Roll | Klicka så här |
|---|---|
| **Kund** | Logga in som Kund → *+ Ny anmälan* → fyll i och skicka (testa också att skicka tomt) → öppna ärendet X2D 100C · XX-000123 → *Godkänn offert* |
| **Koordinator** | Logga in som Koordinator → öppna ett nytt ärende i inkorgen → *Markera mottagen* → välj verkstad *Göteborg* → *Spara* |
| **Tekniker** | Logga in som Tekniker → öppna ärendet med status *Felsökning* → fyll i felorsak, åtgärd och belopp → *Skicka offert* |

Gör du flödena i den ordningen följer en och samma kamera hela vägen: kunden anmäler, koordinatorn tar emot och fördelar, teknikern skriver offert, och kunden kan sedan logga in igen och godkänna.

**Missbruksberättelserna syns också:** byt adress till ett ärende som inte är ditt (t.ex. `#/kund/R-2026-0043` som kund, eller `#/tekniker/R-2026-0039` som tekniker i Göteborg), så får du 404 (MB-1, MB-2).

## Skiss av flödet mellan vyerna

```mermaid
flowchart LR
    V1["V-1 Logga in /<br/>Skapa konto"]
    V2["V-2 Mina ärenden"]
    V3["V-3 Ny anmälan"]
    V4["V-4 Ärende + offert"]
    V5["V-5 Inkorg"]
    V6["V-6 Ärende: mottagen,<br/>fördela"]
    V7["V-7 Verkstadens ärenden"]
    V8["V-8 Ärende: status,<br/>offert"]

    V1 -- Kund --> V2
    V2 --> V3 --> V4
    V2 --> V4
    V1 -- Koordinator --> V5 --> V6 --> V5
    V1 -- Tekniker --> V7 --> V8 --> V7
```

## Wireframes

Åtta vyer, en eller flera per roll. Vilka user stories varje vy täcker står i [04 User stories](../04-user-stories.md#vyer-i-prototypen).

| Vy | Bild |
|---|---|
| **V-1 Logga in** (alla) | ![V-1](wireframes/V-1-logga-in.png) |
| **V-2 Mina ärenden** (kund) | ![V-2](wireframes/V-2-kund-mina-arenden.png) |
| **V-3 Ny anmälan** (kund) | ![V-3](wireframes/V-3-kund-ny-anmalan.png) |
| **V-4 Ärende och offert** (kund) | ![V-4](wireframes/V-4-kund-arende-offert.png) |
| **V-5 Inkorg** (koordinator) | ![V-5](wireframes/V-5-koordinator-inkorg.png) |
| **V-6 Mottagen och fördela** (koordinator) | ![V-6](wireframes/V-6-koordinator-fordela.png) |
| **V-7 Verkstadens ärenden** (tekniker) | ![V-7](wireframes/V-7-tekniker-verkstadens-arenden.png) |
| **V-8 Status och offert** (tekniker) | ![V-8](wireframes/V-8-tekniker-skriv-offert.png) |

## Designval

- **En kamera per ärende** (A-5), så listorna visar modell och serienummer, som kunden känner igen sin kamera på.
- **Statusen syns överallt som en etikett**, eftersom det är det kunden letar efter (A-6, A-10).
- **Offerten ligger på ärendet**, inte i ett mejl, med två tydliga knappar. Att neka förklarar vad som händer: kameran skickas tillbaka oreparerad (A-4).
- **Teknikern ser bara de steg som är tillåtna** från nuvarande status, så det går inte att hoppa över offerten.
- **Koordinatorns inkorg börjar med det som kräver handling:** nya ärenden och offerter som väntat länge. Alla ärenden ligger under.
