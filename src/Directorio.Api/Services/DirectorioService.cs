using Directorio.Domain.Models;
using Directorio.Domain.Repositories;
using Directorio.Domain.Services;
using Microsoft.Extensions.Logging;

namespace Directorio.Api.Services;

public class DirectorioService : IDirectorioService
{
    private readonly IPersonaRepository _personaRepository;
    private readonly ILogger<DirectorioService> _logger;

    public DirectorioService(IPersonaRepository personaRepository, ILogger<DirectorioService> logger)
    {
        _personaRepository = personaRepository;
        _logger = logger;
    }

    public Task<IReadOnlyList<Persona>> FindPersonasAsync(CancellationToken ct = default)
        => _personaRepository.FindAllAsync(ct);

    public Task<Persona?> FindPersonaByIdentificacionAsync(string identificacion, CancellationToken ct = default)
        => _personaRepository.FindByIdentificacionAsync(identificacion, ct);

    public async Task<Persona> StorePersonaAsync(Persona persona, CancellationToken ct = default)
    {
        // Normalización ligera para evitar duplicados por espacios
        persona.Identificacion = persona.Identificacion.Trim();

        var existing = await _personaRepository.FindByIdentificacionAsync(persona.Identificacion, ct);
        if (existing is not null)
        {
            _logger.LogInformation("Intento de alta duplicada para identificación {Identificacion}", persona.Identificacion);
            throw new InvalidOperationException("Ya existe una persona con esa identificación.");
        }

        var created = await _personaRepository.AddAsync(persona, ct);
        _logger.LogInformation("Persona creada. Id={Id} Identificación={Identificacion}", created.Id, created.Identificacion);

        return created;
    }

    public async Task<bool> DeletePersonaByIdentificacionAsync(string identificacion, CancellationToken ct = default)
    {
        var ok = await _personaRepository.DeleteByIdentificacionAsync(identificacion, ct);
        _logger.LogInformation("Borrado de persona por identificación {Identificacion}. Resultado={Ok}", identificacion, ok);
        return ok;
    }
}
