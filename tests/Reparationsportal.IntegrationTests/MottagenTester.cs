using System.Net;
using System.Net.Http.Json;
using Reparationsportal.Infrastructure.Data;

namespace Reparationsportal.IntegrationTests;

/// <summary>US-2.3 Söka fram och markera kameran mottagen, och MB-2 för det som byggs här.</summary>
public class MottagenTester(ApiFactory factory) : IClassFixture<ApiFactory>
{
    /// <summary>Kalle anmäler, och koordinatorn har lagt ärendet på verkstaden (Göteborg om inget annat sägs).</summary>
    private async Task<AnmaltSvar> KundAnmalerAsync(bool utanVerkstad = false, Guid? verkstad = null)
    {
        var kund = await factory.InloggadKlientAsync("kalle@exempel.se");
        var svar = await kund.PostAsJsonAsync("/api/arenden",
            new { modell = "X1D II 50C", serienummer = "XX-000311", felbeskrivning = "Startar inte efter regn.", garanti = false });
        svar.EnsureSuccessStatusCode();
        var anmalt = (await svar.Content.ReadFromJsonAsync<AnmaltSvar>())!;
        if (!utanVerkstad) await factory.ValjVerkstadAsync(anmalt.Id, verkstad ?? Testdata.Goteborg);
        return anmalt;
    }

    [Fact]
    public async Task Tekniker_i_Goteborg_hittar_arendet_pa_numret()
    {
        var anmalt = await KundAnmalerAsync();
        var ahmed = await factory.InloggadKlientAsync("ahmed@exempel.se");

        var rader = await ahmed.GetFromJsonAsync<List<VerkstadRadSvar>>($"/api/verkstad/arenden?nummer={anmalt.Arendenummer.ToLowerInvariant()}");

        var rad = Assert.Single(rader!);
        Assert.Equal(anmalt.Id, rad.Id);
        Assert.Equal("Kalle Nyström", rad.Kund);
        Assert.Equal("Anmald", rad.Status);
    }

    [Fact]
    public async Task Tekniker_pa_partner_hittar_inte_Goteborgs_arende()
    {
        var anmalt = await KundAnmalerAsync();
        var sara = await factory.InloggadKlientAsync("sara.partner@exempel.se");

        var rader = await sara.GetFromJsonAsync<List<VerkstadRadSvar>>($"/api/verkstad/arenden?nummer={anmalt.Arendenummer}");
        var oppna = await sara.GetAsync($"/api/arenden/{anmalt.Id}");

        Assert.Empty(rader!);
        Assert.Equal(HttpStatusCode.NotFound, oppna.StatusCode);
    }

    [Fact]
    public async Task Okant_eller_konstigt_nummer_ger_tom_lista()
    {
        var ahmed = await factory.InloggadKlientAsync("ahmed@exempel.se");

        var okant = await ahmed.GetFromJsonAsync<List<VerkstadRadSvar>>("/api/verkstad/arenden?nummer=R-1999-9999");
        var konstigt = await ahmed.GetFromJsonAsync<List<VerkstadRadSvar>>("/api/verkstad/arenden?nummer=hej");

        Assert.Empty(okant!);
        Assert.Empty(konstigt!);
    }

    [Fact]
    public async Task Markera_mottagen_ger_status_Mottagen_som_kunden_ser_i_historiken()
    {
        var anmalt = await KundAnmalerAsync();
        var ahmed = await factory.InloggadKlientAsync("ahmed@exempel.se");

        var svar = await ahmed.PostAsync($"/api/arenden/{anmalt.Id}/mottagen", null);

        Assert.Equal(HttpStatusCode.OK, svar.StatusCode);
        Assert.Equal("Mottagen", (await svar.Content.ReadFromJsonAsync<PersonalArendeSvar>())!.Status);

        var kalle = await factory.InloggadKlientAsync("kalle@exempel.se");
        var kundensVy = await kalle.GetFromJsonAsync<ArendeSvar>($"/api/arenden/{anmalt.Id}");
        Assert.Equal("Mottagen", kundensVy!.Status);
        Assert.Equal("Mottagen", kundensVy.Historik[0].Status);
        Assert.Null(kundensVy.SkickaTill); // kameran är framme
    }

    [Fact]
    public async Task Koordinatorn_kan_markera_mottagen_som_reserv()
    {
        var anmalt = await KundAnmalerAsync();
        var jo = await factory.InloggadKlientAsync("jo@exempel.se");

        var hittat = await jo.GetFromJsonAsync<List<VerkstadRadSvar>>($"/api/verkstad/arenden?nummer={anmalt.Arendenummer}");
        var svar = await jo.PostAsync($"/api/arenden/{anmalt.Id}/mottagen", null);

        Assert.Single(hittat!);
        Assert.Equal(HttpStatusCode.OK, svar.StatusCode);
    }

