using Microsoft.EntityFrameworkCore;
using Reparationsportal.Application.Matvarden;
using Reparationsportal.Domain;
using Reparationsportal.Infrastructure.Data;

namespace Reparationsportal.Infrastructure.Matvarden;

public class MatvardeLager(AppDbContext db) : IMatvardeLager
{
    public async Task<List<MottagenTillOffert>> HamtaMottagenTillOffertAsync()
    {
        // Bara de två statusarna behövs. Tiderna sparas som tal i SQLite, så de grupperas här i minnet.
        var handelser = await db.Statushandelser
            .Where(h => h.Status == ArendeStatus.Mottagen || h.Status == ArendeStatus.OffertSkickad)
            .Select(h => new { h.ArendeId, h.Status, h.Tid })
            .ToListAsync();
        return handelser
            .GroupBy(h => h.ArendeId)
            .Select(g => (
                Mottagen: g.Where(h => h.Status == ArendeStatus.Mottagen).Select(h => (DateTimeOffset?)h.Tid).Min(),
                Offert: g.Where(h => h.Status == ArendeStatus.OffertSkickad).Select(h => (DateTimeOffset?)h.Tid).Min()))
            .Where(p => p.Mottagen is not null && p.Offert is not null)
            .Select(p => new MottagenTillOffert(p.Mottagen!.Value, p.Offert!.Value))
            .ToList();
    }

    public async Task<List<OffertTider>> HamtaOfferterAsync() =>
        await db.Offerter.Select(o => new OffertTider(o.Skickad, o.Besvarad)).ToListAsync();
}
