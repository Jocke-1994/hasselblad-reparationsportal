namespace Reparationsportal.Domain.Entiteter;

/// <summary>En rad i ärendets historik. Sparas vid varje statusändring, så att M-1 och M-2 går att räkna fram.</summary>
public class Statushandelse
{
    public Guid Id { get; set; }
    public Guid ArendeId { get; set; }
    public ArendeStatus Status { get; set; }
    public string Kommentar { get; set; } = string.Empty;
    public Guid AndradAv { get; set; }
    public DateTimeOffset Tid { get; set; }
}
