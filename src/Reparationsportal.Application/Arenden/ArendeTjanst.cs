using Reparationsportal.Domain;
using Reparationsportal.Domain.Entiteter;

namespace Reparationsportal.Application.Arenden;

public record NyAnmalan(string Modell, string Serienummer, string Felbeskrivning, bool Garanti, DateOnly? Inkopsdatum);

public record AnmaltArende(Guid Id, string Arendenummer, ArendeStatus Status, string VerkstadNamn, string VerkstadAdress);

/// <summary>En rad i en lista med ärenden.</summary>
public record ArendeRad(Guid Id, string Arendenummer, string Modell, string Serienummer, ArendeStatus Status, DateTimeOffset Skapad);

/// <summary>En rad i historiken som kunden ser: inte vem som ändrade (06, vilken data varje roll ser).</summary>
public record Handelse(ArendeStatus Status, string Kommentar, DateTimeOffset Tid);

/// <summary>Ärendet som kunden ser det. Verkstaden finns inte med, bara adressen medan kameran inte har skickats.</summary>
public record KundArende(
    Guid Id, string Arendenummer, string Modell, string Serienummer, string Felbeskrivning,
    bool Garanti, DateOnly? Inkopsdatum, ArendeStatus Status, DateTimeOffset Skapad,
    string? Felorsak, string? SkickaTill, IReadOnlyList<Handelse> Historik);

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

    /// <summary>US-1.3: ett av kundens ärenden med historiken, nyaste först. Null om ärendet inte finns eller är någon annans.</summary>
    public async Task<KundArende?> KundensAsync(Guid arendeId, Guid kundId)
    {
        var a = await lager.HamtaKundensAsync(arendeId, kundId);
        if (a is null) return null;

        var historik = a.Historik
            .OrderByDescending(h => h.Tid)
            .Select(h => new Handelse(h.Status, h.Kommentar, h.Tid))
            .ToList();
        return new KundArende(a.Id, a.Arendenummer, a.Modell, a.Serienummer, a.Felbeskrivning,
            a.Garanti, a.Inkopsdatum, a.Status, a.Skapad, a.Felorsak, a.AdressAttSkickaTill, historik);
    }
}
