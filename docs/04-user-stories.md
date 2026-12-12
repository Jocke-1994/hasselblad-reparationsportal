# 04 User stories

Varje story har ett id (`US-<epic>.<nr>`), en prioritet enligt MoSCoW, en storlek och acceptanskriterier i formatet Givet/När/Så. Varje story kan spåras till ett use case i [03 Use cases](03-use-cases.md), en vy i prototypen ([05 Design](05-design/README.md)) och en issue i GitHub Project.

**Prioriteringen** bygger på A-10 i [02 Kundfrågor](02-kundfragor.md): allt som behövs för att kunden själv ska se status och offert är **Must**. Must-storyerna löser huvudproblemet och är byggbara på en vecka. Det är enkla formulär och listor kring en tabell med ärenden.

## Vyer i prototypen

| Vy | Roll | Innehåll |
|---|---|---|
| V-1 | Alla | Logga in / Skapa konto |
| V-2 | Kund | Mina ärenden |
| V-3 | Kund | Ny anmälan |
| V-4 | Kund | Ärende: status, historik och offert |
| V-5 | Koordinator | Inkorg och alla ärenden |
| V-6 | Koordinator | Ärende: mottagen och fördela |
| V-7 | Tekniker | Verkstadens ärenden och sökning på ärendenummer |
| V-8 | Tekniker | Ärende: mottagen, status och offert |

## Översikt

| Id | Story (kort) | Epic | Roll | Prio | Storlek | UC | Vy |
|---|---|---|---|---|---|---|---|
| US-1.1 | Anmäla reparation | E1 | Kund | Must | M | UC-1 | V-3 |
| US-1.2 | Se mina ärenden | E1 | Kund | Must | S | UC-5 | V-2 |
| US-1.3 | Se ett ärendes status och historik | E1 | Kund | Must | M | UC-5 | V-4 |
| US-1.4 | Godkänna eller neka offert | E1 | Kund | Must | M | UC-4 | V-4 |
| US-1.5 | Se beräknat klart-datum | E1 | Kund | Should | S | UC-5 | V-4 |
| US-1.6 | Få mejl när status ändras | E1 | Kund | Could | M | UC-5 | – |
| US-1.9 | Skriva ut följesedel | E1 | Kund | Should | S | UC-1 | V-4 |
| US-2.1 | Se nya ärenden i en inkorg | E2 | Koordinator | Must | S | UC-2 | V-5 |
| US-2.2 | Fördela ärende till verkstad | E2 | Koordinator | Must | M | UC-2 | V-6 |
| US-2.3 | Söka fram och markera kameran mottagen | E2 | Tekniker | Must | S | UC-2 | V-7, V-8 |
| US-2.4 | Filtrera alla ärenden på status och verkstad | E2 | Koordinator | Should | S | UC-2 | V-5 |
| US-2.5 | Se väntande offerter, längst väntan först | E2 | Koordinator | Should | S | UC-4 | V-5 |
| US-3.1 | Se min verkstads ärenden | E3 | Tekniker | Must | S | UC-6 | V-7 |
| US-3.2 | Uppdatera status med kommentar | E3 | Tekniker | Must | M | UC-6 | V-8 |
| US-3.3 | Skriva offert | E3 | Tekniker | Must | M | UC-3 | V-8 |
| US-4.1 | Logga in med min roll | E4 | Alla | Must | M | UC-0 | V-1 |
| US-4.2 | Skapa kundkonto | E4 | Kund | Must | S | UC-0 | V-1 |
| US-1.7 | Betala reparationen i portalen | E1 | Kund | Won't | – | – | – |
| US-2.6 | Boka frakt i portalen | E2 | Kund | Won't | – | – | – |
| US-1.8 | Flera kameror i ett ärende | E1 | Kund | Won't | – | – | – |
| MB-1 | Läsa någon annans ärende | E4 | Kund | Must | S | UC-5 | V-4 |
| MB-2 | Verkstad läser annan verkstads ärende | E4 | Tekniker | Must | S | UC-3, UC-6 | V-8 |
| MB-3 | Kund ändrar status eller belopp själv | E4 | Kund | Must | S | UC-4 | V-4 |
| MB-4 | Tekniker svarar på offerten åt kunden | E4 | Tekniker | Must | XS | UC-4 | V-8 |
| MB-5 | Gissa lösenord | E4 | Alla | Should | S | UC-0 | V-1 |

**Epics:** E1 Följa min reparation (Kund) · E2 Ta emot och fördela (Koordinator) · E3 Verkstad och offert (Tekniker) · E4 Konto och behörighet (alla).

---

## E1 Följa min reparation

### US-1.1 Anmäla reparation · Must · M

