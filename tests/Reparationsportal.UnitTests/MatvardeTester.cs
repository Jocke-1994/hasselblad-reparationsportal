using Reparationsportal.Application.Matvarden;

namespace Reparationsportal.UnitTests;

/// <summary>Mätvärdena M-1 och M-2 i 06.</summary>
public class MatvardeTester
{
    // Måndag 7 december 2026 kl 09 svensk tid (08 UTC).
    private static readonly DateTimeOffset Mandag = new(2026, 12, 7, 8, 0, 0, TimeSpan.Zero);

    [Theory]
    [InlineData(0, 0)]   // samma dag
    [InlineData(2, 2)]   // måndag till onsdag
    [InlineData(4, 4)]   // måndag till fredag
    [InlineData(5, 4)]   // måndag till lördag: lördagen räknas inte
    [InlineData(7, 5)]   // måndag till måndag
    public void Arbetsdagar_raknar_bara_mandag_till_fredag(int kalenderdagar, int arbetsdagar)
    {
        Assert.Equal(arbetsdagar, MatvardeBerakning.Arbetsdagar(Mandag, Mandag.AddDays(kalenderdagar)));
    }

    [Fact]
    public void Arbetsdagar_raknas_pa_svenska_datum()
    {
        // 23:30 UTC på måndagen är redan tisdag i Sverige.
        var sentMandag = new DateTimeOffset(2026, 12, 7, 23, 30, 0, TimeSpan.Zero);
        Assert.Equal(1, MatvardeBerakning.Arbetsdagar(Mandag, sentMandag));
    }

    [Fact]
    public void M1_ar_medianen_och_ett_jamnt_antal_ger_medelvardet_av_de_tva_i_mitten()
    {
        var m1 = MatvardeBerakning.RaknaM1([
            new(Mandag, Mandag.AddDays(1)),   // 1
            new(Mandag, Mandag.AddDays(2)),   // 2
            new(Mandag, Mandag.AddDays(3)),   // 3
            new(Mandag, Mandag.AddDays(14)),  // 10, drar upp ett medelvärde men inte medianen
        ]);

        Assert.Equal((4, 2.5, 3), (m1.Antal, m1.MedianArbetsdagar, m1.MalArbetsdagar));
    }

    [Fact]
    public void M1_utan_arenden_har_ingen_median()
    {
        Assert.Null(MatvardeBerakning.RaknaM1([]).MedianArbetsdagar);
    }

    [Fact]
    public void M2_raknar_besvarade_och_obesvarade_som_ar_aldre_an_48_timmar()
    {
        var nu = Mandag.AddDays(10);
        var m2 = MatvardeBerakning.RaknaM2([
            new(Mandag, Mandag.AddHours(5)),            // inom tid
            new(Mandag, Mandag.AddHours(48)),           // precis inom tid
            new(Mandag, Mandag.AddHours(49)),           // för sent
            new(Mandag, null),                          // obesvarad i tio dagar: för sent
            new(nu.AddHours(-3), null),                 // obesvarad sedan 3 timmar: räknas inte än
        ], nu);

        Assert.Equal((4, 2, 0.5), (m2.Raknade, m2.InomTid, m2.Andel));
    }

    [Fact]
    public void M2_utan_offerter_har_ingen_andel()
    {
        Assert.Null(MatvardeBerakning.RaknaM2([], Mandag).Andel);
    }
}
