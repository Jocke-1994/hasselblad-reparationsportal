using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using Reparationsportal.Infrastructure.Data;

namespace Reparationsportal.IntegrationTests;

/// <summary>US-4.1 Logga in med min roll.</summary>
public class InloggningTester(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Theory]
    [InlineData("elin@exempel.se", "Kund")]
    [InlineData("ahmed@exempel.se", "Tekniker")]
    [InlineData("jo@exempel.se", "Koordinator")]
    public async Task Ratt_losenord_ger_token_med_kontots_roll(string epost, string roll)
    {
        var svar = await factory.CreateClient().PostAsJsonAsync("/api/auth/logga-in",
            new { epost, losenord = Testdata.TestLosenord });

        Assert.Equal(HttpStatusCode.OK, svar.StatusCode);
        var inloggning = await svar.Content.ReadFromJsonAsync<InloggningSvar>();
        Assert.Equal(roll, inloggning!.Roll);
        Assert.False(string.IsNullOrEmpty(inloggning.Token));
    }

    [Fact]
    public async Task Fel_losenord_och_okand_epost_ger_samma_svar()
    {
        var klient = factory.CreateClient();

        var felLosenord = await klient.PostAsJsonAsync("/api/auth/logga-in",
            new { epost = "elin@exempel.se", losenord = "fel-losenord-123" });
        var okandEpost = await klient.PostAsJsonAsync("/api/auth/logga-in",
            new { epost = "finns.inte@exempel.se", losenord = "fel-losenord-123" });

        Assert.Equal(HttpStatusCode.Unauthorized, felLosenord.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, okandEpost.StatusCode);
        var a = await felLosenord.Content.ReadFromJsonAsync<ProblemDetails>();
        var b = await okandEpost.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.Equal(a!.Title, b!.Title);
    }

    [Fact]
    public async Task Tomt_formular_ger_400_med_felen()
    {
        var svar = await factory.CreateClient().PostAsJsonAsync("/api/auth/logga-in", new { epost = "", losenord = "" });

        Assert.Equal(HttpStatusCode.BadRequest, svar.StatusCode);
    }

    [Fact]
    public async Task Token_ger_tillgang_till_jag()
    {
        var klient = await factory.InloggadKlientAsync("jo@exempel.se");

        var jag = await klient.GetFromJsonAsync<Dictionary<string, string>>("/api/auth/jag");

        Assert.Equal("Jo Lindqvist", jag!["namn"]);
        Assert.Equal("Koordinator", jag["roll"]);
    }

    [Fact]
    public async Task Utan_token_ger_401()
    {
        var svar = await factory.CreateClient().GetAsync("/api/auth/jag");

        Assert.Equal(HttpStatusCode.Unauthorized, svar.StatusCode);
    }

    [Fact]
    public async Task Andrad_token_ger_401()
    {
        // Byter en bokstav i signaturen, som när någon försöker ändra sin roll i token.
        var klient = await factory.InloggadKlientAsync("elin@exempel.se");
        var token = klient.DefaultRequestHeaders.Authorization!.Parameter!;
        var andrad = token[..^2] + (token[^2] == 'A' ? 'B' : 'A') + token[^1];
        klient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", andrad);

        var svar = await klient.GetAsync("/api/auth/jag");

        Assert.Equal(HttpStatusCode.Unauthorized, svar.StatusCode);
    }
}
