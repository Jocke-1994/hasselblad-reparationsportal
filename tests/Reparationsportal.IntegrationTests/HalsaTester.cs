using System.Net;
using System.Net.Http.Json;

namespace Reparationsportal.IntegrationTests;

public class HalsaTester(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private readonly HttpClient _klient = factory.CreateClient();

    [Fact]
    public async Task Halsa_svarar_ok_och_nar_databasen()
    {
        var svar = await _klient.GetAsync("/api/halsa");

        Assert.Equal(HttpStatusCode.OK, svar.StatusCode);
        var innehall = await svar.Content.ReadFromJsonAsync<Dictionary<string, string>>();
        Assert.Equal("ok", innehall!["status"]);
    }

    [Fact]
    public async Task Okand_adress_ger_404_som_ProblemDetails()
    {
        var svar = await _klient.GetAsync("/api/finns-inte");

        Assert.Equal(HttpStatusCode.NotFound, svar.StatusCode);
        Assert.Equal("application/problem+json", svar.Content.Headers.ContentType?.MediaType);
    }
}
