using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Reparationsportal.Domain;
using Reparationsportal.Infrastructure.Data;

namespace Reparationsportal.IntegrationTests;

/// <summary>US-1.1 Anmäla reparation.</summary>
public class AnmalanTester(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static object Anmalan(string felbeskrivning = "Slutaren fastnar vid 1/4000.", bool garanti = false, string? inkopsdatum = null) =>
        new { modell = "X2D 100C", serienummer = "XX-000123", felbeskrivning, garanti, inkopsdatum };

    [Fact]
    public async Task Kund_far_arendenummer_och_adressen_i_Goteborg()
    {
        var klient = await factory.InloggadKlientAsync("elin@exempel.se");

        var svar = await klient.PostAsJsonAsync("/api/arenden", Anmalan());

        Assert.Equal(HttpStatusCode.Created, svar.StatusCode);
        var a = await svar.Content.ReadFromJsonAsync<AnmaltSvar>();
        Assert.Matches(@"^R-\d{4}-\d{4}$", a!.Arendenummer);
        Assert.Equal("Anmald", a.Status);
        Assert.Equal("Göteborg", a.Verkstad);
        Assert.Contains("Göteborg", a.Adress);

        // Ärendet är sparat på kunden, med status Anmäld och en rad i historiken.
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var sparat = await db.Arenden.Include(x => x.Historik).SingleAsync(x => x.Id == a.Id);
        var elin = await db.Users.SingleAsync(u => u.Email == "elin@exempel.se");
        Assert.Equal(elin.Id, sparat.KundId);
        Assert.Equal(ArendeStatus.Anmald, sparat.Status);
        Assert.Single(sparat.Historik);
    }

    [Fact]
    public async Task Tva_anmalningar_far_olika_nummer()
    {
        var klient = await factory.InloggadKlientAsync("kalle@exempel.se");

        var a = await (await klient.PostAsJsonAsync("/api/arenden", Anmalan())).Content.ReadFromJsonAsync<AnmaltSvar>();
        var b = await (await klient.PostAsJsonAsync("/api/arenden", Anmalan())).Content.ReadFromJsonAsync<AnmaltSvar>();

        Assert.NotEqual(a!.Arendenummer, b!.Arendenummer);
    }

    [Fact]
    public async Task Garanti_utan_inkopsdatum_ger_400_vid_faltet()
    {
        var klient = await factory.InloggadKlientAsync("elin@exempel.se");

        var svar = await klient.PostAsJsonAsync("/api/arenden", Anmalan(garanti: true));

        Assert.Equal(HttpStatusCode.BadRequest, svar.StatusCode);
        var problem = await svar.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.Contains("Inkopsdatum", problem!.Errors.Keys);
    }

    [Fact]
    public async Task Tom_felbeskrivning_ger_400_vid_faltet_och_sparar_inget()
    {
        var klient = await factory.InloggadKlientAsync("elin@exempel.se");
        var fore = await AntalArendenAsync();

        var svar = await klient.PostAsJsonAsync("/api/arenden", Anmalan(felbeskrivning: ""));

        Assert.Equal(HttpStatusCode.BadRequest, svar.StatusCode);
        var problem = await svar.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.Contains("Felbeskrivning", problem!.Errors.Keys);
        Assert.Equal(fore, await AntalArendenAsync());
    }

    [Fact]
    public async Task Tekniker_far_inte_anmala()
    {
        var klient = await factory.InloggadKlientAsync("ahmed@exempel.se");

        var svar = await klient.PostAsJsonAsync("/api/arenden", Anmalan());

        Assert.Equal(HttpStatusCode.Forbidden, svar.StatusCode);
    }

    [Fact]
    public async Task Utan_inloggning_ger_401()
    {
        var svar = await factory.CreateClient().PostAsJsonAsync("/api/arenden", Anmalan());

        Assert.Equal(HttpStatusCode.Unauthorized, svar.StatusCode);
    }

    private async Task<int> AntalArendenAsync()
    {
        using var scope = factory.Services.CreateScope();
        return await scope.ServiceProvider.GetRequiredService<AppDbContext>().Arenden.CountAsync();
    }
}

public record AnmaltSvar(Guid Id, string Arendenummer, string Status, string Verkstad, string Adress);
