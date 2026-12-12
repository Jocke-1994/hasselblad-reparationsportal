using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Reparationsportal.Application.Arenden;
using Reparationsportal.Domain;
using Reparationsportal.Domain.Entiteter;
using Reparationsportal.Infrastructure.Data;

namespace Reparationsportal.Infrastructure.Arenden;

public class ArendeLager(AppDbContext db) : IArendeLager
{
    private const int MaxForsok = 3;

    public async Task<Arende> SparaNyttAsync(int ar, Func<int, Arende> skapa)
    {
        for (var forsok = 1; ; forsok++)
        {
            var hogsta = await db.Arenden.Where(a => a.Ar == ar).MaxAsync(a => (int?)a.Lopnummer) ?? 0;
            var arende = skapa(hogsta + 1);
            db.Arenden.Add(arende);
            try
            {
                await db.SaveChangesAsync();
                return arende;
            }
            catch (DbUpdateException e) when (forsok < MaxForsok && ArUnikKrock(e))
            {
                // Någon annan tog numret mellan läsningen och sparandet. Släpp ärendet och försök med nästa nummer.
                db.ChangeTracker.Clear();
            }
        }
    }

    public async Task<IReadOnlyList<ArendeRad>> HamtaForKundAsync(Guid kundId)
    {
        // Ärendenumret finns inte i databasen, så frågan hämtar år och löpnummer och bygger numret efteråt.
        var rader = await db.Arenden
            .Where(a => a.KundId == kundId)
            .OrderByDescending(a => a.Skapad).ThenByDescending(a => a.Lopnummer)
            .Select(a => new { a.Id, a.Ar, a.Lopnummer, a.Modell, a.Serienummer, a.Status, a.Skapad })
            .ToListAsync();
        return rader
            .Select(a => new ArendeRad(a.Id, Arende.Nummer(a.Ar, a.Lopnummer), a.Modell, a.Serienummer, a.Status, a.Skapad))
            .ToList();
    }

    public Task<IReadOnlyList<VerkstadRad>> SokPaNummerAsync(int ar, int lopnummer, Synlighet synlighet) =>
        MedKundnamnAsync(Synliga(synlighet).Where(a => a.Ar == ar && a.Lopnummer == lopnummer));

    public async Task<IReadOnlyList<Verkstad>> HamtaVerkstaderAsync() =>
        await db.Verkstader.AsNoTracking().OrderBy(v => v.ArPartner).ThenBy(v => v.Namn).ToListAsync();

    public Task<IReadOnlyList<VerkstadRad>> HamtaPagaendeAsync(Synlighet synlighet) =>
        MedKundnamnAsync(Synliga(synlighet)
            .Where(a => a.Status != ArendeStatus.Avslutad)
            .OrderBy(a => a.Skapad).ThenBy(a => a.Lopnummer));

    public Task<IReadOnlyList<VerkstadRad>> HamtaInkorgAsync() =>
        // Ett ärende utan verkstad har alltid status Anmäld (det går inte att ta emot), men båda villkoren
        // står med så att frågan säger vad inkorgen är: nya ärenden som väntar på att koordinatorn väljer.
        MedKundnamnAsync(db.Arenden
            .Where(a => a.VerkstadId == null && a.Status == ArendeStatus.Anmald)
            .OrderBy(a => a.Skapad).ThenBy(a => a.Lopnummer));

    /// <summary>Gör om ärendena till rader med kundens namn. Ordningen från <paramref name="arenden"/> behålls.</summary>
    private async Task<IReadOnlyList<VerkstadRad>> MedKundnamnAsync(IQueryable<Arende> arenden)
    {
        var rader = await arenden
            .Join(db.Users, a => a.KundId, u => u.Id,
                (a, u) => new { a.Id, a.Ar, a.Lopnummer, a.Modell, a.Serienummer, a.Status, a.Skapad, u.Namn })
            .ToListAsync();
        return rader
            .Select(a => new VerkstadRad(a.Id, Arende.Nummer(a.Ar, a.Lopnummer), a.Modell, a.Serienummer, a.Status, a.Skapad, a.Namn))
            .ToList();
    }

    public async Task<(Arende Arende, string KundNamn)?> HamtaForPersonalAsync(Guid arendeId, Synlighet synlighet)
    {
        var hittat = await Synliga(synlighet)
            .AsNoTracking()
            .Include(a => a.Historik)
            .Include(a => a.Verkstad)
            .Include(a => a.Offert)
            .Where(a => a.Id == arendeId)
            .Join(db.Users, a => a.KundId, u => u.Id, (a, u) => new { Arende = a, u.Namn })
            .SingleOrDefaultAsync();
        return hittat is null ? null : (hittat.Arende, hittat.Namn);
    }

    public async Task<Arende?> HamtaForAndringAsync(Guid arendeId, Synlighet synlighet) =>
        await Synliga(synlighet).Include(a => a.Historik).Include(a => a.Offert).SingleOrDefaultAsync(a => a.Id == arendeId);

    public Task SparaAsync() => db.SaveChangesAsync();

    /// <summary>
    /// Alla frågor från personalen börjar här, så att en tekniker aldrig kan få ett ärende från en annan
    /// verkstad, oavsett vilken fråga som ställs (MB-2).
    /// </summary>
    private IQueryable<Arende> Synliga(Synlighet synlighet) =>
        synlighet.BaraVerkstad is { } verkstad
            ? db.Arenden.Where(a => a.VerkstadId == verkstad)
            : db.Arenden;

    public async Task<Arende?> HamtaKundensForAndringAsync(Guid arendeId, Guid kundId) =>
        // Samma villkor på kunden som när kunden läser (MB-1): någon annans ärende finns inte.
        await db.Arenden
            .Include(a => a.Historik)
            .Include(a => a.Offert)
            .SingleOrDefaultAsync(a => a.Id == arendeId && a.KundId == kundId);

    public async Task<Arende?> HamtaKundensAsync(Guid arendeId, Guid kundId) =>
        // Kunden ingår i villkoret, så att någon annans ärende ger samma svar som ett som inte finns (MB-1).
        await db.Arenden
            .AsNoTracking()
            .Include(a => a.Historik)
            .Include(a => a.Verkstad)
            .Include(a => a.Offert)
            .SingleOrDefaultAsync(a => a.Id == arendeId && a.KundId == kundId);

    private static bool ArUnikKrock(DbUpdateException e) =>
        e.InnerException is SqliteException { SqliteErrorCode: 19 }; // SQLITE_CONSTRAINT
}
