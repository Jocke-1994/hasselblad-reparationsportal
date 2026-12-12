using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using Reparationsportal.Infrastructure.Data;

namespace Reparationsportal.IntegrationTests;

/// <summary>US-1.4 Godkänna eller neka offert, och MB-3 och MB-4.</summary>
public class OffertSvarTester(ApiFactory factory) : IClassFixture<ApiFactory>
{
    /// <summary>Kalles ärende med en offert på 4 500 kr, hela vägen genom API:t.</summary>
    private async Task<AnmaltSvar> MedOffertAsync()
    {
        var kund = await factory.InloggadKlientAsync("kalle@exempel.se");
        var anmalt = (await (await kund.PostAsJsonAsync("/api/arenden",
            new { modell = "X2D 100C", serienummer = "XX-000920", felbeskrivning = "Slutaren fastnar.", garanti = false }))
            .Content.ReadFromJsonAsync<AnmaltSvar>())!;
        await factory.ValjVerkstadAsync(anmalt.Id, Testdata.Goteborg);
        var ahmed = await factory.InloggadKlientAsync("ahmed@exempel.se");
        (await ahmed.PostAsync($"/api/arenden/{anmalt.Id}/mottagen", null)).EnsureSuccessStatusCode();
        (await ahmed.PostAsJsonAsync($"/api/arenden/{anmalt.Id}/status", new { status = "Felsokning" })).EnsureSuccessStatusCode();
        (await ahmed.PostAsJsonAsync($"/api/arenden/{anmalt.Id}/offert", new
        {
            felorsak = "Böjd lamell.", atgard = "Byta slutaren.", beloppKr = 4500, beraknadeDagar = 5, garanti = false,
        })).EnsureSuccessStatusCode();
        return anmalt;
    }

    private static Task<HttpResponseMessage> SvaraAsync(HttpClient klient, Guid id, object svar) =>
        klient.PostAsJsonAsync($"/api/arenden/{id}/offert/svar", svar);

    [Fact]
    public async Task Godkand_offert_ger_Under_reparation_och_teknikern_ser_det()
    {
        var anmalt = await MedOffertAsync();
        var kalle = await factory.InloggadKlientAsync("kalle@exempel.se");

        var svar = await SvaraAsync(kalle, anmalt.Id, new { godkann = true });

        Assert.Equal(HttpStatusCode.OK, svar.StatusCode);
        var vy = (await svar.Content.ReadFromJsonAsync<ArendeSvar>())!;
        Assert.Equal("UnderReparation", vy.Status);
        Assert.Equal("Godkand", vy.Offert!.Svar);
        Assert.NotNull(vy.Offert.Besvarad);
        var ahmed = await factory.InloggadKlientAsync("ahmed@exempel.se");
        var personalensVy = (await ahmed.GetFromJsonAsync<PersonalArendeSvar>($"/api/arenden/{anmalt.Id}"))!;
        Assert.Equal("Godkand", personalensVy.Offert!.Svar);
        Assert.Equal(["KlarForRetur"], personalensVy.NastaSteg);
    }

    [Fact]
    public async Task Nekad_offert_ger_Klar_for_retur()
    {
        var anmalt = await MedOffertAsync();
        var kalle = await factory.InloggadKlientAsync("kalle@exempel.se");

        var svar = await SvaraAsync(kalle, anmalt.Id, new { godkann = false });

        var vy = (await svar.Content.ReadFromJsonAsync<ArendeSvar>())!;
        Assert.Equal("KlarForRetur", vy.Status);
        Assert.Equal("Nekad", vy.Offert!.Svar);
    }

    [Fact]
    public async Task Besvarad_offert_ger_409_och_det_forsta_svaret_star_kvar()
    {
        var anmalt = await MedOffertAsync();
        var kalle = await factory.InloggadKlientAsync("kalle@exempel.se");
        (await SvaraAsync(kalle, anmalt.Id, new { godkann = false })).EnsureSuccessStatusCode();

        var igen = await SvaraAsync(kalle, anmalt.Id, new { godkann = true });

        Assert.Equal(HttpStatusCode.Conflict, igen.StatusCode);
        Assert.Contains("redan nekad", (await igen.Content.ReadFromJsonAsync<ProblemDetails>())!.Title);
        var vy = (await kalle.GetFromJsonAsync<ArendeSvar>($"/api/arenden/{anmalt.Id}"))!;
        Assert.Equal(("Nekad", "KlarForRetur"), (vy.Offert!.Svar, vy.Status));
    }

    [Fact]
    public async Task Svar_som_saknas_ger_400()
    {
        var anmalt = await MedOffertAsync();
        var kalle = await factory.InloggadKlientAsync("kalle@exempel.se");

        var svar = await SvaraAsync(kalle, anmalt.Id, new { });

        Assert.Equal(HttpStatusCode.BadRequest, svar.StatusCode);
        Assert.Equal("Obesvarad", (await kalle.GetFromJsonAsync<ArendeSvar>($"/api/arenden/{anmalt.Id}"))!.Offert!.Svar);
    }

    [Fact]
    public async Task En_annan_kund_far_404_och_offerten_ar_obesvarad()
    {
        var anmalt = await MedOffertAsync();
        var elin = await factory.InloggadKlientAsync("elin@exempel.se");

        var svar = await SvaraAsync(elin, anmalt.Id, new { godkann = true });

        Assert.Equal(HttpStatusCode.NotFound, svar.StatusCode);
        var kalle = await factory.InloggadKlientAsync("kalle@exempel.se");
        Assert.Equal("Obesvarad", (await kalle.GetFromJsonAsync<ArendeSvar>($"/api/arenden/{anmalt.Id}"))!.Offert!.Svar);
    }

    [Fact]
    public async Task MB3_kund_som_skickar_nytt_belopp_far_det_ignorerat()
    {
        var anmalt = await MedOffertAsync();
        var kalle = await factory.InloggadKlientAsync("kalle@exempel.se");

        var svar = await SvaraAsync(kalle, anmalt.Id, new { godkann = true, beloppKr = 1, status = "Avslutad" });

        Assert.Equal(HttpStatusCode.OK, svar.StatusCode);
        var vy = (await svar.Content.ReadFromJsonAsync<ArendeSvar>())!;
        Assert.Equal(4500, vy.Offert!.BeloppKr);
        Assert.Equal("UnderReparation", vy.Status);
    }

    [Fact]
    public async Task MB3_kund_far_403_pa_statusandring()
    {
        var anmalt = await MedOffertAsync();
        var kalle = await factory.InloggadKlientAsync("kalle@exempel.se");

        var svar = await kalle.PostAsJsonAsync($"/api/arenden/{anmalt.Id}/status", new { status = "KlarForRetur" });

        Assert.Equal(HttpStatusCode.Forbidden, svar.StatusCode);
    }

    [Theory]
    [InlineData("ahmed@exempel.se")]
    [InlineData("jo@exempel.se")]
    public async Task MB4_personal_far_403_och_offerten_ar_obesvarad(string epost)
    {
        var anmalt = await MedOffertAsync();
        var klient = await factory.InloggadKlientAsync(epost);

        var svar = await SvaraAsync(klient, anmalt.Id, new { godkann = true });

        Assert.Equal(HttpStatusCode.Forbidden, svar.StatusCode);
        var kalle = await factory.InloggadKlientAsync("kalle@exempel.se");
        var vy = (await kalle.GetFromJsonAsync<ArendeSvar>($"/api/arenden/{anmalt.Id}"))!;
        Assert.Equal(("Obesvarad", "OffertSkickad"), (vy.Offert!.Svar, vy.Status));
    }
}
