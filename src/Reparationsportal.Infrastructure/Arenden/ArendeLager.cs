using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Reparationsportal.Application.Arenden;
using Reparationsportal.Domain.Entiteter;
using Reparationsportal.Infrastructure.Data;

namespace Reparationsportal.Infrastructure.Arenden;

public class ArendeLager(AppDbContext db) : IArendeLager
{
    private const int MaxForsok = 3;

    public async Task<Verkstad> HamtaMottagandeVerkstadAsync() =>
        await db.Verkstader.SingleAsync(v => !v.ArPartner);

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

    public async Task<IReadOnlyList<VerkstadRad>> SokPaNummerAsync(int ar, int lopnummer, Synlighet synlighet)
    {
        var rader = await Synliga(synlighet)
            .Where(a => a.Ar == ar && a.Lopnummer == lopnummer)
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
            .Where(a => a.Id == arendeId)
            .Join(db.Users, a => a.KundId, u => u.Id, (a, u) => new { Arende = a, u.Namn })
            .SingleOrDefaultAsync();
        return hittat is null ? null : (hittat.Arende, hittat.Namn);
    }

    public async Task<Arende?> HamtaForAndringAsync(Guid arendeId, Synlighet synlighet) =>
        await Synliga(synlighet).Include(a => a.Historik).SingleOrDefaultAsync(a => a.Id == arendeId);

    public Task SparaAsync() => db.SaveChangesAsync();

    /// <summary>
    /// Alla frågor från personalen börjar här, så att en tekniker aldrig kan få ett ärende från en annan
    /// verkstad, oavsett vilken fråga som ställs (MB-2).
    /// </summary>
    private IQueryable<Arende> Synliga(Synlighet synlighet) =>
        synlighet.BaraVerkstad is { } verkstad
            ? db.Arenden.Where(a => a.VerkstadId == verkstad)
            : db.Arenden;

    public async Task<Arende?> HamtaKundensAsync(Guid arendeId, Guid kundId) =>
        // Kunden ingår i villkoret, så att någon annans ärende ger samma svar som ett som inte finns (MB-1).
        await db.Arenden
            .AsNoTracking()
            .Include(a => a.Historik)
            .Include(a => a.Verkstad)
            .SingleOrDefaultAsync(a => a.Id == arendeId && a.KundId == kundId);

    private static bool ArUnikKrock(DbUpdateException e) =>
        e.InnerException is SqliteException { SqliteErrorCode: 19 }; // SQLITE_CONSTRAINT
}
