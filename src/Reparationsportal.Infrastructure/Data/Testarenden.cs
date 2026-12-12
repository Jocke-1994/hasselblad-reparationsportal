using Reparationsportal.Domain;
using Reparationsportal.Domain.Entiteter;

namespace Reparationsportal.Infrastructure.Data;

/// <summary>
/// Påhittade ärenden i alla statusar, med historik bakåt i tiden från när appen startar. Varje ärende
/// skapas med domänens egna metoder, så att testdatan följer samma regler som riktiga ärenden.
/// Tiderna ger också något att mäta för M-1 och M-2 (06).
/// </summary>
public static class Testarenden
{
    private const string Ahmed = "ahmed@exempel.se";
    private const string Sara = "sara.partner@exempel.se";
    private const string Jo = "jo@exempel.se";

    /// <summary>
    /// Ett steg i ett ärendes liv: hur många dagar före start, och vad som händer. En större decimal är
    /// tidigare under dagen, så 5 och 4.8 är dag 5 kl 07 och dag 5 kl 09 (UTC).
    /// </summary>
    private sealed record Steg(double DagarSedan, Action<Arende, DateTimeOffset> Gor);

    private sealed record Fall(
        string Kund, string Modell, string Serienummer, string Fel, bool Garanti, double AnmaldDagarSedan,
        Guid? Verkstad = null, Steg[]? Steg = null);

