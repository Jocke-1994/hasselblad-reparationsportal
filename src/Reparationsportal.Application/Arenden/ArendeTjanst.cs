using Reparationsportal.Domain;
using Reparationsportal.Domain.Entiteter;

namespace Reparationsportal.Application.Arenden;

public record NyAnmalan(string Modell, string Serienummer, string Felbeskrivning, bool Garanti, DateOnly? Inkopsdatum);

public record AnmaltArende(Guid Id, string Arendenummer, ArendeStatus Status);

/// <summary>En rad i en lista med ärenden.</summary>
public record ArendeRad(Guid Id, string Arendenummer, string Modell, string Serienummer, ArendeStatus Status, DateTimeOffset Skapad);

/// <summary>En rad i historiken som kunden ser: inte vem som ändrade (06, vilken data varje roll ser).</summary>
public record Handelse(ArendeStatus Status, string Kommentar, DateTimeOffset Tid);

/// <summary>Ärendet som kunden ser det. Verkstaden finns inte med, bara adressen medan kameran inte har skickats.</summary>
public record KundArende(
    Guid Id, string Arendenummer, string Modell, string Serienummer, string Felbeskrivning,
    bool Garanti, DateOnly? Inkopsdatum, ArendeStatus Status, DateTimeOffset Skapad,
    string? Felorsak, string? SkickaTill, IReadOnlyList<Handelse> Historik, OffertVy? Offert);

/// <summary>Offerten som kund och personal ser den (06: felorsak och offert syns för alla tre rollerna).</summary>
public record OffertVy(string Atgard, int BeloppKr, int BeraknadeDagar, bool Garanti, DateTimeOffset Skickad,
    OffertSvar Svar, DateTimeOffset? Besvarad);

public record NyOffert(string? Felorsak, string? Atgard, int? BeloppKr, int? BeraknadeDagar, bool Garanti);

/// <summary>
/// Vilka ärenden personalen får se: en tekniker bara sin verkstads (A-8, MB-2), koordinatorn alla.
/// Skapas bara genom de två metoderna, så att "alla" aldrig blir resultatet av ett id som saknas.
/// </summary>
public sealed record Synlighet
{
    public Guid? BaraVerkstad { get; }
    private Synlighet(Guid? verkstad) => BaraVerkstad = verkstad;
    public static Synlighet AllaVerkstader { get; } = new((Guid?)null);
    public static Synlighet Verkstad(Guid verkstadId) => new(verkstadId);
}

/// <summary>En rad i personalens listor. Har kundens namn, som kunden själv inte behöver.</summary>
public record VerkstadRad(Guid Id, string Arendenummer, string Modell, string Serienummer, ArendeStatus Status, DateTimeOffset Skapad, string KundNamn);

/// <summary>Ärendet som tekniker och koordinator ser det (06): med kund och verkstad, inte kundens e-post.</summary>
public record PersonalArende(
    Guid Id, string Arendenummer, string Modell, string Serienummer, string Felbeskrivning,
    bool Garanti, DateOnly? Inkopsdatum, ArendeStatus Status, DateTimeOffset Skapad,
    string? Felorsak, string KundNamn, string? Verkstad, IReadOnlyList<Handelse> Historik,
    IReadOnlyList<ArendeStatus> NastaSteg, OffertVy? Offert);

public class ArendeTjanst(IArendeLager lager, TimeProvider tid)
{
    private static readonly TimeZoneInfo Sverige = TimeZoneInfo.FindSystemTimeZoneById("Europe/Stockholm");

    /// <summary>US-1.1: kunden anmäler en kamera. Ger ärendenumret. Adressen kommer när koordinatorn valt verkstad.</summary>
    /// <exception cref="RegelFel">Om anmälan bryter mot en regel i domänen, t.ex. garanti utan inköpsdatum.</exception>
    public async Task<AnmaltArende> AnmalAsync(Guid kundId, NyAnmalan ny)
    {
        var nu = tid.GetUtcNow();
        // Datumet räknas i svensk tid, så att en anmälan strax efter midnatt får rätt dag och år.
        var idag = DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(nu, Sverige).DateTime);

