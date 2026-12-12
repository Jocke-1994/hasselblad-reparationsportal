using Reparationsportal.Domain;
using Reparationsportal.Domain.Entiteter;

namespace Reparationsportal.UnitTests;

/// <summary>US-3.3: reglerna för offerten (UC-3).</summary>
public class OffertTester
{
    private static readonly Guid Tekniker = Guid.NewGuid();
    private static readonly DateTimeOffset Nu = new(2026, 12, 12, 9, 0, 0, TimeSpan.Zero);

    /// <summary>Ett ärende i Felsökning, framtaget med de riktiga stegen.</summary>
    private static Arende IFelsokning()
    {
        var a = Arende.Anmal(Guid.NewGuid(), 11, "X2D 100C", "XX-000123", "Slutaren fastnar.", true, new DateOnly(2025, 3, 1),
            Nu.AddDays(-5), new DateOnly(2026, 12, 7));
        a.ValjVerkstad(Guid.NewGuid());
        a.MarkeraMottagen(Tekniker, Nu.AddDays(-3));
        a.UppdateraStatus(ArendeStatus.Felsokning, null, Tekniker, Nu.AddDays(-2));
        return a;
    }

    private static void Skicka(Arende a, int? belopp = 4500, int? dagar = 5, bool garanti = false,
        string? felorsak = "Slutarlamellen är böjd.", string? atgard = "Byta slutarenheten.") =>
        a.SkickaOffert(felorsak, atgard, belopp, dagar, garanti, Tekniker, Nu);

    [Fact]
    public void Offert_ger_status_Offert_skickad_och_sparar_beloppet()
    {
        var a = IFelsokning();

        Skicka(a);

        Assert.Equal(ArendeStatus.OffertSkickad, a.Status);
        Assert.Equal(4500, a.Offert!.BeloppKr);
        Assert.Equal(5, a.Offert.BeraknadeDagar);
        Assert.Equal(OffertSvar.Obesvarad, a.Offert.Svar);
        Assert.Equal(Nu, a.Offert.Skickad);
        Assert.Equal("Slutarlamellen är böjd.", a.Felorsak);
        Assert.Equal(ArendeStatus.OffertSkickad, a.Historik[^1].Status);
    }

    [Fact]
    public void Garanti_ger_0_kr_aven_om_ett_belopp_ar_ifyllt()
    {
        var a = IFelsokning();

        Skicka(a, belopp: 4500, garanti: true);

        Assert.Equal(0, a.Offert!.BeloppKr);
        Assert.True(a.Offert.Garanti);
        Assert.Equal(ArendeStatus.OffertSkickad, a.Status); // kunden svarar ändå
    }

    [Fact]
    public void Noll_kronor_utan_garanti_gar_for_retur_av_det_som_inte_gar_att_laga()
    {
        var a = IFelsokning();

        Skicka(a, belopp: 0, felorsak: "Sensorn är spräckt och går inte att få tag på.", atgard: "Skicka tillbaka oreparerad.");

        Assert.Equal(0, a.Offert!.BeloppKr);
        Assert.False(a.Offert.Garanti);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(null)]
    [InlineData(Arende.MaxBeloppKr + 1)]
    public void Negativt_tomt_eller_orimligt_belopp_sparas_inte(int? belopp)
    {
        var a = IFelsokning();

        var fel = Assert.Throws<RegelFel>(() => Skicka(a, belopp: belopp));

        Assert.Equal("BeloppKr", fel.Falt);
        Assert.Null(a.Offert);
        Assert.Equal(ArendeStatus.Felsokning, a.Status);
    }

    [Theory]
    [InlineData(null, "Byta slutare.", 5, "Felorsak")]
    [InlineData("Böjd lamell.", "  ", 5, "Atgard")]
    [InlineData("Böjd lamell.", "Byta slutare.", 0, "BeraknadeDagar")]
    [InlineData("Böjd lamell.", "Byta slutare.", null, "BeraknadeDagar")]
    public void Falt_som_saknas_ger_fel_vid_faltet(string? felorsak, string? atgard, int? dagar, string falt)
    {
        var a = IFelsokning();

        var fel = Assert.Throws<RegelFel>(() => Skicka(a, felorsak: felorsak, atgard: atgard, dagar: dagar));

        Assert.Equal(falt, fel.Falt);
        Assert.Null(a.Offert);
    }

    [Fact]
    public void En_andra_offert_nekas_och_den_forsta_ar_kvar()
    {
        var a = IFelsokning();
        Skicka(a, belopp: 4500);

        var fel = Assert.Throws<StatusFel>(() => Skicka(a, belopp: 100));

        Assert.Contains("redan skickad", fel.Message);
        Assert.Equal(4500, a.Offert!.BeloppKr);
    }

    [Fact]
    public void Offert_gar_bara_fran_Felsokning()
    {
        var a = Arende.Anmal(Guid.NewGuid(), 12, "907X 50C", "XX-000150", "Suddig sökare.", false, null, Nu, new DateOnly(2026, 12, 12));
        a.ValjVerkstad(Guid.NewGuid());
        a.MarkeraMottagen(Tekniker, Nu);

        Assert.Throws<StatusFel>(() => Skicka(a));
        Assert.Null(a.Offert);
    }
}