    [Fact]
    public async Task Redan_mottaget_ger_409()
    {
        var anmalt = await KundAnmalerAsync();
        var ahmed = await factory.InloggadKlientAsync("ahmed@exempel.se");
        await ahmed.PostAsync($"/api/arenden/{anmalt.Id}/mottagen", null);

        var igen = await ahmed.PostAsync($"/api/arenden/{anmalt.Id}/mottagen", null);

        Assert.Equal(HttpStatusCode.Conflict, igen.StatusCode);
        var vy = await ahmed.GetFromJsonAsync<PersonalArendeSvar>($"/api/arenden/{anmalt.Id}");
        Assert.Equal(2, vy!.Historik.Count); // Anmäld och en Mottagen, inte två
    }

    [Fact]
    public async Task Tekniker_pa_partner_kan_inte_markera_Goteborgs_arende()
    {
        var anmalt = await KundAnmalerAsync();
        var sara = await factory.InloggadKlientAsync("sara.partner@exempel.se");

        var svar = await sara.PostAsync($"/api/arenden/{anmalt.Id}/mottagen", null);

        Assert.Equal(HttpStatusCode.NotFound, svar.StatusCode);
        var kalle = await factory.InloggadKlientAsync("kalle@exempel.se");
        Assert.Equal("Anmald", (await kalle.GetFromJsonAsync<ArendeSvar>($"/api/arenden/{anmalt.Id}"))!.Status);
    }

    [Fact]
    public async Task Tekniker_pa_partner_markerar_mottaget_nar_arendet_ligger_dar()
    {
        var anmalt = await KundAnmalerAsync(verkstad: Testdata.PartnerStockholm);
        var sara = await factory.InloggadKlientAsync("sara.partner@exempel.se");

        var hittat = await sara.GetFromJsonAsync<List<VerkstadRadSvar>>($"/api/verkstad/arenden?nummer={anmalt.Arendenummer}");
        var svar = await sara.PostAsync($"/api/arenden/{anmalt.Id}/mottagen", null);

        Assert.Single(hittat!);
        Assert.Equal(HttpStatusCode.OK, svar.StatusCode);
    }

    [Fact]
    public async Task Arende_utan_verkstad_syns_inte_for_tekniker_och_kan_inte_tas_emot()
    {
        var anmalt = await KundAnmalerAsync(utanVerkstad: true);
        var ahmed = await factory.InloggadKlientAsync("ahmed@exempel.se");
        var jo = await factory.InloggadKlientAsync("jo@exempel.se");

        var tekniker = await ahmed.GetFromJsonAsync<List<VerkstadRadSvar>>($"/api/verkstad/arenden?nummer={anmalt.Arendenummer}");
        var koordinator = await jo.PostAsync($"/api/arenden/{anmalt.Id}/mottagen", null);

        Assert.Empty(tekniker!);
        Assert.Equal(HttpStatusCode.Conflict, koordinator.StatusCode);
    }

    [Fact]
    public async Task Kunden_kan_inte_markera_sitt_eget_arende_mottaget()
    {
        var anmalt = await KundAnmalerAsync();
        var kalle = await factory.InloggadKlientAsync("kalle@exempel.se");

        var svar = await kalle.PostAsync($"/api/arenden/{anmalt.Id}/mottagen", null);
        var sok = await kalle.GetAsync($"/api/verkstad/arenden?nummer={anmalt.Arendenummer}");

        Assert.Equal(HttpStatusCode.Forbidden, svar.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, sok.StatusCode);
    }

    [Fact]
    public async Task Personalen_ser_kund_och_verkstad_men_inte_kundens_epost()
    {
        var anmalt = await KundAnmalerAsync();
        var ahmed = await factory.InloggadKlientAsync("ahmed@exempel.se");

        var json = await ahmed.GetStringAsync($"/api/arenden/{anmalt.Id}");
        var vy = await ahmed.GetFromJsonAsync<PersonalArendeSvar>($"/api/arenden/{anmalt.Id}");

        Assert.Equal("Kalle Nyström", vy!.Kund);
        Assert.Equal("Göteborg", vy.Verkstad);
        Assert.DoesNotContain("kalle@exempel.se", json);
    }
}

public record VerkstadRadSvar(Guid Id, string Arendenummer, string Modell, string Serienummer, string Status, DateTimeOffset Skapad, string Kund);

public record PersonalArendeSvar(
    Guid Id, string Arendenummer, string Modell, string Serienummer, string Felbeskrivning,
    bool Garanti, DateOnly? Inkopsdatum, string Status, DateTimeOffset Skapad,
    string? Felorsak, string Kund, string? Verkstad, List<HandelseSvar> Historik, List<string> NastaSteg, OffertSvarDto? Offert);
