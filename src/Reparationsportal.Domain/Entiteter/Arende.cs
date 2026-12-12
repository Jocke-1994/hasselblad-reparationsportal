namespace Reparationsportal.Domain.Entiteter;

/// <summary>Ett reparationsärende för en kamera. Ett ärende per kamera (A-5).</summary>
public class Arende
{
    public Guid Id { get; private set; }

    /// <summary>Löpnummer inom året. Unikt tillsammans med Ar och ger ärendenumret.</summary>
    public int Lopnummer { get; private set; }
    public int Ar { get; private set; }
    public string Arendenummer => Nummer(Ar, Lopnummer);

    /// <summary>Formatet på ärendenumret, t.ex. R-2026-0042. Används också när listor hämtar bara år och löpnummer.</summary>
    public static string Nummer(int ar, int lopnummer) => $"R-{ar}-{lopnummer:D4}";

    /// <summary>
    /// Tolkar ett ärendenummer som någon har skrivit av från en lapp. Tål små bokstäver, mellanslag runt
    /// och att nollorna saknas (r-2026-43). Ger false om texten inte ser ut som ett ärendenummer.
    /// </summary>
    public static bool TolkaNummer(string? text, out int ar, out int lopnummer)
    {
        ar = lopnummer = 0;
        var delar = (text ?? string.Empty).Trim().Split('-');
        return delar.Length == 3
            && delar[0].Equals("R", StringComparison.OrdinalIgnoreCase)
            && delar[1].Length == 4 && int.TryParse(delar[1], out ar)
            && delar[2].Length is > 0 and <= 6 && int.TryParse(delar[2], out lopnummer)
            && lopnummer > 0;
    }

    public Guid KundId { get; private set; }
    /// <summary>Verkstaden som lagar kameran. Tom tills koordinatorn har valt (US-2.2, svaret 2026-12-11 om A-11).</summary>
    public Guid? VerkstadId { get; private set; }
    public Verkstad? Verkstad { get; private set; }
    public string Modell { get; private set; } = string.Empty;
    public string Serienummer { get; private set; } = string.Empty;
    public string Felbeskrivning { get; private set; } = string.Empty;
    public bool Garanti { get; private set; }
    public DateOnly? Inkopsdatum { get; private set; }
    public ArendeStatus Status { get; private set; }

    /// <summary>Vad teknikern hittade vid felsökningen. Skrivs av teknikern (US-3.3), visas för kunden (US-1.3).</summary>
    public string? Felorsak { get; private set; }
    public DateTimeOffset Skapad { get; private set; }

    /// <summary>Teknikerns offert. Null tills den är skickad (US-3.3).</summary>
    public Offert? Offert { get; private set; }

    private readonly List<Statushandelse> _historik = [];
    public IReadOnlyList<Statushandelse> Historik => _historik;

    private Arende() { } // för EF Core

    /// <summary>
    /// Adressen kunden ska skicka kameran till: den verkstad koordinatorn valt. Tom innan koordinatorn
    /// har valt, och efter att kameran har kommit fram.
    /// </summary>
    public string? AdressAttSkickaTill => Status == ArendeStatus.Anmald ? Verkstad?.Adress : null;

    /// <summary>
    /// UC-1: kunden anmäler en kamera. Ärendet får status Anmäld men ingen verkstad.
    /// Koordinatorn väljer verkstad innan kunden skickar paketet (US-2.2).
    /// </summary>
    /// <param name="nu">Tiden i UTC, för historiken.</param>
    /// <param name="idag">Dagens datum i Sverige. Ger året i ärendenumret och gränsen för inköpsdatum.</param>
    /// <exception cref="RegelFel">Om garanti är ikryssat utan inköpsdatum, eller om inköpsdatumet ligger i framtiden.</exception>
    public static Arende Anmal(
        Guid kundId, int lopnummer, string modell, string serienummer,
        string felbeskrivning, bool garanti, DateOnly? inkopsdatum, DateTimeOffset nu, DateOnly idag)
    {
        if (garanti && inkopsdatum is null)
        {
            throw new RegelFel(nameof(Inkopsdatum), "Inköpsdatum krävs vid garanti.");
        }
        if (inkopsdatum > idag)
        {
            throw new RegelFel(nameof(Inkopsdatum), "Inköpsdatum kan inte ligga i framtiden.");
        }

        var arende = new Arende
        {
            Id = Guid.NewGuid(),
            Ar = idag.Year,
            Lopnummer = lopnummer,
            KundId = kundId,
            Modell = modell.Trim(),
            Serienummer = serienummer.Trim(),
            Felbeskrivning = felbeskrivning.Trim(),
            Garanti = garanti,
            // Utan garanti behövs inget datum, så det sparas inte heller.
            Inkopsdatum = garanti ? inkopsdatum : null,
            Skapad = nu,
        };
        arende.BytStatus(ArendeStatus.Anmald, string.Empty, kundId, nu);
        return arende;
    }

