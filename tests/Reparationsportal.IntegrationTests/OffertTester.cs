using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using Reparationsportal.Infrastructure.Data;

namespace Reparationsportal.IntegrationTests;

/// <summary>US-3.3 Skriva offert, och sista delen av MB-2 (offert på en annan verkstads ärende).</summary>
public class OffertTester(ApiFactory factory) : IClassFixture<ApiFactory>
{
    /// <summary>Kalle anmäler, Jo väljer Göteborg och Ahmed tar emot och börjar felsöka. Allt genom API:t.</summary>
    private async Task<AnmaltSvar> IFelsokningAsync()
    {
        var kund = await factory.InloggadKlientAsync("kalle@exempel.se");
        var svar = await kund.PostAsJsonAsync("/api/arenden",
            new { modell = "X2D 100C", serienummer = "XX-000910", felbeskrivning = "Slutaren fastnar.", garanti = true, inkopsdatum = "2025-03-01" });
        svar.EnsureSuccessStatusCode();
        var anmalt = (await svar.Content.ReadFromJsonAsync<AnmaltSvar>())!;
        await factory.ValjVerkstadAsync(anmalt.Id, Testdata.Goteborg);
        var ahmed = await factory.InloggadKlientAsync("ahmed@exempel.se");
        (await ahmed.PostAsync($"/api/arenden/{anmalt.Id}/mottagen", null)).EnsureSuccessStatusCode();
        (await ahmed.PostAsJsonAsync($"/api/arenden/{anmalt.Id}/status", new { status = "Felsokning" })).EnsureSuccessStatusCode();
        return anmalt;
    }

    private static Task<HttpResponseMessage> SkickaAsync(HttpClient klient, Guid id, int? beloppKr = 4500, bool garanti = false,
        int? beraknadeDagar = 5) =>
        klient.PostAsJsonAsync($"/api/arenden/{id}/offert", new
        {
            felorsak = "Slutarlamellen är böjd.",
            atgard = "Byta slutarenheten och kalibrera.",
            beloppKr,
            beraknadeDagar,
            garanti,
        });

    [Fact]
    public async Task Offert_pa_4500_kr_ger_Offert_skickad_och_kunden_ser_beloppet()
    {
        var anmalt = await IFelsokningAsync();
        var ahmed = await factory.InloggadKlientAsync("ahmed@exempel.se");

        var svar = await SkickaAsync(ahmed, anmalt.Id);

        Assert.Equal(HttpStatusCode.OK, svar.StatusCode);
        Assert.Equal("OffertSkickad", (await svar.Content.ReadFromJsonAsync<PersonalArendeSvar>())!.Status);
        var kalle = await factory.InloggadKlientAsync("kalle@exempel.se");
        var kundensVy = (await kalle.GetFromJsonAsync<ArendeSvar>($"/api/arenden/{anmalt.Id}"))!;
        Assert.Equal("OffertSkickad", kundensVy.Status);
        Assert.Equal(4500, kundensVy.Offert!.BeloppKr);
        Assert.Equal("Byta slutarenheten och kalibrera.", kundensVy.Offert.Atgard);
        Assert.Equal("Obesvarad", kundensVy.Offert.Svar);
        Assert.Equal("Slutarlamellen är böjd.", kundensVy.Felorsak);
    }

    [Theory]
    [InlineData(-100)]
    [InlineData(null)]
    public async Task Negativt_eller_tomt_belopp_sparas_inte(int? belopp)
    {
        var anmalt = await IFelsokningAsync();
        var ahmed = await factory.InloggadKlientAsync("ahmed@exempel.se");

        var svar = await SkickaAsync(ahmed, anmalt.Id, beloppKr: belopp);

        Assert.Equal(HttpStatusCode.BadRequest, svar.StatusCode);
        Assert.True((await svar.Content.ReadFromJsonAsync<ValidationProblemDetails>())!.Errors.ContainsKey("BeloppKr"));
        var vy = (await ahmed.GetFromJsonAsync<PersonalArendeSvar>($"/api/arenden/{anmalt.Id}"))!;
        Assert.Equal("Felsokning", vy.Status);
        Assert.Null(vy.Offert);
    }

