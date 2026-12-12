using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using Reparationsportal.Infrastructure.Data;

namespace Reparationsportal.IntegrationTests;

/// <summary>US-4.2 Skapa kundkonto.</summary>
public class SkapaKontoTester(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Losenord = "Mitt-nya-konto-1";

    private Task<HttpResponseMessage> RegistreraAsync(object konto) =>
        factory.CreateClient().PostAsJsonAsync("/api/auth/registrera", konto);

    [Fact]
    public async Task Ny_epost_ger_ett_inloggat_konto_med_rollen_Kund()
    {
        var svar = await RegistreraAsync(new { namn = "Mira Holm", epost = "mira@exempel.se", losenord = Losenord });

        Assert.Equal(HttpStatusCode.Created, svar.StatusCode);
        var inloggning = (await svar.Content.ReadFromJsonAsync<InloggningSvar>())!;
        Assert.Equal(("Kund", "Mira Holm"), (inloggning.Roll, inloggning.Namn));

        // Token gäller direkt, och kontot ser bara sina egna (inga) ärenden.
        var klient = factory.CreateClient();
        klient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", inloggning.Token);
        var mina = await klient.GetFromJsonAsync<List<object>>("/api/arenden/mina");
        Assert.Empty(mina!);

        // Och kontot kan logga in igen med samma lösenord.
        var igen = await factory.CreateClient().PostAsJsonAsync("/api/auth/logga-in", new { epost = "mira@exempel.se", losenord = Losenord });
        Assert.Equal(HttpStatusCode.OK, igen.StatusCode);
    }

    [Theory]
    [InlineData("Tekniker")]
    [InlineData("Koordinator")]
    public async Task Roll_i_anropet_ignoreras_och_kontot_blir_Kund(string roll)
    {
        var epost = $"vill.bli.{roll.ToLowerInvariant()}@exempel.se";

        var svar = await RegistreraAsync(new { namn = "Någon", epost, losenord = Losenord, roll, verkstadId = Testdata.Goteborg });

        var inloggning = (await svar.Content.ReadFromJsonAsync<InloggningSvar>())!;
        Assert.Equal("Kund", inloggning.Roll);
        var klient = factory.CreateClient();
        klient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", inloggning.Token);
        Assert.Equal(HttpStatusCode.Forbidden, (await klient.GetAsync("/api/verkstad/arenden")).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await klient.GetAsync("/api/arenden/inkorg")).StatusCode);
    }

    [Theory]
    [InlineData("elin@exempel.se")]
    [InlineData("ELIN@exempel.se")]
    [InlineData("ahmed@exempel.se")]
    public async Task Epost_som_redan_anvands_ger_409_och_inget_nytt_konto(string epost)
    {
        var svar = await RegistreraAsync(new { namn = "Kapare", epost, losenord = Losenord });

        Assert.Equal(HttpStatusCode.Conflict, svar.StatusCode);
        Assert.Contains("finns redan", (await svar.Content.ReadFromJsonAsync<ProblemDetails>())!.Title);
        // Det gamla lösenordet gäller fortfarande, och det nya gäller inte.
        var klient = factory.CreateClient();
        Assert.Equal(HttpStatusCode.OK, (await klient.PostAsJsonAsync("/api/auth/logga-in", new { epost, losenord = Testdata.TestLosenord })).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await klient.PostAsJsonAsync("/api/auth/logga-in", new { epost, losenord = Losenord })).StatusCode);
    }

    [Theory]
    [InlineData("", "tom@exempel.se", Losenord, "Namn")]
    [InlineData("Tom", "inte-en-epost", Losenord, "Epost")]
    [InlineData("Tom", "tom@exempel.se", "kort-123", "Losenord")]
    public async Task Felaktiga_falt_ger_400_vid_faltet(string namn, string epost, string losenord, string falt)
    {
        var svar = await RegistreraAsync(new { namn, epost, losenord });

        Assert.Equal(HttpStatusCode.BadRequest, svar.StatusCode);
        var problem = (await svar.Content.ReadFromJsonAsync<ValidationProblemDetails>())!;
        Assert.Contains(falt, problem.Errors.Keys);
        var inlogg = await factory.CreateClient().PostAsJsonAsync("/api/auth/logga-in", new { epost, losenord });
        Assert.NotEqual(HttpStatusCode.OK, inlogg.StatusCode);
    }
}
