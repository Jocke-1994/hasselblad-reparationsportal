using Reparationsportal.Domain.Entiteter;

namespace Reparationsportal.Application.Auth;

/// <summary>Skriver ut en signerad JWT. Implementeras i Infrastructure.</summary>
public interface ITokenUtfardare
{
    Token SkapaToken(Anvandare anvandare, string roll);
}

public record Token(string Varde, DateTimeOffset GiltigTill);
