using Microsoft.AspNetCore.Identity;
using Reparationsportal.Domain.Entiteter;

namespace Reparationsportal.Application.Auth;

public record Inloggning(string Token, DateTimeOffset GiltigTill, string Namn, string Roll);

public class AuthTjanst(UserManager<Anvandare> anvandare, ITokenUtfardare tokens)
{
    /// <summary>
    /// Loggar in med e-post och lösenord. Ger null både när e-posten saknas och när
    /// lösenordet är fel, så att ingen kan ta reda på vilka konton som finns (US-4.1).
    /// </summary>
    public async Task<Inloggning?> LoggaInAsync(string epost, string losenord)
    {
        var anv = await anvandare.FindByEmailAsync(epost);
        if (anv is null || !await anvandare.CheckPasswordAsync(anv, losenord))
        {
            return null;
        }

        var roll = (await anvandare.GetRolesAsync(anv)).Single();
        var token = tokens.SkapaToken(anv, roll);
        return new Inloggning(token.Varde, token.GiltigTill, anv.Namn, roll);
    }
}
