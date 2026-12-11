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