        var arende = await lager.SparaNyttAsync(idag.Year, lopnummer => Arende.Anmal(
            kundId, lopnummer, ny.Modell, ny.Serienummer, ny.Felbeskrivning,
            ny.Garanti, ny.Inkopsdatum, nu, idag));

        return new AnmaltArende(arende.Id, arende.Arendenummer, arende.Status);
    }

    /// <summary>US-1.2: kundens egna ärenden, nyaste först.</summary>
    public Task<IReadOnlyList<ArendeRad>> MinaAsync(Guid kundId) => lager.HamtaForKundAsync(kundId);

    /// <summary>US-2.2: verkstäderna koordinatorn kan välja mellan.</summary>
    public Task<IReadOnlyList<Verkstad>> VerkstaderAsync() => lager.HamtaVerkstaderAsync();

    /// <summary>
    /// US-2.2: koordinatorn väljer verkstad. Kunden ser då verkstadens adress, och teknikerna där ser ärendet.
    /// Null om ärendet inte finns.
    /// </summary>
    /// <exception cref="RegelFel">Om verkstaden inte finns.</exception>
    /// <exception cref="StatusFel">Om kameran redan är mottagen.</exception>
    public async Task<PersonalArende?> ValjVerkstadAsync(Guid arendeId, Guid verkstadId)
    {
        var a = await lager.HamtaForAndringAsync(arendeId, Synlighet.AllaVerkstader);
        if (a is null) return null;
        if ((await lager.HamtaVerkstaderAsync()).All(v => v.Id != verkstadId))
        {
            throw new RegelFel("VerkstadId", "Välj en verkstad i listan.");
        }

        a.ValjVerkstad(verkstadId);
        await lager.SparaAsync();
        return await PersonalensAsync(arendeId, Synlighet.AllaVerkstader);
    }

    /// <summary>US-2.1: koordinatorns inkorg, nya ärenden som väntar på verkstad, äldst först.</summary>
    public Task<IReadOnlyList<VerkstadRad>> InkorgAsync() => lager.HamtaInkorgAsync();

    /// <summary>
    /// US-3.1: verkstadens ärenden som inte är avslutade, äldst först. Anmälda finns med, så att teknikern
    /// ser vilka paket som är på väg. Avslutade ärenden är klara för verkstaden och tas bort ur listan.
    /// </summary>
    public Task<IReadOnlyList<VerkstadRad>> PagaendeAsync(Synlighet synlighet) => lager.HamtaPagaendeAsync(synlighet);

    /// <summary>US-2.3: söker på ärendenumret från lappen i paketet. Ett nummer som inte går att tolka ger en tom lista.</summary>
    public async Task<IReadOnlyList<VerkstadRad>> SokAsync(string nummer, Synlighet synlighet) =>
        Arende.TolkaNummer(nummer, out var ar, out var lopnummer)
            ? await lager.SokPaNummerAsync(ar, lopnummer, synlighet)
            : [];

    /// <summary>Ett ärende för tekniker eller koordinator. Null om det inte finns eller ligger på en annan verkstad.</summary>
    public async Task<PersonalArende?> PersonalensAsync(Guid arendeId, Synlighet synlighet)
    {
        var hittat = await lager.HamtaForPersonalAsync(arendeId, synlighet);
        if (hittat is not var (a, kundNamn)) return null;

        return new PersonalArende(a.Id, a.Arendenummer, a.Modell, a.Serienummer, a.Felbeskrivning,
            a.Garanti, a.Inkopsdatum, a.Status, a.Skapad, a.Felorsak, kundNamn, a.Verkstad?.Namn, NyastForst(a), a.NastaSteg, TillVy(a.Offert));
    }

    /// <summary>US-2.3: kameran har kommit fram. Null om ärendet inte finns för den här användaren.</summary>
    /// <exception cref="StatusFel">Om ärendet redan är mottaget eller saknar verkstad.</exception>
    public async Task<PersonalArende?> MarkeraMottagenAsync(Guid arendeId, Guid av, Synlighet synlighet)
    {
        var a = await lager.HamtaForAndringAsync(arendeId, synlighet);
        if (a is null) return null;

        a.MarkeraMottagen(av, tid.GetUtcNow());
        await lager.SparaAsync();
        return await PersonalensAsync(arendeId, synlighet);
    }

    /// <summary>US-3.2: teknikern flyttar ärendet ett steg med en kommentar. Null om ärendet inte finns på verkstaden.</summary>
    /// <exception cref="StatusFel">Om steget inte är tillåtet.</exception>
    /// <exception cref="RegelFel">Om kommentaren är för lång.</exception>
    public async Task<PersonalArende?> UppdateraStatusAsync(
        Guid arendeId, ArendeStatus ny, string? kommentar, Guid av, Synlighet synlighet)
    {
        var a = await lager.HamtaForAndringAsync(arendeId, synlighet);
        if (a is null) return null;

        a.UppdateraStatus(ny, kommentar, av, tid.GetUtcNow());
        await lager.SparaAsync();
        return await PersonalensAsync(arendeId, synlighet);
    }

    /// <summary>US-1.4: kunden godkänner eller nekar offerten. Null om ärendet inte finns eller är någon annans (MB-1).</summary>
    /// <exception cref="StatusFel">Om det inte finns någon offert eller den redan är besvarad.</exception>
    public async Task<KundArende?> SvaraPaOffertAsync(Guid arendeId, Guid kundId, bool godkann)
    {
        var a = await lager.HamtaKundensForAndringAsync(arendeId, kundId);
        if (a is null) return null;

        a.SvaraPaOffert(godkann, kundId, tid.GetUtcNow());
        await lager.SparaAsync();
        return await KundensAsync(arendeId, kundId);
    }

    /// <summary>US-3.3: teknikern skickar felorsak och offert. Null om ärendet inte finns på verkstaden (MB-2).</summary>
    /// <exception cref="StatusFel">Om offerten redan finns eller ärendet inte är i Felsökning.</exception>
    /// <exception cref="RegelFel">Om ett fält saknas eller är fel.</exception>
    public async Task<PersonalArende?> SkickaOffertAsync(Guid arendeId, NyOffert ny, Guid av, Synlighet synlighet)
    {
        var a = await lager.HamtaForAndringAsync(arendeId, synlighet);
        if (a is null) return null;

        a.SkickaOffert(ny.Felorsak, ny.Atgard, ny.BeloppKr, ny.BeraknadeDagar, ny.Garanti, av, tid.GetUtcNow());
        await lager.SparaAsync();
        return await PersonalensAsync(arendeId, synlighet);
    }

    private static OffertVy? TillVy(Offert? o) =>
        o is null ? null : new OffertVy(o.Atgard, o.BeloppKr, o.BeraknadeDagar, o.Garanti, o.Skickad, o.Svar, o.Besvarad);

    private static List<Handelse> NyastForst(Arende a) =>
        a.Historik.OrderByDescending(h => h.Tid).Select(h => new Handelse(h.Status, h.Kommentar, h.Tid)).ToList();

    /// <summary>US-1.3: ett av kundens ärenden med historiken, nyaste först. Null om ärendet inte finns eller är någon annans.</summary>
    public async Task<KundArende?> KundensAsync(Guid arendeId, Guid kundId)
    {
        var a = await lager.HamtaKundensAsync(arendeId, kundId);
        if (a is null) return null;

        return new KundArende(a.Id, a.Arendenummer, a.Modell, a.Serienummer, a.Felbeskrivning,
            a.Garanti, a.Inkopsdatum, a.Status, a.Skapad, a.Felorsak, a.AdressAttSkickaTill, NyastForst(a), TillVy(a.Offert));
    }
}
