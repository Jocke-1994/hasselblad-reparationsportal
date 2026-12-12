using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using Reparationsportal.Infrastructure.Data;

namespace Reparationsportal.IntegrationTests;

/// <summary>MB-5 Gissa lösenord. Varje test får en egen fabrik, så att spärren inte delas med andra tester.</summary>
public class GissaLosenordTester
{
    private static async Task<HttpResponseMessage> LoggaInAsync(HttpClient klient, string epost, string losenord) =>
        await klient.PostAsJsonAsync("/api/auth/logga-in", new { epost, losenord });

    private static async Task GissaFelAsync(HttpClient klient, string epost, int ganger)
    {
        for (var i = 0; i < ganger; i++)
        {
            Assert.Equal(HttpStatusCode.Unauthorized, (await LoggaInAsync(klient, epost, $"gissning-nummer-{i}")).StatusCode);
        }
    }

    [Fact]
    public async Task Sjatte_forsoket_nekas_med_429_aven_med_ratt_losenord()
    {
        using var factory = new ApiFactory();
        var klient = factory.CreateClient();
        await GissaFelAsync(klient, "elin@exempel.se", 5);

        var svar = await LoggaInAsync(klient, "elin@exempel.se", Testdata.TestLosenord);

        Assert.Equal(HttpStatusCode.TooManyRequests, svar.StatusCode);
        Assert.NotNull(svar.Headers.RetryAfter);
        Assert.Contains("För många", (await svar.Content.ReadFromJsonAsync<ProblemDetails>())!.Title);
        // Andra konton påverkas inte.
        Assert.Equal(HttpStatusCode.OK, (await LoggaInAsync(klient, "kalle@exempel.se", Testdata.TestLosenord)).StatusCode);
    }

    [Fact]
    public async Task Okand_epost_sparras_pa_samma_satt_som_ett_konto()
    {
        using var factory = new ApiFactory();
        var klient = factory.CreateClient();
        await GissaFelAsync(klient, "elin@exempel.se", 5);
        await GissaFelAsync(klient, "finns.inte@exempel.se", 5);

        var konto = await LoggaInAsync(klient, "elin@exempel.se", "en-gissning-till");
        var okand = await LoggaInAsync(klient, "finns.inte@exempel.se", "en-gissning-till");

        Assert.Equal(HttpStatusCode.TooManyRequests, konto.StatusCode);
        Assert.Equal(HttpStatusCode.TooManyRequests, okand.StatusCode);
        Assert.Equal((await konto.Content.ReadFromJsonAsync<ProblemDetails>())!.Title,
            (await okand.Content.ReadFromJsonAsync<ProblemDetails>())!.Title);
    }

    [Fact]
    public async Task Fyra_fel_och_sedan_ratt_losenord_slapper_in()
    {
        using var factory = new ApiFactory();
        var klient = factory.CreateClient();
        await GissaFelAsync(klient, "elin@exempel.se", 4);

        Assert.Equal(HttpStatusCode.OK, (await LoggaInAsync(klient, "elin@exempel.se", Testdata.TestLosenord)).StatusCode);
    }
}