    [Fact]
    public async Task En_andra_offert_ger_409_och_den_forsta_visas()
    {
        var anmalt = await IFelsokningAsync();
        var ahmed = await factory.InloggadKlientAsync("ahmed@exempel.se");
        (await SkickaAsync(ahmed, anmalt.Id, beloppKr: 4500)).EnsureSuccessStatusCode();

        var igen = await SkickaAsync(ahmed, anmalt.Id, beloppKr: 900);

        Assert.Equal(HttpStatusCode.Conflict, igen.StatusCode);
        Assert.Equal(4500, (await ahmed.GetFromJsonAsync<PersonalArendeSvar>($"/api/arenden/{anmalt.Id}"))!.Offert!.BeloppKr);
    }

    [Fact]
    public async Task Garanti_ger_0_kr_och_kunden_far_ta_stallning()
    {
        var anmalt = await IFelsokningAsync();
        var ahmed = await factory.InloggadKlientAsync("ahmed@exempel.se");

        var svar = await SkickaAsync(ahmed, anmalt.Id, beloppKr: 4500, garanti: true);

        Assert.Equal(HttpStatusCode.OK, svar.StatusCode);
        var kalle = await factory.InloggadKlientAsync("kalle@exempel.se");
        var kundensVy = (await kalle.GetFromJsonAsync<ArendeSvar>($"/api/arenden/{anmalt.Id}"))!;
        Assert.Equal(0, kundensVy.Offert!.BeloppKr);
        Assert.True(kundensVy.Offert.Garanti);
        Assert.Equal("OffertSkickad", kundensVy.Status);
    }

    [Fact]
    public async Task Tekniker_pa_annan_verkstad_far_404_och_ingen_offert_skapas()
    {
        var anmalt = await IFelsokningAsync();
        var sara = await factory.InloggadKlientAsync("sara.partner@exempel.se");

        var svar = await SkickaAsync(sara, anmalt.Id);

        Assert.Equal(HttpStatusCode.NotFound, svar.StatusCode);
        var jo = await factory.InloggadKlientAsync("jo@exempel.se");
        var vy = (await jo.GetFromJsonAsync<PersonalArendeSvar>($"/api/arenden/{anmalt.Id}"))!;
        Assert.Null(vy.Offert);
        Assert.Equal("Felsokning", vy.Status);
    }

    [Theory]
    [InlineData("jo@exempel.se")]
    [InlineData("kalle@exempel.se")]
    public async Task Koordinator_och_kund_far_inte_skriva_offert(string epost)
    {
        var anmalt = await IFelsokningAsync();
        var klient = await factory.InloggadKlientAsync(epost);

        var svar = await SkickaAsync(klient, anmalt.Id);

        Assert.Equal(HttpStatusCode.Forbidden, svar.StatusCode);
    }

    [Fact]
    public async Task Offert_innan_felsokning_ger_409()
    {
        var kund = await factory.InloggadKlientAsync("kalle@exempel.se");
        var anmalt = (await (await kund.PostAsJsonAsync("/api/arenden",
            new { modell = "907X 50C", serienummer = "XX-000911", felbeskrivning = "Suddig sökare.", garanti = false }))
            .Content.ReadFromJsonAsync<AnmaltSvar>())!;
        await factory.ValjVerkstadAsync(anmalt.Id, Testdata.Goteborg);
        var ahmed = await factory.InloggadKlientAsync("ahmed@exempel.se");

        var svar = await SkickaAsync(ahmed, anmalt.Id);

        Assert.Equal(HttpStatusCode.Conflict, svar.StatusCode);
    }
}

public record OffertSvarDto(string Atgard, int BeloppKr, int BeraknadeDagar, bool Garanti, DateTimeOffset Skickad,
    string Svar, DateTimeOffset? Besvarad);
