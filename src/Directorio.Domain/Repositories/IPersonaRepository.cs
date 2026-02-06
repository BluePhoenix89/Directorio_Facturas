using Directorio.Domain.Models;

namespace Directorio.Domain.Repositories;

public interface IPersonaRepository
{
    Task<IReadOnlyList<Persona>> FindAllAsync(CancellationToken ct = default);
    Task<Persona?> FindByIdentificacionAsync(string identificacion, CancellationToken ct = default);
    Task<Persona> AddAsync(Persona persona, CancellationToken ct = default);
    Task<bool> DeleteByIdentificacionAsync(string identificacion, CancellationToken ct = default);
}