    /// <summary>
    /// UC-2: paketet har kommit till verkstaden. Teknikern där markerar det, eller koordinatorn som reserv (A-1).
    /// Går bara när ärendet är Anmält, så att samma paket inte kan tas emot två gånger, och när det har en
    /// verkstad: utan verkstad har kunden ingen adress och kan inte ha skickat något.
    /// </summary>
    /// <exception cref="StatusFel">Om ärendet inte har status Anmäld eller saknar verkstad.</exception>
    public void MarkeraMottagen(Guid av, DateTimeOffset nu)
    {
        if (Status == ArendeStatus.Anmald && VerkstadId is null)
        {
            throw new StatusFel("Ärendet har ingen verkstad än. Koordinatorn väljer verkstad först.");
        }
        if (Status != ArendeStatus.Anmald)
        {
            throw new StatusFel("Ärendet är redan mottaget.");
        }
        BytStatus(ArendeStatus.Mottagen, "Kameran har kommit fram.", av, nu);
    }

    /// <summary>
    /// US-2.2, UC-2 steg 3: koordinatorn väljer verkstaden som ska laga kameran. Går att byta så länge kameran
    /// inte har kommit fram, men inte efter, eftersom paketen inte skickas vidare (svaret 2026-12-11).
    /// Statusen ändras inte: ärendet är Anmält tills kameran är mottagen.
    /// </summary>
    /// <exception cref="StatusFel">Om ärendet inte längre har status Anmäld.</exception>
    public void ValjVerkstad(Guid verkstadId)
    {
        if (Status != ArendeStatus.Anmald)
        {
            throw new StatusFel("Kameran är redan mottagen. Verkstaden går inte att byta.");
        }
        VerkstadId = verkstadId;
    }

    public const int MaxKommentar = 1000;

    /// <summary>
    /// Stegen teknikern själv väljer i UC-6. Övriga byten har egna åtgärder med egna regler: Mottagen (US-2.3),
    /// Offert skickad när offerten skrivs (US-3.3) och Under reparation när kunden godkänner (US-1.4).
    /// </summary>
    private static readonly Dictionary<ArendeStatus, ArendeStatus[]> TeknikernsSteg = new()
    {
        [ArendeStatus.Mottagen] = [ArendeStatus.Felsokning],
        [ArendeStatus.UnderReparation] = [ArendeStatus.KlarForRetur],
        [ArendeStatus.KlarForRetur] = [ArendeStatus.Avslutad],
    };

    /// <summary>De statusar teknikern kan välja härnäst. Tom när nästa steg är någon annans eller en egen åtgärd.</summary>
    public IReadOnlyList<ArendeStatus> NastaSteg => TeknikernsSteg.GetValueOrDefault(Status, []);

    /// <summary>
    /// US-3.2, UC-6: teknikern flyttar ärendet ett steg och kan skriva en kommentar till kunden.
    /// Bara stegen i <see cref="NastaSteg"/> går, så att historiken alltid följer statusdiagrammet.
    /// </summary>
    /// <exception cref="StatusFel">Om steget inte är tillåtet från nuvarande status. Meddelandet säger vad som går.</exception>
    /// <exception cref="RegelFel">Om kommentaren är för lång.</exception>
    public void UppdateraStatus(ArendeStatus ny, string? kommentar, Guid av, DateTimeOffset nu)
    {
        if (!NastaSteg.Contains(ny))
        {
            throw new StatusFel(VarforInte(ny));
        }
        var text = kommentar?.Trim() ?? string.Empty;
        if (text.Length > MaxKommentar)
        {
            throw new RegelFel("Kommentar", $"Högst {MaxKommentar} tecken.");
        }
        BytStatus(ny, text, av, nu);
    }

    public const int MaxText = 2000;
    public const int MaxBeloppKr = 1_000_000;
    public const int MaxDagar = 365;

