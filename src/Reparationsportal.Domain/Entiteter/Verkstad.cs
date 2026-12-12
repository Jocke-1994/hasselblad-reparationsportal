namespace Reparationsportal.Domain.Entiteter;

/// <summary>En verkstad som lagar kameror: Göteborg eller en servicepartner (A-8, A-9).</summary>
public class Verkstad
{
    public Guid Id { get; set; }
    public string Namn { get; set; } = string.Empty;
    public bool ArPartner { get; set; }

    /// <summary>Dit kunden skickar kameran. Visas i ärendet när koordinatorn valt verkstaden (svaret 2026-12-11, ny fråga 2).</summary>
    public string Adress { get; set; } = string.Empty;
}
