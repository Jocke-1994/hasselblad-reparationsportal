namespace Reparationsportal.Domain;

/// <summary>Ärendets statusar, i den ordning de kommer (statusdiagrammet i 03 Use cases).</summary>
public enum ArendeStatus
{
    Anmald,
    Mottagen,
    Felsokning,
    OffertSkickad,
    UnderReparation,
    KlarForRetur,
    Avslutad,
}

public static class ArendeStatusText
{
    /// <summary>Statusen som den skrivs för människor, i felmeddelanden från domänen.</summary>
    public static string Namn(this ArendeStatus status) => status switch
    {
        ArendeStatus.Anmald => "Anmäld",
        ArendeStatus.Mottagen => "Mottagen",
        ArendeStatus.Felsokning => "Felsökning",
        ArendeStatus.OffertSkickad => "Offert skickad",
        ArendeStatus.UnderReparation => "Under reparation",
        ArendeStatus.KlarForRetur => "Klar för retur",
        ArendeStatus.Avslutad => "Avslutad",
        _ => status.ToString(),
    };
}
