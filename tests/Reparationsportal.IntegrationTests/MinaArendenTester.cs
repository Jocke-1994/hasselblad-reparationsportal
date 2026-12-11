using System.Net;
using System.Net.Http.Json;

namespace Reparationsportal.IntegrationTests;

/// <summary>US-1.2 Se mina ärenden.</summary>
public class MinaArendenTester(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static async Task<AnmaltSvar> AnmalAsync(HttpClient klient, string modell, string serienummer)
    {
        var svar = await klient.PostAsJsonAsync("/api/arenden",
            new { modell, serienummer, felbeskrivning = "Fungerar inte.", garanti = false });
        svar.EnsureSuccessStatusCode();
        return (await svar.Content.ReadFromJsonAsync<AnmaltSvar>())!;
    }

    [Fact]
    public async Task Kunden_ser_sina_tre_arenden_nyaste_forst()
    {
        // Egen databas, så att andra tester i klassen inte lägger till ärenden på samma kund.
        using var egen = new ApiFactory();
        var klient = await egen.InloggadKlientAsync("elin@exempel.se");
        var forsta = await AnmalAsync(klient, "X2D 100C", "XX-000001");
        await AnmalAsync(klient, "907X 50C", "XX-000002");
        var sista = await AnmalAsync(klient, "X1D II 50C", "XX-000003");

        var rader = await klient.GetFromJsonAsync<List<RadSvar>>("/api/arenden/mina");

        Assert.Equal(3, rader!.Count);
        Assert.Equal(sista.Arendenummer, rader[0].Arendenummer);
        Assert.Equal(forsta.Arendenummer, rader[2].Arendenummer);
        Assert.Equal("X1D II 50C", rader[0].Modell);
        Assert.Equal("XX-000003", rader[0].Serienummer);
        Assert.All(rader, r => Assert.Equal("Anmald", r.Status));
    }

    [Fact]
    public async Task Andra_kunders_arenden_syns_inte()
    {
        var kalle = await factory.InloggadKlientAsync("kalle@exempel.se");
        var kallesArende = await AnmalAsync(kalle, "X2D 100C", "XX-KALLE");
        var elin = await factory.InloggadKlientAsync("elin@exempel.se");

        var rader = await elin.GetFromJsonAsync<List<RadSvar>>("/api/arenden/mina");

        Assert.DoesNotContain(rader!, r => r.Id == kallesArende.Id);
    }

    [Fact]
    public async Task Utan_arenden_blir_listan_tom()
    {
        using var egen = new ApiFactory();
        var klient = await egen.InloggadKlientAsync("elin@exempel.se");

        var rader = await klient.GetFromJsonAsync<List<RadSvar>>("/api/arenden/mina");

        Assert.Empty(rader!);
    }

    [Fact]
    public async Task Tekniker_far_inte_se_kundlistan()
    {
        var klient = await factory.InloggadKlientAsync("ahmed@exempel.se");

        var svar = await klient.GetAsync("/api/arenden/mina");

        Assert.Equal(HttpStatusCode.Forbidden, svar.StatusCode);
    }

    [Fact]
    public async Task Utan_inloggning_ger_401()
    {
        var svar = await factory.CreateClient().GetAsync("/api/arenden/mina");

        Assert.Equal(HttpStatusCode.Unauthorized, svar.StatusCode);
    }
}

public record RadSvar(Guid Id, string Arendenummer, string Modell, string Serienummer, string Status, DateTimeOffset Skapad);
