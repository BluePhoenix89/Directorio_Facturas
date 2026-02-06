using Directorio.Domain.Models;

namespace Directorio.Domain.Services;

public interface IDirectorioService
{
    Task<IReadOnlyList<Persona>> FindPersonasAsync(CancellationToken ct = default);
    Task<Persona?> FindPersonaByIdentificacionAsync(string identificacion, CancellationToken ct = default);
    Task<Persona> StorePersonaAsync(Persona persona, CancellationToken ct = default);
    Task<bool> DeletePersonaByIdentificacionAsync(string identificacion, CancellationToken ct = default);
}
