using Directorio.Domain.Models;

namespace Directorio.Domain.Repositories;

public interface IFacturaRepository
{
    Task<IReadOnlyList<Factura>> FindByPersonaIdentificacionAsync(string identificacion, CancellationToken ct = default);
    Task<Factura> AddAsync(string identificacion, Factura factura, CancellationToken ct = default);
}
