using System.Net;
using System.Net.Http.Json;
using Microsoft.Extensions.DependencyInjection;
using Reparationsportal.Infrastructure.Data;

namespace Reparationsportal.IntegrationTests;

/// <summary>GET /api/matvarden: M-1 och M-2 räknas ur databasen, och bara koordinatorn får se dem.</summary>
public class MatvardeTester
{
    public record M1Svar(int Antal, double? MedianArbetsdagar, int MalArbetsdagar);
    public record M2Svar(int Raknade, int InomTid, double? Andel, double Mal);
    public record RapportSvar(M1Svar M1, M2Svar M2);

    [Fact]
    public async Task Koordinatorn_far_matvardena_for_testarendena()
    {
        using var factory = new ApiFactory();
        using (var scope = factory.Services.CreateScope())
        {
            await scope.ServiceProvider.GetRequiredService<Seeder>().KorAsync(medArenden: true);
        }
        var jo = await factory.InloggadKlientAsync("jo@exempel.se");

        var rapport = (await jo.GetFromJsonAsync<RapportSvar>("/api/matvarden"))!;

        // Sju av testärendena har fått en offert. Alla sju är besvarade eller äldre än 48 timmar.
        Assert.Equal(7, rapport.M1.Antal);
        Assert.NotNull(rapport.M1.MedianArbetsdagar);
        Assert.Equal(7, rapport.M2.Raknade);
        Assert.InRange(rapport.M2.Andel!.Value, 0, 1);
    }

    [Fact]
    public async Task Utan_arenden_finns_inga_varden_an()
    {
        using var factory = new ApiFactory();
        var jo = await factory.InloggadKlientAsync("jo@exempel.se");

        var rapport = (await jo.GetFromJsonAsync<RapportSvar>("/api/matvarden"))!;

        Assert.Equal((0, (double?)null), (rapport.M1.Antal, rapport.M1.MedianArbetsdagar));
        Assert.Null(rapport.M2.Andel);
    }

    [Theory]
    [InlineData("elin@exempel.se")]
    [InlineData("ahmed@exempel.se")]
    public async Task Kund_och_tekniker_far_403(string epost)
    {
        using var factory = new ApiFactory();
        var klient = await factory.InloggadKlientAsync(epost);

        Assert.Equal(HttpStatusCode.Forbidden, (await klient.GetAsync("/api/matvarden")).StatusCode);
    }

    [Fact]
    public async Task Utan_inloggning_ger_401()
    {
        using var factory = new ApiFactory();
        Assert.Equal(HttpStatusCode.Unauthorized, (await factory.CreateClient().GetAsync("/api/matvarden")).StatusCode);
    }
}