**Som** kund **vill jag** anmäla en kamera för reparation **så att** den kommer in hos servicen och jag får ett ärende att följa.

- **Givet** att jag är inloggad som kund, **när** jag fyller i modell, serienummer och felbeskrivning och skickar, **så** skapas ett ärende med status *Anmäld* som jag ser under Mina ärenden.
- **Givet** att jag kryssar i garanti, **när** jag skickar utan inköpsdatum, **så** sparas inget och jag får veta att inköpsdatum krävs.
- **Givet** att felbeskrivningen är tom, **när** jag skickar, **så** sparas inget och fältet markeras.
- **Givet** att anmälan har skickats, **när** ärendet visas, **så** står ärendenumret, att adressen visas när koordinatorn har valt verkstad, och att numret ska skrivas på en lapp i paketet (svaret 2026-12-11 i 02, ny fråga 2).

### US-1.2 Se mina ärenden · Must · S

**Som** kund **vill jag** se alla mina ärenden **så att** jag vet hur det går för varje kamera.

- **Givet** att jag har tre ärenden, **när** jag öppnar Mina ärenden, **så** ser jag tre rader med kamera, serienummer och nuvarande status.
- **Givet** att en annan kund har ärenden, **när** jag öppnar Mina ärenden, **så** syns inga av dem.
- **Givet** att jag inte har några ärenden, **när** jag öppnar sidan, **så** ser jag en länk till Ny anmälan.

### US-1.3 Se ett ärendes status och historik · Must · M

**Som** kund **vill jag** se vad som hänt med min kamera **så att** jag slipper mejla och fråga.

- **Givet** att teknikern har ändrat status två gånger, **när** jag öppnar ärendet, **så** ser jag båda ändringarna med datum och kommentar, nyast först.
- **Givet** att teknikern har skrivit en felorsak, **när** jag öppnar ärendet, **så** ser jag felorsaken.
- **Givet** att ärendet inte har fördelats än, **när** jag öppnar det, **så** ser jag inte vilken verkstad det kan hamna på.

### US-1.4 Godkänna eller neka offert · Must · M

**Som** kund **vill jag** godkänna eller neka offerten i portalen **så att** reparationen kan börja utan mejl fram och tillbaka.

- **Givet** att ärendet har status *Offert skickad*, **när** jag godkänner, **så** får ärendet status *Under reparation* och svaret sparas med tid.
- **Givet** att ärendet har status *Offert skickad*, **när** jag nekar, **så** får ärendet status *Klar för retur*.
- **Givet** att offerten redan är besvarad, **när** jag försöker svara igen, **så** ändras inget och jag ser mitt tidigare svar.

### US-1.5 Se beräknat klart-datum · Should · S

**Som** kund **vill jag** se när kameran beräknas vara klar **så att** jag kan planera mina uppdrag.

- **Givet** att offerten har en beräknad tid, **när** jag godkänner den, **så** visas ett beräknat klart-datum på ärendet.
- **Givet** att ingen tid är angiven, **när** jag öppnar ärendet, **så** visas inget datum (inte ett påhittat).

### US-1.6 Få mejl när status ändras · Could · M

**Som** kund **vill jag** få ett mejl när statusen ändras **så att** jag inte behöver logga in och titta.

- **Givet** att teknikern ändrar status, **när** ändringen sparas, **så** skickas ett mejl till kunden med den nya statusen och en länk till ärendet.
- **Givet** att mejlet inte går att skicka, **när** statusen sparas, **så** sparas statusen ändå.

### US-1.9 Skriva ut följesedel · Should · S

**Som** kund **vill jag** skriva ut en följesedel **så att** jag inte behöver skriva ärendenumret för hand (ny fråga 2).

- **Givet** ett ärende med status *Anmäld*, **när** jag väljer *Skriv ut följesedel*, **så** får jag en sida med ärendenummer, kamerans serienummer och verkstadens adress.
- **Givet** att ärendet redan är mottaget, **när** ärendet visas, **så** finns ingen knapp för följesedel.

---

## E2 Ta emot och fördela

### US-2.1 Se nya ärenden i en inkorg · Must · S

**Som** koordinator **vill jag** se alla nya ärenden på ett ställe **så att** inget blir liggande.

- **Givet** att två anmälda ärenden inte har någon verkstad, **när** jag öppnar inkorgen, **så** ser jag båda, äldst först.
- **Givet** att ett ärende har fått en verkstad, **när** jag öppnar inkorgen, **så** syns det inte längre där.
- **Givet** att jag är tekniker, **när** jag försöker öppna inkorgen, **så** nekas jag (403).

Ändrad 2026-12-12: inkorgen visar ärenden som väntar på verkstad, inte mottagna (svaret 2026-12-11 i 02).

### US-2.2 Fördela ärende till verkstad · Must · M

