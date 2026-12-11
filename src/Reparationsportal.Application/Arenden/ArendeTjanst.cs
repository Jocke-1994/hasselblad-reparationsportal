using Reparationsportal.Domain;
using Reparationsportal.Domain.Entiteter;

namespace Reparationsportal.Application.Arenden;

public record NyAnmalan(string Modell, string Serienummer, string Felbeskrivning, bool Garanti, DateOnly? Inkopsdatum);

public record AnmaltArende(Guid Id, string Arendenummer, ArendeStatus Status, string VerkstadNamn, string VerkstadAdress);

/// <summary>En rad i en lista med ärenden.</summary>
public record ArendeRad(Guid Id, string Arendenummer, string Modell, string Serienummer, ArendeStatus Status, DateTimeOffset Skapad);

public class ArendeTjanst(IArendeLager lager, TimeProvider tid)
{
    private static readonly TimeZoneInfo Sverige = TimeZoneInfo.FindSystemTimeZoneById("Europe/Stockholm");

    /// <summary>US-1.1: kunden anmäler en kamera. Ger ärendenumret och adressen dit paketet ska.</summary>
    /// <exception cref="RegelFel">Om anmälan bryter mot en regel i domänen, t.ex. garanti utan inköpsdatum.</exception>
    public async Task<AnmaltArende> AnmalAsync(Guid kundId, NyAnmalan ny)
    {
        var nu = tid.GetUtcNow();
        // Datumet räknas i svensk tid, så att en anmälan strax efter midnatt får rätt dag och år.
        var idag = DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(nu, Sverige).DateTime);
        var goteborg = await lager.HamtaMottagandeVerkstadAsync();

        var arende = await lager.SparaNyttAsync(idag.Year, lopnummer => Arende.Anmal(
            kundId, goteborg.Id, lopnummer, ny.Modell, ny.Serienummer, ny.Felbeskrivning,
            ny.Garanti, ny.Inkopsdatum, nu, idag));

        return new AnmaltArende(arende.Id, arende.Arendenummer, arende.Status, goteborg.Namn, goteborg.Adress);
    }

    /// <summary>US-1.2: kundens egna ärenden, nyaste först.</summary>
    public Task<IReadOnlyList<ArendeRad>> MinaAsync(Guid kundId) => lager.HamtaForKundAsync(kundId);
}