    /// <summary>
    /// US-3.3, UC-3: teknikern skriver felorsak och offert, och ärendet får status Offert skickad (UC-6 ingår).
    /// Gäller garantin blir beloppet 0 kr, oavsett vad som står i beloppet. Kunden svarar ändå (kundsvar 3).
    /// </summary>
    /// <exception cref="StatusFel">Om en offert redan finns, eller om ärendet inte är i Felsökning.</exception>
    /// <exception cref="RegelFel">Om ett fält saknas eller ligger utanför gränserna. Fältet står i felet.</exception>
    public void SkickaOffert(
        string? felorsak, string? atgard, int? beloppKr, int? beraknadeDagar, bool garanti, Guid av, DateTimeOffset nu)
    {
        // Offerten först: kriteriet "en offert finns redan" ska ge det svaret även när statusen har gått vidare.
        if (Offert is not null)
        {
            throw new StatusFel("Offerten är redan skickad.");
        }
        if (Status != ArendeStatus.Felsokning)
        {
            throw new StatusFel($"Offerten skrivs när ärendet är i Felsökning. Nu är det {Status.Namn()}.");
        }

        var orsak = Kravs(felorsak, nameof(Felorsak), "Skriv vad som är fel.");
        var gora = Kravs(atgard, "Atgard", "Skriv vad som ska göras.");
        var belopp = garanti ? 0 : beloppKr ?? -1;
        if (belopp is < 0 or > MaxBeloppKr)
        {
            throw new RegelFel("BeloppKr", "Ange ett belopp i hela kronor, 0 eller mer.");
        }
        if (beraknadeDagar is not (>= 1 and <= MaxDagar))
        {
            throw new RegelFel("BeraknadeDagar", $"Ange beräknad tid, 1–{MaxDagar} arbetsdagar.");
        }

        Felorsak = orsak;
        Offert = new Offert
        {
            Id = Guid.NewGuid(),
            ArendeId = Id,
            Atgard = gora,
            BeloppKr = belopp,
            BeraknadeDagar = beraknadeDagar.Value,
            Garanti = garanti,
            Skickad = nu,
            Svar = OffertSvar.Obesvarad,
        };
        BytStatus(ArendeStatus.OffertSkickad, "Offerten är klar. Godkänn eller neka den här i ärendet.", av, nu);
    }

    /// <summary>
    /// US-1.4, UC-4: kunden godkänner eller nekar offerten. Godkänd ger Under reparation, nekad ger
    /// Klar för retur och kameran skickas tillbaka oreparerad (A-4). Svaret går inte att ändra.
    /// Bara beslutet tas emot, så kunden kan aldrig ändra belopp eller annat i offerten (MB-3).
    /// </summary>
    /// <exception cref="StatusFel">Om det inte finns någon offert, eller om den redan är besvarad.</exception>
    public void SvaraPaOffert(bool godkann, Guid kundId, DateTimeOffset nu)
    {
        if (Offert is null)
        {
            throw new StatusFel("Det finns ingen offert att svara på än.");
        }
        if (Offert.Svar != OffertSvar.Obesvarad)
        {
            var svar = Offert.Svar == OffertSvar.Godkand ? "godkänd" : "nekad";
            throw new StatusFel($"Offerten är redan {svar}. Svaret går inte att ändra.");
        }
        if (Status != ArendeStatus.OffertSkickad)
        {
            throw new StatusFel($"Ärendet väntar inte på ett svar. Nu är det {Status.Namn()}.");
        }

        Offert.Svar = godkann ? OffertSvar.Godkand : OffertSvar.Nekad;
        Offert.Besvarad = nu;
        if (godkann)
        {
            BytStatus(ArendeStatus.UnderReparation, "Offerten är godkänd. Reparationen kan börja.", kundId, nu);
        }
        else
        {
            BytStatus(ArendeStatus.KlarForRetur, "Offerten är nekad. Kameran skickas tillbaka oreparerad.", kundId, nu);
        }
    }

    private static string Kravs(string? text, string falt, string meddelande)
    {
        var trimmad = text?.Trim() ?? string.Empty;
        if (trimmad.Length == 0) throw new RegelFel(falt, meddelande);
        if (trimmad.Length > MaxText) throw new RegelFel(falt, $"Högst {MaxText} tecken.");
        return trimmad;
    }

    private string VarforInte(ArendeStatus ny) => Status switch
    {
        ArendeStatus.Anmald => "Kameran är inte mottagen än. Markera den mottagen först.",
        ArendeStatus.Felsokning => $"{ny.Namn()} går inte från Felsökning. Nästa steg är att skriva offerten.",
        ArendeStatus.OffertSkickad => "Ärendet väntar på kundens svar på offerten. Bara kunden kan godkänna den.",
        ArendeStatus.Avslutad => "Ärendet är avslutat.",
        _ => $"{ny.Namn()} går inte från {Status.Namn()}. Tillåtet: {string.Join(" eller ", NastaSteg.Select(s => s.Namn()))}.",
    };

    /// <summary>Byter status och sparar ändringen i historiken. Alla statusbyten går hit, så att historiken alltid stämmer.</summary>
    private void BytStatus(ArendeStatus ny, string kommentar, Guid av, DateTimeOffset nu)
    {
        Status = ny;
        _historik.Add(new Statushandelse
        {
            Id = Guid.NewGuid(),
            ArendeId = Id,
            Status = ny,
            Kommentar = kommentar,
            AndradAv = av,
            Tid = nu,
        });
    }

}
