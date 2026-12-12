using System.ComponentModel.DataAnnotations;

namespace Reparationsportal.Api.Dtos;

public class LoggaInDto
{
    [Required(ErrorMessage = "Ange e-post."), EmailAddress(ErrorMessage = "Ange en giltig e-post.")]
    public string Epost { get; init; } = string.Empty;

    [Required(ErrorMessage = "Ange lösenord.")]
    public string Losenord { get; init; } = string.Empty;
}

/// <summary>US-4.2: nytt kundkonto. Det finns inget fält för roll: alla nya konton blir Kund.</summary>
public class SkapaKontoDto
{
    [Required(ErrorMessage = "Skriv ditt namn."), StringLength(100, ErrorMessage = "Namnet får vara högst 100 tecken.")]
    public string Namn { get; init; } = string.Empty;

    [Required(ErrorMessage = "Ange e-post."), EmailAddress(ErrorMessage = "Ange en giltig e-post."),
     StringLength(256, ErrorMessage = "E-posten får vara högst 256 tecken.")]
    public string Epost { get; init; } = string.Empty;

    [Required(ErrorMessage = "Välj ett lösenord."), StringLength(128, MinimumLength = 12, ErrorMessage = "Lösenordet måste ha minst 12 tecken.")]
    public string Losenord { get; init; } = string.Empty;
}

public record InloggningDto(string Token, DateTimeOffset GiltigTill, string Namn, string Roll);

public record AnvandareDto(string Namn, string Roll);
