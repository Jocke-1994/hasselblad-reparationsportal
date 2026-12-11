using System.ComponentModel.DataAnnotations;

namespace Reparationsportal.Api.Dtos;

public class LoggaInDto
{
    [Required(ErrorMessage = "Ange e-post."), EmailAddress(ErrorMessage = "Ange en giltig e-post.")]
    public string Epost { get; init; } = string.Empty;

    [Required(ErrorMessage = "Ange lösenord.")]
    public string Losenord { get; init; } = string.Empty;
}

public record InloggningDto(string Token, DateTimeOffset GiltigTill, string Namn, string Roll);

public record AnvandareDto(string Namn, string Roll);
