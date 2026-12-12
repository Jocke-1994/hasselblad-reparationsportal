using Microsoft.AspNetCore.Identity;
using Reparationsportal.Domain;
using Reparationsportal.Domain.Entiteter;

namespace Reparationsportal.Application.Auth;

public record Inloggning(string Token, DateTimeOffset GiltigTill, string Namn, string Roll);

/// <summary>MB-5: för många misslyckade inloggningar. Kastas innan lösenordet kontrolleras.</summary>
public class ForMangaForsok(TimeSpan vanta) : Exception("För många försök.")
{
    public TimeSpan Vanta { get; } = vanta;
}

public class AuthTjanst(UserManager<Anvandare> anvandare, ITokenUtfardare tokens, Inloggningsgrans grans)
{
    /// <summary>
    /// Loggar in med e-post och lösenord. Ger null både när e-posten saknas och när
    /// lösenordet är fel, så att ingen kan ta reda på vilka konton som finns (US-4.1).
    /// </summary>
    /// <exception cref="ForMangaForsok">Efter fem misslyckade försök inom 15 minuter (MB-5).</exception>
    public async Task<Inloggning?> LoggaInAsync(string epost, string losenord)
    {
        // Spärren kollas först, så att inte ens rätt lösenord släpps in under spärren.
        if (grans.Sparrad(epost) is { } vanta)
        {
            throw new ForMangaForsok(vanta);
        }

        var anv = await anvandare.FindByEmailAsync(epost);
        if (anv is null || !await anvandare.CheckPasswordAsync(anv, losenord))
        {
            grans.Misslyckad(epost);
            return null;
        }

        grans.Lyckad(epost);

        var roll = (await anvandare.GetRolesAsync(anv)).Single();
        return LoggaIn(anv, roll);
    }

    /// <summary>
    /// US-4.2: skapar ett konto och loggar in direkt. Rollen är alltid Kund och tas aldrig emot
    /// utifrån, så att ingen kan skapa ett konto som tekniker eller koordinator.
    /// </summary>
    /// <exception cref="RegelFel">Om lösenordet inte uppfyller kraven eller e-posten är ogiltig.</exception>
    /// <exception cref="StatusFel">Om e-posten redan används. Inget konto skapas.</exception>
    public async Task<Inloggning> SkapaKundkontoAsync(string namn, string epost, string losenord)
    {
        var anv = new Anvandare { Id = Guid.NewGuid(), Namn = namn.Trim(), Email = epost.Trim(), UserName = epost.Trim() };
        var skapat = await anvandare.CreateAsync(anv, losenord);
        if (!skapat.Succeeded)
        {
            var koder = skapat.Errors.Select(e => e.Code).ToList();
            if (koder.Contains("DuplicateEmail") || koder.Contains("DuplicateUserName"))
            {
                throw new StatusFel("Det finns redan ett konto med den e-posten. Logga in i stället.");
            }
            if (koder.Any(k => k.StartsWith("Password")))
            {
                throw new RegelFel("Losenord", "Lösenordet måste ha minst 12 tecken.");
            }
            throw new RegelFel("Epost", "Ange en giltig e-post.");
        }

        var roll = await anvandare.AddToRoleAsync(anv, Roller.Kund);
        if (!roll.Succeeded)
        {
            // Ett konto utan roll kan inte logga in, så det får inte bli kvar.
            await anvandare.DeleteAsync(anv);
            throw new InvalidOperationException("Kontot kunde inte få rollen Kund.");
        }
        return LoggaIn(anv, Roller.Kund);
    }

    private Inloggning LoggaIn(Anvandare anv, string roll)
    {
        var token = tokens.SkapaToken(anv, roll);
        return new Inloggning(token.Varde, token.GiltigTill, anv.Namn, roll);
    }
}
