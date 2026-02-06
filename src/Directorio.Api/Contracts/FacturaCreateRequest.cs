using System.ComponentModel.DataAnnotations;

namespace Directorio.Api.Contracts;

public class FacturaCreateRequest
{
    [Required]
    public DateTime Fecha { get; set; }

    [Required, Range(0.01, double.MaxValue)]
    public decimal Monto { get; set; }
}
