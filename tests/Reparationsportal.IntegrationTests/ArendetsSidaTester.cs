using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Reparationsportal.Domain;
using Reparationsportal.Domain.Entiteter;
using Reparationsportal.Infrastructure.Data;

namespace Reparationsportal.IntegrationTests;

/// <summary>US-1.3 Se ett ärendes status och historik.</summary>
public class ArendetsSidaTester(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static async Task<AnmaltSvar> AnmalAsync(HttpClient klient)
    {
        var svar = await klient.PostAsJsonAsync("/api/arenden",
            new { modell = "X2D 100C", serienummer = "XX-000123", felbeskrivning = "Slutaren fastnar.", garanti = false });
        svar.EnsureSuccessStatusCode();
        return (await svar.Content.ReadFromJsonAsync<AnmaltSvar>())!;
    }

    /// <summary>
    /// Låtsas att teknikern har tagit emot kameran och felsökt den. Statusändringarna byggs i US-2.3 och US-3.2,
    /// så testet skriver direkt i databasen tills de finns.
    /// </summary>
    private async Task TeknikernHarArbetatAsync(Guid arendeId)
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var ahmed = await db.Users.SingleAsync(u => u.Email == "ahmed@exempel.se");
        var arende = await db.Arenden.SingleAsync(a => a.Id == arendeId);
        var start = arende.Skapad;

        db.Entry(arende).Property(a => a.Status).CurrentValue = ArendeStatus.Felsokning;
        db.Entry(arende).Property(a => a.Felorsak).CurrentValue = "Slutarlamellen är böjd.";
        db.Entry(arende).Property(a => a.VerkstadId).CurrentValue = Testdata.PartnerStockholm;
        db.Statushandelser.AddRange(
            new Statushandelse { Id = Guid.NewGuid(), ArendeId = arendeId, Status = ArendeStatus.Mottagen, Kommentar = "Paketet har kommit.", AndradAv = ahmed.Id, Tid = start.AddDays(2) },
            new Statushandelse { Id = Guid.NewGuid(), ArendeId = arendeId, Status = ArendeStatus.Felsokning, Kommentar = "Vi tittar på slutaren.", AndradAv = ahmed.Id, Tid = start.AddDays(3) });
        await db.SaveChangesAsync();
    }

    [Fact]
    public async Task Nytt_arende_visar_status_men_ingen_adress_innan_verkstaden_ar_vald()
    {
        var klient = await factory.InloggadKlientAsync("elin@exempel.se");
        var anmalt = await AnmalAsync(klient);

        var a = await klient.GetFromJsonAsync<ArendeSvar>($"/api/arenden/{anmalt.Id}");

        Assert.Equal(anmalt.Arendenummer, a!.Arendenummer);
        Assert.Equal("Anmald", a.Status);
        Assert.Equal("Slutaren fastnar.", a.Felbeskrivning);
        Assert.Null(a.SkickaTill);
        Assert.Null(a.Felorsak);
        Assert.Equal("Anmald", Assert.Single(a.Historik).Status);
    }

    [Fact]
    public async Task Nar_verkstaden_ar_vald_ser_kunden_dess_adress()
    {
        var klient = await factory.InloggadKlientAsync("elin@exempel.se");
        var anmalt = await AnmalAsync(klient);
        await factory.ValjVerkstadAsync(anmalt.Id, Testdata.PartnerStockholm);

        var a = await klient.GetFromJsonAsync<ArendeSvar>($"/api/arenden/{anmalt.Id}");

        Assert.Equal("Partner Stockholm, Box 000, 100 00 Stockholm", a!.SkickaTill);
    }

    [Fact]
    public async Task Statusandringar_visas_nyast_forst_med_kommentar_och_felorsak()
    {
        var klient = await factory.InloggadKlientAsync("elin@exempel.se");
        var anmalt = await AnmalAsync(klient);
        await TeknikernHarArbetatAsync(anmalt.Id);

        var a = await klient.GetFromJsonAsync<ArendeSvar>($"/api/arenden/{anmalt.Id}");

        Assert.Equal(["Felsokning", "Mottagen", "Anmald"], a!.Historik.Select(h => h.Status));
        Assert.Equal("Vi tittar på slutaren.", a.Historik[0].Kommentar);
        Assert.Equal("Slutarlamellen är böjd.", a.Felorsak);
        Assert.Null(a.SkickaTill); // kameran har kommit fram
    }

    [Fact]
    public async Task Kunden_ser_varken_verkstad_eller_vem_som_andrade()
    {
        var klient = await factory.InloggadKlientAsync("elin@exempel.se");
        var anmalt = await AnmalAsync(klient);
        await TeknikernHarArbetatAsync(anmalt.Id); // ärendet ligger nu hos Partner Stockholm

        var json = await klient.GetStringAsync($"/api/arenden/{anmalt.Id}");

        Assert.DoesNotContain("Stockholm", json);
        Assert.DoesNotContain("verkstad", json, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("andradAv", json, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("Ahmed", json);
    }

    [Fact]
    public async Task Annan_kunds_arende_ger_404_som_ett_som_inte_finns()
    {
        var kalle = await factory.InloggadKlientAsync("kalle@exempel.se");
        var kallesArende = await AnmalAsync(kalle);
        var elin = await factory.InloggadKlientAsync("elin@exempel.se");

        var annans = await elin.GetAsync($"/api/arenden/{kallesArende.Id}");
        var saknas = await elin.GetAsync($"/api/arenden/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, annans.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, saknas.StatusCode);
        var a = await annans.Content.ReadFromJsonAsync<JsonElement>();
        var b = await saknas.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(b.GetProperty("title").GetString(), a.GetProperty("title").GetString());
    }

    [Fact]
    public async Task Utan_inloggning_ger_401()
    {
        var svar = await factory.CreateClient().GetAsync($"/api/arenden/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.Unauthorized, svar.StatusCode);
    }
}

public record HandelseSvar(string Status, string Kommentar, DateTimeOffset Tid);

public record ArendeSvar(
    Guid Id, string Arendenummer, string Modell, string Serienummer, string Felbeskrivning,
    bool Garanti, DateOnly? Inkopsdatum, string Status, DateTimeOffset Skapad,
    string? Felorsak, string? SkickaTill, List<HandelseSvar> Historik, OffertSvarDto? Offert);
