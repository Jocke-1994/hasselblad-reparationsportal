using Reparationsportal.Domain;
using Reparationsportal.Domain.Entiteter;

namespace Reparationsportal.UnitTests;

/// <summary>US-3.2: stegen teknikern får ta (UC-6 och statusdiagrammet i 03).</summary>
public class StatusTester
{
    private static readonly Guid Tekniker = Guid.NewGuid();
    private static readonly DateTimeOffset Nu = new(2026, 12, 12, 9, 0, 0, TimeSpan.Zero);

    /// <summary>
    /// Ett ärende med en viss status. Offert och kundens svar (US-3.3, US-1.4) är inte byggda,
    /// så statusar efter Felsökning sätts med reflektion tills de finns.
    /// </summary>
    private static Arende MedStatus(ArendeStatus status)
    {
        var a = Arende.Anmal(Guid.NewGuid(), 9, "X2D 100C", "XX-000123", "Slutaren fastnar.", false, null, Nu.AddDays(-5), new DateOnly(2026, 12, 7));
        a.ValjVerkstad(Guid.NewGuid());
        if (status == ArendeStatus.Anmald) return a;
        a.MarkeraMottagen(Tekniker, Nu.AddDays(-3));
        if (status != ArendeStatus.Mottagen)
        {
            typeof(Arende).GetProperty(nameof(Arende.Status))!.SetValue(a, status);
        }
        return a;
    }

    [Fact]
    public void Mottagen_till_Felsokning_sparas_med_kommentar_i_historiken()
    {
        var a = MedStatus(ArendeStatus.Mottagen);

        a.UppdateraStatus(ArendeStatus.Felsokning, "  Vi tittar på slutaren. ", Tekniker, Nu);

        Assert.Equal(ArendeStatus.Felsokning, a.Status);
        var rad = a.Historik[^1];
        Assert.Equal(ArendeStatus.Felsokning, rad.Status);
        Assert.Equal("Vi tittar på slutaren.", rad.Kommentar);
        Assert.Equal(Tekniker, rad.AndradAv);
    }

    [Fact]
    public void Under_reparation_till_Klar_for_retur_gar()
    {
        var a = MedStatus(ArendeStatus.UnderReparation);

        a.UppdateraStatus(ArendeStatus.KlarForRetur, "Ny slutare monterad.", Tekniker, Nu);

        Assert.Equal(ArendeStatus.KlarForRetur, a.Status);
    }

    [Fact]
    public void Kommentaren_ar_frivillig()
    {
        var a = MedStatus(ArendeStatus.KlarForRetur);

        a.UppdateraStatus(ArendeStatus.Avslutad, null, Tekniker, Nu);

        Assert.Equal(string.Empty, a.Historik[^1].Kommentar);
    }

    [Fact]
    public void Felsokning_till_Avslutad_nekas_och_sager_vad_som_ar_nasta_steg()
    {
        var a = MedStatus(ArendeStatus.Felsokning);
        var rader = a.Historik.Count;

        var fel = Assert.Throws<StatusFel>(() => a.UppdateraStatus(ArendeStatus.Avslutad, null, Tekniker, Nu));

        Assert.Contains("skriva offerten", fel.Message);
        Assert.Equal(ArendeStatus.Felsokning, a.Status);
        Assert.Equal(rader, a.Historik.Count);
    }

    [Fact]
    public void Offert_skickad_till_Under_reparation_nekas_bara_kunden_kan_godkanna()
    {
        var a = MedStatus(ArendeStatus.OffertSkickad);

        var fel = Assert.Throws<StatusFel>(() => a.UppdateraStatus(ArendeStatus.UnderReparation, null, Tekniker, Nu));

        Assert.Contains("Bara kunden", fel.Message);
    }

    [Fact]
    public void Ett_steg_at_gangen_och_inte_bakat()
    {
        var a = MedStatus(ArendeStatus.UnderReparation);

        var hopp = Assert.Throws<StatusFel>(() => a.UppdateraStatus(ArendeStatus.Avslutad, null, Tekniker, Nu));
        Assert.Throws<StatusFel>(() => a.UppdateraStatus(ArendeStatus.Felsokning, null, Tekniker, Nu));

        Assert.Equal("Avslutad går inte från Under reparation. Tillåtet: Klar för retur.", hopp.Message);
    }

    [Theory]
    [InlineData(ArendeStatus.Anmald, new ArendeStatus[0])]
    [InlineData(ArendeStatus.Mottagen, new[] { ArendeStatus.Felsokning })]
    [InlineData(ArendeStatus.Felsokning, new ArendeStatus[0])]
    [InlineData(ArendeStatus.OffertSkickad, new ArendeStatus[0])]
    [InlineData(ArendeStatus.UnderReparation, new[] { ArendeStatus.KlarForRetur })]
    [InlineData(ArendeStatus.KlarForRetur, new[] { ArendeStatus.Avslutad })]
    [InlineData(ArendeStatus.Avslutad, new ArendeStatus[0])]
    public void Nasta_steg_foljer_statusdiagrammet(ArendeStatus nu, ArendeStatus[] vantat)
    {
        Assert.Equal(vantat, MedStatus(nu).NastaSteg);
    }

    [Fact]
    public void For_lang_kommentar_nekas()
    {
        var a = MedStatus(ArendeStatus.Mottagen);

        var fel = Assert.Throws<RegelFel>(() =>
            a.UppdateraStatus(ArendeStatus.Felsokning, new string('x', Arende.MaxKommentar + 1), Tekniker, Nu));

        Assert.Equal("Kommentar", fel.Falt);
        Assert.Equal(ArendeStatus.Mottagen, a.Status);
    }
}
