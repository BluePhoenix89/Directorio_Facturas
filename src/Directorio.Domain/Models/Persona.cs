using System.ComponentModel.DataAnnotations;

namespace Directorio.Domain.Models;

public class Persona
{
    public int Id { get; set; }

    [Required, MaxLength(80)]
    public string Nombre { get; set; } = string.Empty;

    [Required, MaxLength(80)]
    public string ApellidoPaterno { get; set; } = string.Empty;

    [MaxLength(80)]
    public string? ApellidoMaterno { get; set; }

    [Required, MaxLength(30)]
    public string Identificacion { get; set; } = string.Empty;

    public List<Factura> Facturas { get; set; } = new();
}
