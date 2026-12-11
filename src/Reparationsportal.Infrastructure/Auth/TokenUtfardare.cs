using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using Reparationsportal.Application.Auth;
using Reparationsportal.Domain.Entiteter;

namespace Reparationsportal.Infrastructure.Auth;

public class TokenUtfardare(IOptions<JwtInstallningar> installningar, TimeProvider tid) : ITokenUtfardare
{
    private readonly JwtInstallningar _jwt = installningar.Value;

    public Token SkapaToken(Anvandare anvandare, string roll)
    {
        var giltigTill = tid.GetUtcNow().AddMinutes(_jwt.MinuterGiltig);
        var claims = new List<Claim>
        {
            new("sub", anvandare.Id.ToString()),
            new("name", anvandare.Namn),
            new("role", roll),
        };
        // Verkstaden följer med i token, så att API:t vet vilka ärenden en tekniker får se (A-8).
        if (anvandare.VerkstadId is { } verkstadId)
        {
            claims.Add(new Claim("verkstad", verkstadId.ToString()));
        }

        var nyckel = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Nyckel));
        var token = new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Issuer = _jwt.Utfardare,
            Audience = _jwt.Mottagare,
            Subject = new ClaimsIdentity(claims),
            Expires = giltigTill.UtcDateTime,
            SigningCredentials = new SigningCredentials(nyckel, SecurityAlgorithms.HmacSha256),
        });
        return new Token(token, giltigTill);
    }
}
