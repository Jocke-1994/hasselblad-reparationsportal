using System.Net;
using Microsoft.AspNetCore.Hosting;

namespace Reparationsportal.IntegrationTests;

/// <summary>
/// Hålen från den egna genomgången av appen i drift (docs/sakerhet.md, Egen genomgång):
/// G-1 inga gränser för massanrop utom vid inloggning, G-2 inga säkerhetsrubriker.
/// </summary>
public class SakerhetsgranskningTester
{
    /// <summary>Samma API, men med en låg gräns så att testet inte behöver hundra anrop.</summary>
    private sealed class LagGransFactory : ApiFactory
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            base.ConfigureWebHost(builder);
            builder.UseSetting("Anropsgrans:PerMinut", "5");
        }
    }

    [Fact]
    [Trait("Abuse", "G-1")]
    public async Task Massanrop_nekas_med_429_och_galler_per_anvandare()
    {
        using var factory = new LagGransFactory();
        var ahmed = await factory.InloggadKlientAsync("ahmed@exempel.se");
        var sara = await factory.InloggadKlientAsync("sara.partner@exempel.se");

        for (var i = 0; i < 5; i++)
        {
            Assert.Equal(HttpStatusCode.OK, (await ahmed.GetAsync("/api/verkstad/arenden?nummer=R-2026-0001")).StatusCode);
        }
        var sjatte = await ahmed.GetAsync("/api/verkstad/arenden?nummer=R-2026-0001");

        Assert.Equal(HttpStatusCode.TooManyRequests, sjatte.StatusCode);
        Assert.NotNull(sjatte.Headers.RetryAfter);
        // Gränsen gäller per användare: Sara påverkas inte av Ahmeds anrop.
        Assert.Equal(HttpStatusCode.OK, (await sara.GetAsync("/api/verkstad/arenden")).StatusCode);
    }
}
