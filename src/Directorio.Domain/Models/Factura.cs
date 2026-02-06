using System.ComponentModel.DataAnnotations;

namespace Directorio.Domain.Models;

public class Factura
{
    public int Id { get; set; }

    [Required]
    public DateTime Fecha { get; set; }

    [Required, Range(0.01, double.MaxValue)]
    public decimal Monto { get; set; }

    // Relación con Persona
    public int PersonaId { get; set; }
    public Persona? Persona { get; set; }
}
