using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Reparationsportal.Domain;
using Reparationsportal.Infrastructure.Data;

namespace Reparationsportal.IntegrationTests;

/// <summary>US-3.2 Uppdatera status med kommentar, och MB-2 för statusändringar.</summary>
public class StatusTester(ApiFactory factory) : IClassFixture<ApiFactory>
{
    /// <summary>Kalle anmäler, Jo väljer Göteborg och Ahmed tar emot kameran.</summary>
    private async Task<AnmaltSvar> MottagetIGoteborgAsync()
    {
        var kund = await factory.InloggadKlientAsync("kalle@exempel.se");
        var svar = await kund.PostAsJsonAsync("/api/arenden",
            new { modell = "X2D 100C", serienummer = "XX-000900", felbeskrivning = "Slutaren fastnar.", garanti = false });
        svar.EnsureSuccessStatusCode();
        var anmalt = (await svar.Content.ReadFromJsonAsync<AnmaltSvar>())!;
        await factory.ValjVerkstadAsync(anmalt.Id, Testdata.Goteborg);
        var ahmed = await factory.InloggadKlientAsync("ahmed@exempel.se");
        (await ahmed.PostAsync($"/api/arenden/{anmalt.Id}/mottagen", null)).EnsureSuccessStatusCode();
        return anmalt;
    }

