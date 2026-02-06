using Directorio.Api.Contracts;
using Directorio.Domain.Models;
using Directorio.Domain.Services;
using Microsoft.AspNetCore.Mvc;

namespace Directorio.Api.Controllers;

[ApiController]
[Route("api/personas")]
public class DirectorioRestServiceController : ControllerBase
{
    private readonly IDirectorioService _directorio;

    public DirectorioRestServiceController(IDirectorioService directorio)
    {
        _directorio = directorio;
    }

    /// <summary>Lista todas las personas.</summary>
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<Persona>>> FindPersonas(CancellationToken ct)
    {
        var personas = await _directorio.FindPersonasAsync(ct);
        return Ok(personas);
    }

    /// <summary>Busca una persona por identificación.</summary>
    [HttpGet("{identificacion}")]
    public async Task<ActionResult<Persona>> FindPersonaByIdentificacion(string identificacion, CancellationToken ct)
    {
        var persona = await _directorio.FindPersonaByIdentificacionAsync(identificacion, ct);
        return persona is null ? NotFound() : Ok(persona);
    }

    /// <summary>Registra una persona.</summary>
    [HttpPost]
    public async Task<ActionResult<Persona>> StorePersona([FromBody] PersonaCreateRequest request, CancellationToken ct)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        var persona = new Persona
        {
            Nombre = request.Nombre.Trim(),
            ApellidoPaterno = request.ApellidoPaterno.Trim(),
            ApellidoMaterno = string.IsNullOrWhiteSpace(request.ApellidoMaterno) ? null : request.ApellidoMaterno.Trim(),
            Identificacion = request.Identificacion.Trim()
        };

        try
        {
            var created = await _directorio.StorePersonaAsync(persona, ct);
            return CreatedAtAction(nameof(FindPersonaByIdentificacion), new { identificacion = created.Identificacion }, created);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    /// <summary>Borra una persona (incluye su facturación).</summary>
    [HttpDelete("{identificacion}")]
    public async Task<IActionResult> DeletePersonaByIdentificacion(string identificacion, CancellationToken ct)
    {
        var ok = await _directorio.DeletePersonaByIdentificacionAsync(identificacion, ct);
        return ok ? NoContent() : NotFound();
    }
}
