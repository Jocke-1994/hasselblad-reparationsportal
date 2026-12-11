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
    public Guid VerkstadId { get; private set; }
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

    private readonly List<Statushandelse> _historik = [];
    public IReadOnlyList<Statushandelse> Historik => _historik;

    private Arende() { } // för EF Core

    /// <summary>
    /// Adressen kunden ska skicka kameran till. Visas bara medan ärendet är Anmält, alltså innan kameran
    /// har kommit fram. Då ligger alla ärenden i Göteborg (A-11), så adressen säger inget om var kameran lagas.
    /// </summary>
    public string? AdressAttSkickaTill => Status == ArendeStatus.Anmald ? Verkstad?.Adress : null;

    /// <summary>
    /// UC-1: kunden anmäler en kamera. Ärendet får status Anmäld och hamnar på
    /// verkstaden i Göteborg, dit alla paket skickas (A-11).
    /// </summary>
    /// <param name="nu">Tiden i UTC, för historiken.</param>
    /// <param name="idag">Dagens datum i Sverige. Ger året i ärendenumret och gränsen för inköpsdatum.</param>
    /// <exception cref="RegelFel">Om garanti är ikryssat utan inköpsdatum, eller om inköpsdatumet ligger i framtiden.</exception>
    public static Arende Anmal(
        Guid kundId, Guid goteborgId, int lopnummer, string modell, string serienummer,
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
            VerkstadId = goteborgId,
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
    /// UC-2 steg 2: paketet har kommit till Göteborg. Teknikern markerar det, eller koordinatorn som reserv (A-1).
    /// Går bara när ärendet är Anmält, så att samma paket inte kan tas emot två gånger.
    /// </summary>
    /// <exception cref="StatusFel">Om ärendet inte har status Anmäld.</exception>
    public void MarkeraMottagen(Guid av, DateTimeOffset nu)
    {
        if (Status != ArendeStatus.Anmald)
        {
            throw new StatusFel("Ärendet är redan mottaget.");
        }
        BytStatus(ArendeStatus.Mottagen, "Kameran har kommit fram.", av, nu);
    }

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
