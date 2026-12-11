using Reparationsportal.Domain.Entiteter;

namespace Reparationsportal.Application.Arenden;

/// <summary>Där ärendena sparas. Infrastrukturen skriver mot databasen, så att Application inte behöver känna till EF Core.</summary>
public interface IArendeLager
{
    /// <summary>Verkstaden i Göteborg, dit alla nya ärenden går (A-11).</summary>
    Task<Verkstad> HamtaMottagandeVerkstadAsync();

    /// <summary>
    /// Sparar ett nytt ärende med nästa lediga löpnummer för året. <paramref name="skapa"/> får löpnumret
    /// och bygger ärendet. Om två anmälningar får samma nummer samtidigt försöker lagret igen med nästa.
    /// </summary>
    Task<Arende> SparaNyttAsync(int ar, Func<int, Arende> skapa);

    /// <summary>Kundens egna ärenden, nyaste först. Bara det som listan behöver.</summary>
    Task<IReadOnlyList<ArendeRad>> HamtaForKundAsync(Guid kundId);

    /// <summary>Ett ärende med historik och verkstad, men bara om det tillhör kunden. Annars null.</summary>
    Task<Arende?> HamtaKundensAsync(Guid arendeId, Guid kundId);
}
