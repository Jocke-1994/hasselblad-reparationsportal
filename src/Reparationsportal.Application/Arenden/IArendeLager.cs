using Reparationsportal.Domain.Entiteter;

namespace Reparationsportal.Application.Arenden;

/// <summary>Där ärendena sparas. Infrastrukturen skriver mot databasen, så att Application inte behöver känna till EF Core.</summary>
public interface IArendeLager
{
    /// <summary>Alla verkstäder, Göteborg först och sedan partnerna i bokstavsordning.</summary>
    Task<IReadOnlyList<Verkstad>> HamtaVerkstaderAsync();

    /// <summary>US-3.1: ärendena användaren får se som inte är avslutade, äldst först.</summary>
    Task<IReadOnlyList<VerkstadRad>> HamtaPagaendeAsync(Synlighet synlighet);

    /// <summary>Ett av kundens ärenden för att ändras, med historik och offert. Null om det inte finns eller är någon annans.</summary>
    Task<Arende?> HamtaKundensForAndringAsync(Guid arendeId, Guid kundId);

    /// <summary>US-2.1: anmälda ärenden utan verkstad, äldst först. Bara för koordinatorn.</summary>
    Task<IReadOnlyList<VerkstadRad>> HamtaInkorgAsync();

    /// <summary>
    /// Sparar ett nytt ärende med nästa lediga löpnummer för året. <paramref name="skapa"/> får löpnumret
    /// och bygger ärendet. Om två anmälningar får samma nummer samtidigt försöker lagret igen med nästa.
    /// </summary>
    Task<Arende> SparaNyttAsync(int ar, Func<int, Arende> skapa);

    /// <summary>Kundens egna ärenden, nyaste först. Bara det som listan behöver.</summary>
    Task<IReadOnlyList<ArendeRad>> HamtaForKundAsync(Guid kundId);

    /// <summary>Ärenden med ett visst nummer som personalen får se. Högst ett, men en lista gör att tomt inte blir ett fel.</summary>
    Task<IReadOnlyList<VerkstadRad>> SokPaNummerAsync(int ar, int lopnummer, Synlighet synlighet);

    /// <summary>Ett ärende med historik, verkstad och kundens namn, om personalen får se det. Annars null.</summary>
    Task<(Arende Arende, string KundNamn)?> HamtaForPersonalAsync(Guid arendeId, Synlighet synlighet);

    /// <summary>Ett ärende som ska ändras, om personalen får se det. Spara med <see cref="SparaAsync"/>.</summary>
    Task<Arende?> HamtaForAndringAsync(Guid arendeId, Synlighet synlighet);

    Task SparaAsync();

    /// <summary>Ett ärende med historik och verkstad, men bara om det tillhör kunden. Annars null.</summary>
    Task<Arende?> HamtaKundensAsync(Guid arendeId, Guid kundId);
}
