using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Reparationsportal.Infrastructure.Data;

namespace Reparationsportal.IntegrationTests;

/// <summary>
/// Startar hela API:t i minnet. Varje fabrik får en egen SQLite-databas i minnet,
/// som lever så länge anslutningen är öppen, så att testerna inte delar data.
/// </summary>
public class ApiFactory : WebApplicationFactory<Program>
{
    public const string TestNyckel = "test-nyckel-som-bara-finns-i-testerna-0123456789";

    private readonly SqliteConnection _anslutning = new("Data Source=:memory:");

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        // Påhittad nyckel bara för testerna. Riktiga nycklar ligger aldrig i repot.
        builder.UseSetting("Jwt:Nyckel", TestNyckel);
        builder.ConfigureServices(services =>
        {
            services.RemoveAll<DbContextOptions<AppDbContext>>();
            services.RemoveAll<IDbContextOptionsConfiguration<AppDbContext>>();
            _anslutning.Open();
            services.AddDbContext<AppDbContext>(o => o.UseSqlite(_anslutning));
        });
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing) _anslutning.Dispose();
    }

    /// <summary>Loggar in och ger en klient som skickar token i varje anrop.</summary>
    public async Task<HttpClient> InloggadKlientAsync(string epost)
    {
        var klient = CreateClient();
        var svar = await klient.PostAsJsonAsync("/api/auth/logga-in", new { epost, losenord = Testdata.TestLosenord });
        svar.EnsureSuccessStatusCode();
        var inloggning = await svar.Content.ReadFromJsonAsync<InloggningSvar>();
        klient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", inloggning!.Token);
        return klient;
    }

    /// <summary>
    /// Lägger ärendet på en verkstad, som koordinatorn gör i US-2.2. Den storyn är inte byggd än,
    /// så testerna skriver direkt i databasen tills den finns.
    /// </summary>
    public async Task ValjVerkstadAsync(Guid arendeId, Guid verkstadId)
    {
        using var scope = Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var arende = await db.Arenden.SingleAsync(a => a.Id == arendeId);
        db.Entry(arende).Property(a => a.VerkstadId).CurrentValue = verkstadId;
        await db.SaveChangesAsync();
    }
}

public record InloggningSvar(string Token, DateTimeOffset GiltigTill, string Namn, string Roll);
