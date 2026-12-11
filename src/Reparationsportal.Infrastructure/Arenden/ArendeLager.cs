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

    private static bool ArUnikKrock(DbUpdateException e) =>
        e.InnerException is SqliteException { SqliteErrorCode: 19 }; // SQLITE_CONSTRAINT
}
