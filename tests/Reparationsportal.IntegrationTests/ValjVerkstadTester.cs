using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using Reparationsportal.Infrastructure.Data;

namespace Reparationsportal.IntegrationTests;

/// <summary>US-2.2 Välja verkstad för ett nytt ärende.</summary>
public class ValjVerkstadTester(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private async Task<AnmaltSvar> KundAnmalerAsync()
    {
        var kund = await factory.InloggadKlientAsync("kalle@exempel.se");
        var svar = await kund.PostAsJsonAsync("/api/arenden",
            new { modell = "V1D 4116", serienummer = "XX-000500", felbeskrivning = "Autofokus hittar inte.", garanti = false });
        svar.EnsureSuccessStatusCode();
        return (await svar.Content.ReadFromJsonAsync<AnmaltSvar>())!;
    }

    private static Task<HttpResponseMessage> ValjAsync(HttpClient klient, Guid arendeId, Guid? verkstadId) =>
        klient.PutAsJsonAsync($"/api/arenden/{arendeId}/verkstad", new { verkstadId });

    [Fact]
    public async Task Vald_partner_ser_arendet_och_kunden_ser_partnerns_adress()
    {
        var anmalt = await KundAnmalerAsync();
        var jo = await factory.InloggadKlientAsync("jo@exempel.se");

        var svar = await ValjAsync(jo, anmalt.Id, Testdata.PartnerStockholm);

        Assert.Equal(HttpStatusCode.OK, svar.StatusCode);
        var vy = (await svar.Content.ReadFromJsonAsync<PersonalArendeSvar>())!;
        Assert.Equal("Partner Stockholm", vy.Verkstad);
        Assert.Equal("Anmald", vy.Status);

        var sara = await factory.InloggadKlientAsync("sara.partner@exempel.se");
        Assert.Single((await sara.GetFromJsonAsync<List<VerkstadRadSvar>>($"/api/verkstad/arenden?nummer={anmalt.Arendenummer}"))!);

        var kalle = await factory.InloggadKlientAsync("kalle@exempel.se");
        var kundensVy = await kalle.GetFromJsonAsync<ArendeSvar>($"/api/arenden/{anmalt.Id}");
        Assert.Equal("Partner Stockholm, Box 000, 100 00 Stockholm", kundensVy!.SkickaTill);

        var inkorg = await jo.GetFromJsonAsync<List<VerkstadRadSvar>>("/api/arenden/inkorg");
        Assert.DoesNotContain(inkorg!, r => r.Id == anmalt.Id);
    }

    [Fact]
    public async Task Byte_fore_mottagen_flyttar_arendet_och_adressen()
    {
        var anmalt = await KundAnmalerAsync();
        var jo = await factory.InloggadKlientAsync("jo@exempel.se");
        await ValjAsync(jo, anmalt.Id, Testdata.Goteborg);

        var svar = await ValjAsync(jo, anmalt.Id, Testdata.PartnerStockholm);

        Assert.Equal(HttpStatusCode.OK, svar.StatusCode);
        var ahmed = await factory.InloggadKlientAsync("ahmed@exempel.se");
        Assert.Equal(HttpStatusCode.NotFound, (await ahmed.GetAsync($"/api/arenden/{anmalt.Id}")).StatusCode);
        var kalle = await factory.InloggadKlientAsync("kalle@exempel.se");
        Assert.Contains("Stockholm", (await kalle.GetFromJsonAsync<ArendeSvar>($"/api/arenden/{anmalt.Id}"))!.SkickaTill);
    }

    [Fact]
    public async Task Byte_efter_mottagen_ger_409_och_inget_andras()
    {
        var anmalt = await KundAnmalerAsync();
        var jo = await factory.InloggadKlientAsync("jo@exempel.se");
        await ValjAsync(jo, anmalt.Id, Testdata.Goteborg);
        var ahmed = await factory.InloggadKlientAsync("ahmed@exempel.se");
        (await ahmed.PostAsync($"/api/arenden/{anmalt.Id}/mottagen", null)).EnsureSuccessStatusCode();

        var svar = await ValjAsync(jo, anmalt.Id, Testdata.PartnerStockholm);

        Assert.Equal(HttpStatusCode.Conflict, svar.StatusCode);
        Assert.Equal("Göteborg", (await jo.GetFromJsonAsync<PersonalArendeSvar>($"/api/arenden/{anmalt.Id}"))!.Verkstad);
    }

    [Fact]
    public async Task Utan_vald_verkstad_sparas_inget()
    {
        var anmalt = await KundAnmalerAsync();
        var jo = await factory.InloggadKlientAsync("jo@exempel.se");

        var tomt = await ValjAsync(jo, anmalt.Id, null);
        var okand = await ValjAsync(jo, anmalt.Id, Guid.NewGuid());

        Assert.Equal(HttpStatusCode.BadRequest, tomt.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, okand.StatusCode);
        var fel = await okand.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.True(fel!.Errors.ContainsKey("VerkstadId"));
        Assert.Null((await jo.GetFromJsonAsync<PersonalArendeSvar>($"/api/arenden/{anmalt.Id}"))!.Verkstad);
    }

    [Fact]
    public async Task Okant_arende_ger_404()
    {
        var jo = await factory.InloggadKlientAsync("jo@exempel.se");

        var svar = await ValjAsync(jo, Guid.NewGuid(), Testdata.Goteborg);

        Assert.Equal(HttpStatusCode.NotFound, svar.StatusCode);
    }

    [Theory]
    [InlineData("ahmed@exempel.se")]
    [InlineData("kalle@exempel.se")]
    public async Task Bara_koordinatorn_far_valja_verkstad(string epost)
    {
        var anmalt = await KundAnmalerAsync();
        var klient = await factory.InloggadKlientAsync(epost);

        var svar = await ValjAsync(klient, anmalt.Id, Testdata.Goteborg);
        var lista = await klient.GetAsync("/api/verkstader");

        Assert.Equal(HttpStatusCode.Forbidden, svar.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, lista.StatusCode);
    }

    [Fact]
    public async Task Koordinatorn_far_verkstaderna_med_Goteborg_forst()
    {
        var jo = await factory.InloggadKlientAsync("jo@exempel.se");

        var verkstader = (await jo.GetFromJsonAsync<List<VerkstadSvar>>("/api/verkstader"))!;

        Assert.Equal(["Göteborg", "Partner Malmö", "Partner Stockholm"], verkstader.Select(v => v.Namn));
        Assert.False(verkstader[0].ArPartner);
    }
}

public record VerkstadSvar(Guid Id, string Namn, bool ArPartner);
