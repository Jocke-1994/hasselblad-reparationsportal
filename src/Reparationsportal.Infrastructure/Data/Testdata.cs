using Reparationsportal.Domain;
using Reparationsportal.Domain.Entiteter;

namespace Reparationsportal.Infrastructure.Data;

/// <summary>Påhittad testdata, även adresserna. Fasta id:n så att migreringarna blir stabila.</summary>
public static class Testdata
{
    public static readonly Guid Goteborg = Guid.Parse("8f2b6c1e-0000-4000-8000-000000000001");
    public static readonly Guid PartnerStockholm = Guid.Parse("8f2b6c1e-0000-4000-8000-000000000002");
    public static readonly Guid PartnerMalmo = Guid.Parse("8f2b6c1e-0000-4000-8000-000000000003");

    public static Verkstad[] Verkstader =>
    [
        new() { Id = Goteborg, Namn = "Göteborg", ArPartner = false, Adress = "Serviceverkstaden, Box 000, 400 00 Göteborg" },
        new() { Id = PartnerStockholm, Namn = "Partner Stockholm", ArPartner = true, Adress = "Partner Stockholm, Box 000, 100 00 Stockholm" },
        new() { Id = PartnerMalmo, Namn = "Partner Malmö", ArPartner = true, Adress = "Partner Malmö, Box 000, 200 00 Malmö" },
    ];

    /// <summary>Påhittat lösenord för alla testkonton. Står i README, skyddar inget riktigt.</summary>
    public const string TestLosenord = "Testkonto-2026!";

    public record Testkonto(string Epost, string Namn, string Roll, Guid? VerkstadId = null);

    public static readonly Testkonto[] Konton =
    [
        new("elin@exempel.se", "Elin Bergström", Roller.Kund),
        new("kalle@exempel.se", "Kalle Nyström", Roller.Kund),
        new("nora@exempel.se", "Nora Lund", Roller.Kund),
        new("oskar@exempel.se", "Oskar Ek", Roller.Kund),
        new("ahmed@exempel.se", "Ahmed Karimi", Roller.Tekniker, Goteborg),
        new("sara.partner@exempel.se", "Sara Holm", Roller.Tekniker, PartnerStockholm),
        new("jo@exempel.se", "Jo Lindqvist", Roller.Koordinator),
    ];
}