    /// <summary>Offert och kundens svar (US-3.3, US-1.4) är inte byggda, så statusen sätts direkt i databasen.</summary>
    private async Task SattStatusAsync(Guid arendeId, ArendeStatus status)
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var arende = await db.Arenden.SingleAsync(a => a.Id == arendeId);
        db.Entry(arende).Property(a => a.Status).CurrentValue = status;
        await db.SaveChangesAsync();
    }

    private static Task<HttpResponseMessage> BytAsync(HttpClient klient, Guid id, string status, string? kommentar = null) =>
        klient.PostAsJsonAsync($"/api/arenden/{id}/status", new { status, kommentar });

    [Fact]
    public async Task Felsokning_med_kommentar_syns_for_kunden()
    {
        var anmalt = await MottagetIGoteborgAsync();
        var ahmed = await factory.InloggadKlientAsync("ahmed@exempel.se");

        var svar = await BytAsync(ahmed, anmalt.Id, "Felsokning", "Vi tittar på slutaren.");

        Assert.Equal(HttpStatusCode.OK, svar.StatusCode);
        var vy = (await svar.Content.ReadFromJsonAsync<PersonalArendeSvar>())!;
        Assert.Equal("Felsokning", vy.Status);
        Assert.Empty(vy.NastaSteg); // nästa steg är offerten
        var kalle = await factory.InloggadKlientAsync("kalle@exempel.se");
        var kundensVy = (await kalle.GetFromJsonAsync<ArendeSvar>($"/api/arenden/{anmalt.Id}"))!;
        Assert.Equal("Felsokning", kundensVy.Status);
        Assert.Equal("Vi tittar på slutaren.", kundensVy.Historik[0].Kommentar);
    }

    [Fact]
    public async Task Under_reparation_till_Klar_for_retur_sparas_med_kommentar()
    {
        var anmalt = await MottagetIGoteborgAsync();
        await SattStatusAsync(anmalt.Id, ArendeStatus.UnderReparation);
        var ahmed = await factory.InloggadKlientAsync("ahmed@exempel.se");
        Assert.Equal(["KlarForRetur"], (await ahmed.GetFromJsonAsync<PersonalArendeSvar>($"/api/arenden/{anmalt.Id}"))!.NastaSteg);

        var svar = await BytAsync(ahmed, anmalt.Id, "KlarForRetur", "Ny slutare monterad och testad.");

        Assert.Equal(HttpStatusCode.OK, svar.StatusCode);
        var kalle = await factory.InloggadKlientAsync("kalle@exempel.se");
        var senaste = (await kalle.GetFromJsonAsync<ArendeSvar>($"/api/arenden/{anmalt.Id}"))!.Historik[0];
        Assert.Equal(("KlarForRetur", "Ny slutare monterad och testad."), (senaste.Status, senaste.Kommentar));
    }

    [Fact]
    public async Task Felsokning_till_Avslutad_ger_409_med_vad_som_ar_nasta_steg()
    {
        var anmalt = await MottagetIGoteborgAsync();
        var ahmed = await factory.InloggadKlientAsync("ahmed@exempel.se");
        await BytAsync(ahmed, anmalt.Id, "Felsokning");

        var svar = await BytAsync(ahmed, anmalt.Id, "Avslutad");

        Assert.Equal(HttpStatusCode.Conflict, svar.StatusCode);
        Assert.Contains("skriva offerten", (await svar.Content.ReadFromJsonAsync<ProblemDetails>())!.Title);
        Assert.Equal("Felsokning", (await ahmed.GetFromJsonAsync<PersonalArendeSvar>($"/api/arenden/{anmalt.Id}"))!.Status);
    }

    [Fact]
    public async Task Offert_skickad_till_Under_reparation_ger_409()
    {
        var anmalt = await MottagetIGoteborgAsync();
        await SattStatusAsync(anmalt.Id, ArendeStatus.OffertSkickad);
        var ahmed = await factory.InloggadKlientAsync("ahmed@exempel.se");

        var svar = await BytAsync(ahmed, anmalt.Id, "UnderReparation");

        Assert.Equal(HttpStatusCode.Conflict, svar.StatusCode);
        Assert.Contains("Bara kunden", (await svar.Content.ReadFromJsonAsync<ProblemDetails>())!.Title);
    }

    [Fact]
    public async Task Tekniker_pa_annan_verkstad_far_404_och_inget_andras()
    {
        var anmalt = await MottagetIGoteborgAsync();
        var sara = await factory.InloggadKlientAsync("sara.partner@exempel.se");

        var svar = await BytAsync(sara, anmalt.Id, "Felsokning");

        Assert.Equal(HttpStatusCode.NotFound, svar.StatusCode);
        var jo = await factory.InloggadKlientAsync("jo@exempel.se");
        var vy = (await jo.GetFromJsonAsync<PersonalArendeSvar>($"/api/arenden/{anmalt.Id}"))!;
        Assert.Equal("Mottagen", vy.Status);
        Assert.Equal(2, vy.Historik.Count);
    }

    [Theory]
    [InlineData("jo@exempel.se")]
    [InlineData("kalle@exempel.se")]
    public async Task Koordinator_och_kund_far_inte_andra_status(string epost)
    {
        var anmalt = await MottagetIGoteborgAsync();
        var klient = await factory.InloggadKlientAsync(epost);

        var svar = await BytAsync(klient, anmalt.Id, "Felsokning");

        Assert.Equal(HttpStatusCode.Forbidden, svar.StatusCode);
    }

    [Theory]
    [InlineData("Klar")]
    [InlineData("6")]
    [InlineData("")]
    public async Task Okand_status_ger_400(string status)
    {
        var anmalt = await MottagetIGoteborgAsync();
        var ahmed = await factory.InloggadKlientAsync("ahmed@exempel.se");

        var svar = await BytAsync(ahmed, anmalt.Id, status);

        Assert.Equal(HttpStatusCode.BadRequest, svar.StatusCode);
        Assert.Equal("Mottagen", (await ahmed.GetFromJsonAsync<PersonalArendeSvar>($"/api/arenden/{anmalt.Id}"))!.Status);
    }

    [Fact]
    public async Task For_lang_kommentar_ger_400()
    {
        var anmalt = await MottagetIGoteborgAsync();
        var ahmed = await factory.InloggadKlientAsync("ahmed@exempel.se");

        var svar = await BytAsync(ahmed, anmalt.Id, "Felsokning", new string('x', 1001));

        Assert.Equal(HttpStatusCode.BadRequest, svar.StatusCode);
        var fel = (await svar.Content.ReadFromJsonAsync<ValidationProblemDetails>())!;
        Assert.True(fel.Errors.ContainsKey("Kommentar"));
    }
}
