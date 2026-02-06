using Directorio.Domain.Models;

namespace Directorio.Domain.Services;

public interface IVentasService
{
    Task<IReadOnlyList<Factura>> FindFacturasByPersonaAsync(string identificacion, CancellationToken ct = default);
    Task<Factura> StoreFacturaAsync(string identificacion, Factura factura, CancellationToken ct = default);
}
