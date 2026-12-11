using Microsoft.AspNetCore.Identity;
using Reparationsportal.Domain;
using Reparationsportal.Domain.Entiteter;

namespace Reparationsportal.Infrastructure.Data;

/// <summary>Lägger in rollerna och testkontona om de saknas. Går att köra flera gånger.</summary>
public class Seeder(RoleManager<IdentityRole<Guid>> roller, UserManager<Anvandare> anvandare)
{
    public async Task KorAsync()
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
    }

    private static void Kontrollera(IdentityResult resultat)
    {
        if (!resultat.Succeeded)
        {
            throw new InvalidOperationException(string.Join(", ", resultat.Errors.Select(e => e.Description)));
        }
    }
}
