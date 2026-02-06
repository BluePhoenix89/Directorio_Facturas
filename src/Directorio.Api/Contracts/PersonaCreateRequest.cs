using System.ComponentModel.DataAnnotations;

namespace Directorio.Api.Contracts;

public class PersonaCreateRequest
{
    [Required, MaxLength(80)]
    public string Nombre { get; set; } = string.Empty;

    [Required, MaxLength(80)]
    public string ApellidoPaterno { get; set; } = string.Empty;

    [MaxLength(80)]
    public string? ApellidoMaterno { get; set; }

    [Required, MaxLength(30)]
    public string Identificacion { get; set; } = string.Empty;
}
