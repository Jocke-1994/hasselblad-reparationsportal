using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Reparationsportal.Domain;
using Reparationsportal.Infrastructure.Data;

namespace Reparationsportal.IntegrationTests;

/// <summary>Testärendena som läggs in i den driftsatta appen: alla statusar finns, och varje roll ser bara sitt.</summary>
public class TestarendenTester
{
    private static async Task<ApiFactory> MedTestarendenAsync()
    {
        var factory = new ApiFactory();
        using var scope = factory.Services.CreateScope();
        await scope.ServiceProvider.GetRequiredService<Seeder>().KorAsync(medArenden: true);
        return factory;
    }

    [Fact]
    public async Task Alla_statusar_finns_och_en_andra_korning_lagger_inte_in_nagot_nytt()
    {
        using var factory = await MedTestarendenAsync();
        using var scope = factory.Services.CreateScope();
        var seeder = scope.ServiceProvider.GetRequiredService<Seeder>();
        await seeder.KorAsync(medArenden: true);

        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var statusar = await db.Arenden.Select(a => a.Status).Distinct().ToListAsync();
        Assert.Equal(Enum.GetValues<ArendeStatus>().Order(), statusar.Order());
        Assert.Equal(12, await db.Arenden.CountAsync());
        Assert.Equal(Enumerable.Range(1, 12), (await db.Arenden.Select(a => a.Lopnummer).ToListAsync()).Order());
    }

    [Fact]
    public async Task Varje_roll_ser_bara_sina_testarenden()
    {
        using var factory = await MedTestarendenAsync();

        var elin = await factory.InloggadKlientAsync("elin@exempel.se");
        Assert.Equal(3, (await elin.GetFromJsonAsync<List<object>>("/api/arenden/mina"))!.Count);

        var jo = await factory.InloggadKlientAsync("jo@exempel.se");
        Assert.Equal(2, (await jo.GetFromJsonAsync<List<object>>("/api/arenden/inkorg"))!.Count);

        // Sara på Partner Stockholm ser bara sin verkstads pågående: 503CW (Klar för retur), H5D-40 (Offert skickad)
        // och 501CM (Mottagen). Göteborgs och Malmös ärenden syns inte.
        var sara = await factory.InloggadKlientAsync("sara.partner@exempel.se");
        var saras = (await sara.GetFromJsonAsync<List<RadSvar>>("/api/verkstad/arenden"))!;
        Assert.Equal(["501CM", "503CW", "H5D-40"], saras.Select(a => a.Modell).Order());
    }
}
