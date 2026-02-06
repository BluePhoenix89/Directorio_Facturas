using Directorio.Api.Contracts;
using Directorio.Domain.Models;
using Directorio.Domain.Services;
using Microsoft.AspNetCore.Mvc;

namespace Directorio.Api.Controllers;

[ApiController]
[Route("api/facturas")]
public class FacturaRestServiceController : ControllerBase
{
    private readonly IVentasService _ventas;

    public FacturaRestServiceController(IVentasService ventas)
    {
        _ventas = ventas;
    }

    /// <summary>Lista facturas por identificación de persona.</summary>
    [HttpGet("{identificacionPersona}")]
    public async Task<ActionResult<IReadOnlyList<Factura>>> FindFacturasByPersona(string identificacionPersona, CancellationToken ct)
    {
        var facturas = await _ventas.FindFacturasByPersonaAsync(identificacionPersona, ct);
        return Ok(facturas);
    }

    /// <summary>Registra una factura para una persona existente.</summary>
    [HttpPost("{identificacionPersona}")]
    public async Task<ActionResult<Factura>> StoreFactura(string identificacionPersona, [FromBody] FacturaCreateRequest request, CancellationToken ct)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        try
        {
            var factura = new Factura
            {
                Fecha = request.Fecha,
                Monto = request.Monto
            };

            var created = await _ventas.StoreFacturaAsync(identificacionPersona, factura, ct);
            return Ok(created);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