    public static IEnumerable<Arende> Skapa(DateTimeOffset nu, Func<string, Guid> konto)
    {
        Guid K(string epost) => konto(epost);

        // Den som gör verkstadens steg. Malmö har ingen tekniker i testdatan, så där gör koordinatorn det (A-1).
        Guid Tekniker(Guid verkstad) =>
            verkstad == Testdata.Goteborg ? K(Ahmed) : verkstad == Testdata.PartnerStockholm ? K(Sara) : K(Jo);

        Steg[] Hela(Guid verkstad, double mottagen, double felsokning, double offert, string felorsak, string atgard,
            int belopp, int dagar, bool garanti = false, (double Dagar, bool Godkann)? svar = null,
            double? klar = null, double? avslutad = null)
        {
            var t = Tekniker(verkstad);
            var steg = new List<Steg>
            {
                new(mottagen, (a, n) => a.MarkeraMottagen(t, n)),
                new(felsokning, (a, n) => a.UppdateraStatus(ArendeStatus.Felsokning, "Vi har börjat felsöka.", t, n)),
                new(offert, (a, n) => a.SkickaOffert(felorsak, atgard, belopp, dagar, garanti, t, n)),
            };
            if (svar is { } s)
            {
                steg.Add(new(s.Dagar, (a, n) => a.SvaraPaOffert(s.Godkann, a.KundId, n)));
            }
            if (klar is { } k && svar is { Godkann: true })
            {
                steg.Add(new(k, (a, n) => a.UppdateraStatus(ArendeStatus.KlarForRetur, "Reparerad och testad. Skickas tillbaka i dag.", t, n)));
            }
            if (avslutad is { } av)
            {
                steg.Add(new(av, (a, n) => a.UppdateraStatus(ArendeStatus.Avslutad, "Kameran är levererad till kunden.", t, n)));
            }
            return [.. steg];
        }

        Fall[] fall =
        [
            // Avslutade
            new("nora@exempel.se", "500C/M", "XX-000501", "Spegeln fastnar uppfälld efter exponering.", false, 46,
                Testdata.PartnerMalmo, Hela(Testdata.PartnerMalmo, 41, 40.8, 38, "Spegelns spärrfjäder är utsliten.", "Byta spärrfjädern och justera spegeln.",
                    2400, 4, svar: (37.5, true), klar: 33, avslutad: 30)),
            new("oskar@exempel.se", "X1D II 50C", "XX-000612", "Skärmen är svart, men kameran startar.", false, 40,
                Testdata.Goteborg, Hela(Testdata.Goteborg, 36, 35.9, 31, "Flatkabeln till skärmen har lossnat.", "Byta flatkabeln och testa skärmen.",
                    3200, 3, svar: (30.8, true), klar: 27, avslutad: 24)),
            // Klar för retur: en reparerad och en där offerten nekades
            new("elin@exempel.se", "907X 50C", "XX-000233", "Bilderna får ett magentastick i kanterna.", false, 31,
                Testdata.Goteborg, Hela(Testdata.Goteborg, 26, 25.8, 23, "Sensorns kalibrering är fel efter en uppdatering.", "Kalibrera om sensorn och uppdatera firmware.",
                    1800, 2, svar: (22.6, true), klar: 3)),
            new("kalle@exempel.se", "503CW", "XX-000088", "Filmmagasinet läcker ljus.", false, 27,
                Testdata.PartnerStockholm, Hela(Testdata.PartnerStockholm, 22, 21.5, 18, "Ljustätningarna i magasinet har torkat.", "Byta alla ljustätningar i magasinet.",
                    2900, 5, svar: (15, false))),
            // Under reparation
            new("oskar@exempel.se", "H6D-50c", "XX-000340", "Autofokus jagar och hittar inte skärpan.", false, 20,
                Testdata.Goteborg, Hela(Testdata.Goteborg, 16, 15.7, 12, "AF-motorn i huset är sliten.", "Byta AF-motorn och kalibrera fokus.",
                    5600, 6, svar: (11.4, true))),
            // Offert skickad och väntar på kunden: en har väntat länge, en är garanti
            new("kalle@exempel.se", "X2D 100C", "XX-000777", "Slutaren fastnar vid 1/4000 s.", false, 13,
                Testdata.Goteborg, Hela(Testdata.Goteborg, 10, 9.6, 6, "En slutarlamell är böjd.", "Byta slutarenheten och kalibrera.",
                    4500, 5)),
            new("nora@exempel.se", "H5D-40", "XX-000415", "Kameran stänger av sig efter några minuter.", true, 7,
                Testdata.PartnerStockholm, Hela(Testdata.PartnerStockholm, 4, 3.8, 2, "Batterikontakten glappar. Fabriksfel.", "Byta batterikontakten.",
                    0, 2, garanti: true)),
            // Felsökning
            new("elin@exempel.se", "X2D 100C", "XX-000801", "Sökaren flimrar i svagt ljus.", false, 8,
                Testdata.Goteborg, [new(5, (a, n) => a.MarkeraMottagen(K(Ahmed), n)),
                    new(4.8, (a, n) => a.UppdateraStatus(ArendeStatus.Felsokning, "Vi testar sökaren i olika ljus.", K(Ahmed), n))]),
            // Mottagen
            new("oskar@exempel.se", "501CM", "XX-000052", "Fokusskärmen har en repa mitt i bilden.", false, 6,
                Testdata.PartnerStockholm, [new(1.5, (a, n) => a.MarkeraMottagen(K(Sara), n))]),
            // Anmäld med verkstad: kunden skickar paketet
            new("nora@exempel.se", "X1D II 50C", "XX-000690", "Knappen för exponering reagerar inte alltid.", false, 3,
                Testdata.Goteborg),
            // Anmäld utan verkstad: ligger i koordinatorns inkorg
            new("elin@exempel.se", "907X 50C", "XX-000910", "Kameran blev blöt i regnet och startar inte.", false, 1.2),
            new("kalle@exempel.se", "X2D 100C", "XX-000955", "Bildstabiliseringen surrar högt.", true, 0.2),
        ];

        var lopnummer = new Dictionary<int, int>();
        foreach (var f in fall.OrderByDescending(f => f.AnmaldDagarSedan))
        {
            // Hela dagar bakåt från dagens datum, och decimalen blir klockslaget under arbetsdagen
            // (08–18 svensk tid), så att historiken inte får tider mitt i natten. Aldrig efter nu.
            DateTimeOffset Tid(double dagarSedan)
            {
                var dagar = Math.Ceiling(dagarSedan);
                var timmar = (dagar - dagarSedan) * 10;
                var t = new DateTimeOffset(nu.UtcDateTime.Date, TimeSpan.Zero).AddDays(-dagar).AddHours(7 + timmar);
                return t < nu ? t : nu.AddMinutes(-10);
            }
            var anmald = Tid(f.AnmaldDagarSedan);
            var idag = DateOnly.FromDateTime(anmald.UtcDateTime);
            var nr = lopnummer[idag.Year] = lopnummer.GetValueOrDefault(idag.Year) + 1;
            var a = Arende.Anmal(K(f.Kund), nr, f.Modell, f.Serienummer, f.Fel, f.Garanti,
                f.Garanti ? idag.AddMonths(-8) : null, anmald, idag);
            if (f.Verkstad is { } v)
            {
                a.ValjVerkstad(v);
            }
            foreach (var s in f.Steg ?? [])
            {
                s.Gor(a, Tid(s.DagarSedan));
            }
            yield return a;
        }
    }
}
