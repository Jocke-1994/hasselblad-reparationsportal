using Reparationsportal.Domain;
using Reparationsportal.Domain.Entiteter;

namespace Reparationsportal.UnitTests;

/// <summary>US-1.1: reglerna när ett ärende anmäls.</summary>
public class ArendeTester
{
    private static readonly Guid Kund = Guid.NewGuid();
    private static readonly DateTimeOffset Nu = new(2026, 12, 11, 9, 0, 0, TimeSpan.Zero);
    private static readonly DateOnly Idag = new(2026, 12, 11);

    private static Arende Anmal(bool garanti = false, DateOnly? inkopsdatum = null, int lopnummer = 42) =>
        Arende.Anmal(Kund, lopnummer, " X2D 100C ", "XX-000123", "Slutaren fastnar.", garanti, inkopsdatum, Nu, Idag);

    [Fact]
    public void Nytt_arende_ar_anmalt_utan_verkstad()
    {
        var a = Anmal();

        Assert.Equal(ArendeStatus.Anmald, a.Status);
        Assert.Null(a.VerkstadId); // koordinatorn väljer verkstad (svaret 2026-12-11)
        Assert.Null(a.AdressAttSkickaTill);
        Assert.Equal(Kund, a.KundId);
        Assert.Equal("X2D 100C", a.Modell); // mellanslag runt texten tas bort
    }

    [Fact]
    public void Arendenumret_har_ar_och_fyra_siffror()
    {
        Assert.Equal("R-2026-0042", Anmal(lopnummer: 42).Arendenummer);
    }

    [Fact]
    public void Anmalan_hamnar_forst_i_historiken()
    {
        var h = Assert.Single(Anmal().Historik);

        Assert.Equal(ArendeStatus.Anmald, h.Status);
        Assert.Equal(Kund, h.AndradAv);
        Assert.Equal(Nu, h.Tid);
    }

    [Fact]
    public void Garanti_utan_inkopsdatum_stoppas()
    {
        var fel = Assert.Throws<RegelFel>(() => Anmal(garanti: true));

        Assert.Equal(nameof(Arende.Inkopsdatum), fel.Falt);
    }

    [Fact]
    public void Inkopsdatum_i_framtiden_stoppas()
    {
        var fel = Assert.Throws<RegelFel>(() => Anmal(garanti: true, inkopsdatum: Idag.AddDays(1)));

        Assert.Equal(nameof(Arende.Inkopsdatum), fel.Falt);
    }

    [Fact]
    public void Garanti_med_inkopsdatum_idag_gar_igenom()
    {
        var a = Anmal(garanti: true, inkopsdatum: Idag);

        Assert.True(a.Garanti);
        Assert.Equal(Idag, a.Inkopsdatum);
    }

    [Fact]
    public void Utan_garanti_sparas_inget_inkopsdatum()
    {
        Assert.Null(Anmal(garanti: false, inkopsdatum: new DateOnly(2025, 1, 1)).Inkopsdatum);
    }
}
