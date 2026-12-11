using Reparationsportal.Domain.Entiteter;

namespace Reparationsportal.Infrastructure.Data;

/// <summary>Påhittad testdata. Fasta id:n så att migreringarna blir stabila.</summary>
public static class Testdata
{
    public static readonly Guid Goteborg = Guid.Parse("8f2b6c1e-0000-4000-8000-000000000001");
    public static readonly Guid PartnerStockholm = Guid.Parse("8f2b6c1e-0000-4000-8000-000000000002");
    public static readonly Guid PartnerMalmo = Guid.Parse("8f2b6c1e-0000-4000-8000-000000000003");

    public static Verkstad[] Verkstader =>
    [
        new() { Id = Goteborg, Namn = "Göteborg", ArPartner = false },
        new() { Id = PartnerStockholm, Namn = "Partner Stockholm", ArPartner = true },
        new() { Id = PartnerMalmo, Namn = "Partner Malmö", ArPartner = true },
    ];
}