**Som** koordinator **vill jag** välja verkstad för ett nytt ärende, Göteborg eller en servicepartner, **så att** kunden skickar kameran direkt dit (A-9, svaret 2026-12-11 i 02).

- **Givet** ett anmält ärende utan verkstad, **när** jag väljer partner X och sparar, **så** syns ärendet hos partner X, och kunden ser partner X:s adress i ärendet.
- **Givet** att kameran inte är mottagen, **när** jag byter verkstad, **så** försvinner ärendet från den första verkstaden och kunden ser den nya adressen.
- **Givet** att kameran är mottagen, **när** jag försöker byta verkstad, **så** nekas det (409), eftersom paketen inte skickas vidare.
- **Givet** att ingen verkstad är vald, **när** jag sparar, **så** sparas inget.

Ändrad 2026-12-12: verkstaden väljs före *Mottagen*, och statusen ändras inte (svaret 2026-12-11 i 02).

### US-2.3 Söka fram och markera kameran mottagen · Must · S

**Som** tekniker **vill jag** söka på ärendenumret från lappen i paketet och markera kameran mottagen **så att** kunden ser att den är framme (A-1, ny fråga 2).

- **Givet** ett ärende med nummer R-2026-0043, **när** jag söker på numret, **så** visas ärendet.
- **Givet** ett nummer som inte finns på min verkstad, **när** jag söker, **så** visas inget ärende (MB-2).
- **Givet** ett ärende med status *Anmäld*, **när** jag markerar det mottaget, **så** får det status *Mottagen* och kunden ser det i historiken.
- **Givet** att jag är koordinator, **när** jag markerar ett ärende med status *Anmäld* mottaget, **så** fungerar det på samma sätt (reserv, A-1).
- **Givet** ett ärende som redan är mottaget, **när** jag öppnar det, **så** går det inte att markera det mottaget igen.
- **Givet** ett anmält ärende utan verkstad, **när** någon försöker markera det mottaget, **så** nekas det (409), eftersom kunden inte har fått någon adress (svaret 2026-12-11 i 02).

### US-2.4 Filtrera alla ärenden på status och verkstad · Should · S

**Som** koordinator **vill jag** filtrera ärendena **så att** jag ser var det står still.

- **Givet** ärenden på olika verkstäder, **när** jag väljer en verkstad, **så** ser jag bara den verkstadens ärenden.
- **Givet** att jag väljer status *Under reparation*, **när** listan visas, **så** har alla rader den statusen.

### US-2.5 Se väntande offerter, längst väntan först · Should · S

**Som** koordinator **vill jag** se offerter som kunden inte har svarat på, med den som väntat längst överst, **så att** jag kan påminna kunden innan 14 dagar har gått (A-4).

- **Givet** två obesvarade offerter, skickade för 12 och 3 dagar sedan, **när** jag öppnar listan, **så** står den på 12 dagar överst och båda visar antal dagar.
- **Givet** en offert som kunden har svarat på, **när** jag öppnar listan, **så** syns den inte.

---

## E3 Verkstad och offert

### US-3.1 Se min verkstads ärenden · Must · S

**Som** tekniker **vill jag** se de ärenden som skickats till min verkstad **så att** jag vet vilka kameror jag ska ta hand om.

- **Givet** att jag är tekniker i Göteborg, **när** jag öppnar listan, **så** ser jag Göteborgs ärenden och inga partnerärenden.
- **Givet** att jag är tekniker hos en partner, **när** jag öppnar listan, **så** ser jag bara ärenden tilldelade min partnerverkstad.

### US-3.2 Uppdatera status med kommentar · Must · M

**Som** tekniker **vill jag** ändra status och skriva en kommentar **så att** kunden ser hur långt reparationen har kommit.

- **Givet** ett ärende i *Mottagen*, **när** jag väljer *Felsökning*, **så** sparas det. Det steget gjorde koordinatorn förut när ärendet fördelades (ändrat 2026-12-12, svaret 2026-12-11 i 02).
- **Givet** ett ärende i *Under reparation*, **när** jag väljer *Klar för retur* och skriver en kommentar, **så** sparas båda och kunden ser dem.
- **Givet** ett ärende i *Felsökning*, **när** jag försöker sätta *Avslutad*, **så** nekas ändringen och jag ser vilka steg som är tillåtna.
- **Givet** ett ärende i *Offert skickad*, **när** jag försöker sätta *Under reparation*, **så** nekas ändringen (bara kunden kan godkänna).

### US-3.3 Skriva offert · Must · M

**Som** tekniker **vill jag** skriva felorsak, åtgärd, belopp och beräknad tid **så att** kunden kan ta ställning.

