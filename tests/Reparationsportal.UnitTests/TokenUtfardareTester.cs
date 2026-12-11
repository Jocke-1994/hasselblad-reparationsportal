using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Reparationsportal.Domain;
using Reparationsportal.Domain.Entiteter;
using Reparationsportal.Infrastructure.Auth;

namespace Reparationsportal.UnitTests;

/// <summary>Vad som hamnar i token (US-4.1, A-8).</summary>
public class TokenUtfardareTester
{
    private static readonly DateTimeOffset Nu = new(2026, 12, 11, 12, 0, 0, TimeSpan.Zero);

    private static TokenUtfardare Skapa() => new(
        Options.Create(new JwtInstallningar { Nyckel = new string('n', 32), MinuterGiltig = 60 }),
        new FastTid(Nu));

    private static JsonWebToken Las(string token) => new JsonWebTokenHandler().ReadJsonWebToken(token);

    [Fact]
    public void Token_innehaller_anvandarens_id_och_roll()
    {
        var anv = new Anvandare { Id = Guid.NewGuid(), Namn = "Elin Bergström" };

        var token = Las(Skapa().SkapaToken(anv, Roller.Kund).Varde);

        Assert.Equal(anv.Id.ToString(), token.GetClaim("sub").Value);
        Assert.Equal(Roller.Kund, token.GetClaim("role").Value);
    }

    [Fact]
    public void Tekniker_far_sin_verkstad_i_token()
    {
        var verkstad = Guid.NewGuid();
        var anv = new Anvandare { Id = Guid.NewGuid(), Namn = "Ahmed Karimi", VerkstadId = verkstad };

        var token = Las(Skapa().SkapaToken(anv, Roller.Tekniker).Varde);

        Assert.Equal(verkstad.ToString(), token.GetClaim("verkstad").Value);
    }

    [Fact]
    public void Kund_far_ingen_verkstad_i_token()
    {
        var anv = new Anvandare { Id = Guid.NewGuid(), Namn = "Elin Bergström" };

        var token = Las(Skapa().SkapaToken(anv, Roller.Kund).Varde);

        Assert.False(token.TryGetClaim("verkstad", out _));
    }

    [Fact]
    public void Token_galler_i_en_timme_fran_nu()
    {
        var anv = new Anvandare { Id = Guid.NewGuid(), Namn = "Jo Lindqvist" };

        var resultat = Skapa().SkapaToken(anv, Roller.Koordinator);

        Assert.Equal(Nu.AddMinutes(60), resultat.GiltigTill);
        Assert.Equal(Nu.AddMinutes(60).UtcDateTime, Las(resultat.Varde).ValidTo);
    }

    private sealed class FastTid(DateTimeOffset nu) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => nu;
    }
}
