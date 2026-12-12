using Reparationsportal.Domain;
using Reparationsportal.Domain.Entiteter;

namespace Reparationsportal.UnitTests;

/// <summary>US-1.4: kunden svarar på offerten (UC-4).</summary>
public class OffertSvarTester
{
    private static readonly Guid Kund = Guid.NewGuid();
    private static readonly Guid Tekniker = Guid.NewGuid();
    private static readonly DateTimeOffset Nu = new(2026, 12, 12, 9, 0, 0, TimeSpan.Zero);

    /// <summary>Ett ärende med en skickad offert på 4 500 kr, framtaget med de riktiga stegen.</summary>
    private static Arende MedOffert()
    {
        var a = Arende.Anmal(Kund, 21, "X2D 100C", "XX-000123", "Slutaren fastnar.", false, null, Nu.AddDays(-6), new DateOnly(2026, 12, 6));
        a.ValjVerkstad(Guid.NewGuid());
        a.MarkeraMottagen(Tekniker, Nu.AddDays(-4));
        a.UppdateraStatus(ArendeStatus.Felsokning, null, Tekniker, Nu.AddDays(-3));
        a.SkickaOffert("Böjd lamell.", "Byta slutaren.", 4500, 5, false, Tekniker, Nu.AddDays(-1));
        return a;
    }

    [Fact]
    public void Godkand_offert_ger_Under_reparation_och_svaret_sparas_med_tid()
    {
        var a = MedOffert();

        a.SvaraPaOffert(godkann: true, Kund, Nu);

        Assert.Equal(ArendeStatus.UnderReparation, a.Status);
        Assert.Equal(OffertSvar.Godkand, a.Offert!.Svar);
        Assert.Equal(Nu, a.Offert.Besvarad);
        Assert.Equal(Kund, a.Historik[^1].AndradAv);
        Assert.Equal(4500, a.Offert.BeloppKr); // beloppet är orört
    }

    [Fact]
    public void Nekad_offert_ger_Klar_for_retur()
    {
        var a = MedOffert();

        a.SvaraPaOffert(godkann: false, Kund, Nu);

        Assert.Equal(ArendeStatus.KlarForRetur, a.Status);
        Assert.Equal(OffertSvar.Nekad, a.Offert!.Svar);
        Assert.Contains("oreparerad", a.Historik[^1].Kommentar);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Besvarad_offert_gar_inte_att_svara_pa_igen(bool forstaSvaret)
    {
        var a = MedOffert();
        a.SvaraPaOffert(forstaSvaret, Kund, Nu);
        var rader = a.Historik.Count;

        var fel = Assert.Throws<StatusFel>(() => a.SvaraPaOffert(!forstaSvaret, Kund, Nu.AddMinutes(5)));

        Assert.Contains(forstaSvaret ? "redan godkänd" : "redan nekad", fel.Message);
        Assert.Equal(forstaSvaret ? OffertSvar.Godkand : OffertSvar.Nekad, a.Offert!.Svar);
        Assert.Equal(Nu, a.Offert.Besvarad);
        Assert.Equal(rader, a.Historik.Count);
    }

    [Fact]
    public void Utan_offert_finns_inget_att_svara_pa()
    {
        var a = Arende.Anmal(Kund, 22, "907X 50C", "XX-000150", "Suddig sökare.", false, null, Nu, new DateOnly(2026, 12, 12));

        Assert.Throws<StatusFel>(() => a.SvaraPaOffert(true, Kund, Nu));
        Assert.Equal(ArendeStatus.Anmald, a.Status);
    }

    [Fact]
    public void Efter_godkannande_ar_nasta_steg_Klar_for_retur()
    {
        var a = MedOffert();

        a.SvaraPaOffert(true, Kund, Nu);

        Assert.Equal([ArendeStatus.KlarForRetur], a.NastaSteg);
    }
}
