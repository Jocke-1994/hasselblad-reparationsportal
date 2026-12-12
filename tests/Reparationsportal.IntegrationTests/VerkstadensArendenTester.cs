using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Reparationsportal.Domain;
using Reparationsportal.Infrastructure.Data;

namespace Reparationsportal.IntegrationTests;

/// <summary>
/// US-3.1 Se min verkstads ärenden, och MB-2 för listan. Varje test har en egen databas,
/// så att listan bara innehåller det testet har lagt in.
/// </summary>
public class VerkstadensArendenTester
{
    private static async Task<AnmaltSvar> AnmalAsync(ApiFactory factory, string modell, Guid? verkstad)
    {
        var kund = await factory.InloggadKlientAsync("elin@exempel.se");
        var svar = await kund.PostAsJsonAsync("/api/arenden",
            new { modell, serienummer = "XX-000700", felbeskrivning = "Fungerar inte.", garanti = false });
        svar.EnsureSuccessStatusCode();
        var anmalt = (await svar.Content.ReadFromJsonAsync<AnmaltSvar>())!;
        if (verkstad is { } v) await factory.ValjVerkstadAsync(anmalt.Id, v);
        return anmalt;
    }

    /// <summary>Statusbyten till Avslutad byggs i US-3.2, så testet sätter statusen direkt i databasen.</summary>
    private static async Task AvslutaAsync(ApiFactory factory, Guid arendeId)
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var arende = await db.Arenden.SingleAsync(a => a.Id == arendeId);
        db.Entry(arende).Property(a => a.Status).CurrentValue = ArendeStatus.Avslutad;
        await db.SaveChangesAsync();
    }

    private static async Task<List<VerkstadRadSvar>> ListaAsync(ApiFactory factory, string epost)
    {
        var klient = await factory.InloggadKlientAsync(epost);
        return (await klient.GetFromJsonAsync<List<VerkstadRadSvar>>("/api/verkstad/arenden"))!;
    }

    [Fact]
    public async Task Tekniker_i_Goteborg_ser_Goteborgs_arenden_och_inga_partnerarenden()
    {
        using var factory = new ApiFactory();
        var gbg1 = await AnmalAsync(factory, "X2D 100C", Testdata.Goteborg);
        var gbg2 = await AnmalAsync(factory, "907X 50C", Testdata.Goteborg);
        await AnmalAsync(factory, "503CW", Testdata.PartnerStockholm);
        await AnmalAsync(factory, "500C/M", Testdata.PartnerMalmo);

        var rader = await ListaAsync(factory, "ahmed@exempel.se");

        Assert.Equal([gbg1.Id, gbg2.Id], rader.Select(r => r.Id)); // äldst först
        Assert.Equal("Elin Bergström", rader[0].Kund);
    }

    [Fact]
    public async Task Tekniker_hos_partner_ser_bara_sin_partnerverkstad()
    {
        using var factory = new ApiFactory();
        await AnmalAsync(factory, "X2D 100C", Testdata.Goteborg);
        var stockholm = await AnmalAsync(factory, "503CW", Testdata.PartnerStockholm);
        await AnmalAsync(factory, "500C/M", Testdata.PartnerMalmo);

        var rader = await ListaAsync(factory, "sara.partner@exempel.se");

        Assert.Equal(stockholm.Id, Assert.Single(rader).Id);
    }

    [Fact]
    public async Task Arenden_utan_verkstad_och_avslutade_syns_inte()
    {
        using var factory = new ApiFactory();
        await AnmalAsync(factory, "X2D 100C", verkstad: null);
        var avslutat = await AnmalAsync(factory, "907X 50C", Testdata.Goteborg);
        await AvslutaAsync(factory, avslutat.Id);
        var pagaende = await AnmalAsync(factory, "X1D II 50C", Testdata.Goteborg);

        var rader = await ListaAsync(factory, "ahmed@exempel.se");

        Assert.Equal(pagaende.Id, Assert.Single(rader).Id);
    }

    [Fact]
    public async Task Ett_mottaget_arende_ligger_kvar_med_ny_status()
    {
        using var factory = new ApiFactory();
        var anmalt = await AnmalAsync(factory, "X2D 100C", Testdata.Goteborg);
        var ahmed = await factory.InloggadKlientAsync("ahmed@exempel.se");
        (await ahmed.PostAsync($"/api/arenden/{anmalt.Id}/mottagen", null)).EnsureSuccessStatusCode();

        var rader = await ListaAsync(factory, "ahmed@exempel.se");

        Assert.Equal("Mottagen", Assert.Single(rader).Status);
    }

    [Fact]
    public async Task Kund_far_inte_listan()
    {
        using var factory = new ApiFactory();
        var elin = await factory.InloggadKlientAsync("elin@exempel.se");

        var svar = await elin.GetAsync("/api/verkstad/arenden");

        Assert.Equal(HttpStatusCode.Forbidden, svar.StatusCode);
    }
}