- **Givet** ett ärende i *Felsökning*, **när** jag skickar en offert med belopp 4 500 kr, **så** får ärendet status *Offert skickad* och kunden ser beloppet.
- **Givet** att beloppet är negativt eller tomt, **när** jag skickar, **så** sparas inget.
- **Givet** att en offert redan finns, **när** jag försöker skicka en till, **så** visas den befintliga.
- **Givet** ett ärende där garantin gäller, **när** jag kryssar i *Täcks av garantin* och skickar, **så** blir beloppet 0 kr, ärendet får status *Offert skickad* och kunden godkänner eller avböjer som vanligt (kundsvar 3).

---

## E4 Konto och behörighet

### US-4.1 Logga in med min roll · Must · M

**Som** användare **vill jag** logga in **så att** jag ser det som hör till min roll.

- **Givet** ett kundkonto, **när** jag loggar in, **så** hamnar jag på Mina ärenden.
- **Givet** ett teknikerkonto, **när** jag loggar in, **så** hamnar jag på Verkstadens ärenden.
- **Givet** ett koordinatorkonto, **när** jag loggar in, **så** hamnar jag i Inkorgen.
- **Givet** fel lösenord, **när** jag loggar in, **så** får jag samma meddelande som vid fel e-post.

### US-4.2 Skapa kundkonto · Must · S

**Som** fotograf **vill jag** skapa ett konto **så att** jag kan anmäla en reparation.

- **Givet** en e-post som inte används, **när** jag skapar konto, **så** får kontot rollen Kund (aldrig Tekniker eller Koordinator).
- **Givet** en e-post som redan används, **när** jag skapar konto, **så** skapas inget nytt konto.

### Won't (den här versionen)

- **US-1.7 Betala i portalen.** Caset: inga riktiga betalningar, offerter är bara siffror.
- **US-2.6 Boka frakt i portalen.** A-1: kunden skickar själv.
- **US-1.8 Flera kameror i ett ärende.** A-5: ett ärende per enhet.

**Struken:** US-3.4 *Markera garantiärende utan offert* (2026-12-09). Kunden svarade på fråga 3 att det alltid ska gå ut en offert, även vid garanti (0 kr). Garanti är nu ett kryss i US-3.3.

---

## Missbruksberättelser

Varje missbruksberättelse beskriver något som systemet ska **neka**. I Del B blir varje kriterium ett integrationstest som visar att anropet nekas.

### MB-1 Läsa någon annans ärende

**Som** illasinnad kund **vill jag** ändra ärende-id:t i adressen **så att** jag kan se en annan kunds kamera och offert.

- **Givet** att jag är inloggad som kund A, **när** jag hämtar ett ärende som tillhör kund B, **så** får jag 404 och inga uppgifter om ärendet.
- **Givet** att jag är inloggad som kund A, **när** jag hämtar listan över ärenden, **så** finns inga av kund B:s ärenden med, oavsett filter i anropet.

### MB-2 Verkstad läser eller ändrar en annan verkstads ärende

**Som** tekniker hos en servicepartner **vill jag** gissa ärende-id:n **så att** jag kan se ärenden som skickats till Göteborg eller till en konkurrent.

- **Givet** att jag är tekniker på partner X, **när** jag hämtar ett ärende tilldelat Göteborg, **så** får jag 404.
- **Givet** att jag är tekniker på partner X, **när** jag försöker ändra status eller skriva offert på ett ärende tilldelat Göteborg, **så** får jag 404 och ingenting ändras.

### MB-3 Kund ändrar status eller belopp själv

**Som** kund **vill jag** anropa API:t direkt **så att** jag kan sänka offertens belopp eller flytta ärendet till *Klar för retur*.

- **Givet** att jag är inloggad som kund, **när** jag anropar endpointen för att ändra status, **så** får jag 403.
- **Givet** att jag är inloggad som kund, **när** jag skickar ett nytt belopp i mitt svar på offerten, **så** ignoreras beloppet och offerten är oförändrad.

### MB-4 Tekniker svarar på offerten åt kunden

**Som** tekniker **vill jag** godkänna min egen offert **så att** jag kan börja reparera direkt.

- **Givet** att jag är inloggad som tekniker, **när** jag anropar endpointen för att godkänna en offert, **så** får jag 403 och offerten är obesvarad.

### MB-5 Gissa lösenord

**Som** angripare **vill jag** prova många lösenord på en känd e-post **så att** jag kommer in på kontot.

- **Givet** fem misslyckade inloggningar på samma konto inom 15 minuter, **när** jag försöker en sjätte gång, även med rätt lösenord, **så** nekas inloggningen (429) tills tiden har gått.
- **Givet** en e-post som inte finns, **när** jag loggar in, **så** är svaret detsamma som vid fel lösenord.
