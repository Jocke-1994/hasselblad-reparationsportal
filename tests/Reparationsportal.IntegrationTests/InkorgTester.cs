using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Reparationsportal.Infrastructure.Data;

namespace Reparationsportal.IntegrationTests;

/// <summary>
/// US-2.1 Se nya ärenden i en inkorg. Inkorgen visar alla ärenden utan verkstad, så varje test
/// har en egen databas (egen ApiFactory) för att veta exakt vad listan ska innehålla.
/// </summary>
public class InkorgTester
{
    private static async Task<AnmaltSvar> AnmalAsync(ApiFactory factory, string epost, string modell)
    {
        var kund = await factory.InloggadKlientAsync(epost);
        var svar = await kund.PostAsJsonAsync("/api/arenden",
            new { modell, serienummer = "XX-000100", felbeskrivning = "Fungerar inte.", garanti = false });
        svar.EnsureSuccessStatusCode();
        return (await svar.Content.ReadFromJsonAsync<AnmaltSvar>())!;
    }

    /// <summary>Flyttar anmälningstiden bakåt, så att ordningen inte bara beror på i vilken ordning testet anmälde.</summary>
    private static async Task AnmaldForAsync(ApiFactory factory, Guid arendeId, TimeSpan sedan)
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var arende = await db.Arenden.SingleAsync(a => a.Id == arendeId);
        db.Entry(arende).Property(a => a.Skapad).CurrentValue = arende.Skapad - sedan;
        await db.SaveChangesAsync();
    }

    [Fact]
    public async Task Tva_arenden_utan_verkstad_visas_aldst_forst()
    {
        using var factory = new ApiFactory();
        var forst = await AnmalAsync(factory, "elin@exempel.se", "X2D 100C");
        var sedan = await AnmalAsync(factory, "kalle@exempel.se", "907X 50C");
        await AnmaldForAsync(factory, sedan.Id, TimeSpan.FromDays(2)); // det senast anmälda har väntat längst
        var jo = await factory.InloggadKlientAsync("jo@exempel.se");

        var rader = (await jo.GetFromJsonAsync<List<VerkstadRadSvar>>("/api/arenden/inkorg"))!;

        Assert.Equal([sedan.Id, forst.Id], rader.Select(r => r.Id));
        Assert.Equal("Kalle Nyström", rader[0].Kund);
        Assert.Equal(sedan.Arendenummer, rader[0].Arendenummer);
        Assert.All(rader, r => Assert.Equal("Anmald", r.Status));
    }

    [Fact]
    public async Task Arende_som_fatt_verkstad_syns_inte_langre()
    {
        using var factory = new ApiFactory();
        var vantar = await AnmalAsync(factory, "elin@exempel.se", "X2D 100C");
        var fordelat = await AnmalAsync(factory, "elin@exempel.se", "X1D II 50C");
        await factory.ValjVerkstadAsync(fordelat.Id, Testdata.PartnerStockholm);
        var jo = await factory.InloggadKlientAsync("jo@exempel.se");

        var rader = await jo.GetFromJsonAsync<List<VerkstadRadSvar>>("/api/arenden/inkorg");

        Assert.Equal(vantar.Id, Assert.Single(rader!).Id);
    }

    [Fact]
    public async Task Tom_inkorg_ger_tom_lista()
    {
        using var factory = new ApiFactory();
        var jo = await factory.InloggadKlientAsync("jo@exempel.se");

        var rader = await jo.GetFromJsonAsync<List<VerkstadRadSvar>>("/api/arenden/inkorg");

        Assert.Empty(rader!);
    }

    [Theory]
    [InlineData("ahmed@exempel.se")]
    [InlineData("sara.partner@exempel.se")]
    [InlineData("elin@exempel.se")]
    public async Task Bara_koordinatorn_far_se_inkorgen(string epost)
    {
        using var factory = new ApiFactory();
        await AnmalAsync(factory, "elin@exempel.se", "X2D 100C");
        var klient = await factory.InloggadKlientAsync(epost);

        var svar = await klient.GetAsync("/api/arenden/inkorg");

        Assert.Equal(HttpStatusCode.Forbidden, svar.StatusCode);
    }

    [Fact]
    public async Task Utan_inloggning_ger_401()
    {
        using var factory = new ApiFactory();

        var svar = await factory.CreateClient().GetAsync("/api/arenden/inkorg");

        Assert.Equal(HttpStatusCode.Unauthorized, svar.StatusCode);
    }
}
