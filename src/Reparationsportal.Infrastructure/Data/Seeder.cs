using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Reparationsportal.Domain;
using Reparationsportal.Domain.Entiteter;

namespace Reparationsportal.Infrastructure.Data;

/// <summary>Lägger in rollerna och testkontona om de saknas, och testärendena om databasen saknar ärenden. Går att köra flera gånger.</summary>
public class Seeder(RoleManager<IdentityRole<Guid>> roller, UserManager<Anvandare> anvandare, AppDbContext db, TimeProvider tid)
{
    /// <param name="medArenden">Lägg in testärendena (<see cref="Testarenden"/>). Av i testerna, som skapar sina egna ärenden.</param>
    public async Task KorAsync(bool medArenden = false)
    {
        foreach (var roll in Roller.Alla)
        {
            if (!await roller.RoleExistsAsync(roll))
            {
                Kontrollera(await roller.CreateAsync(new IdentityRole<Guid>(roll)));
            }
        }

        foreach (var konto in Testdata.Konton)
        {
            if (await anvandare.FindByEmailAsync(konto.Epost) is not null) continue;

            var anv = new Anvandare
            {
                UserName = konto.Epost,
                Email = konto.Epost,
                EmailConfirmed = true,
                Namn = konto.Namn,
                VerkstadId = konto.VerkstadId,
            };
            Kontrollera(await anvandare.CreateAsync(anv, Testdata.TestLosenord));
            Kontrollera(await anvandare.AddToRoleAsync(anv, konto.Roll));
        }

        if (medArenden && !await db.Arenden.AnyAsync())
        {
            var id = new Dictionary<string, Guid>();
            foreach (var konto in Testdata.Konton)
            {
                id[konto.Epost] = (await anvandare.FindByEmailAsync(konto.Epost))!.Id;
            }
            db.Arenden.AddRange(Testarenden.Skapa(tid.GetUtcNow(), epost => id[epost]));
            await db.SaveChangesAsync();
        }
    }

    private static void Kontrollera(IdentityResult resultat)
    {
        if (!resultat.Succeeded)
        {
            throw new InvalidOperationException(string.Join(", ", resultat.Errors.Select(e => e.Description)));
        }
    }
}
