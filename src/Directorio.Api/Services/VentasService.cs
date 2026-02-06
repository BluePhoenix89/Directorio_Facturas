using Directorio.Domain.Models;
using Directorio.Domain.Repositories;
using Directorio.Domain.Services;
using Microsoft.Extensions.Logging;

namespace Directorio.Api.Services;

public class VentasService : IVentasService
{
    private readonly IFacturaRepository _facturaRepository;
    private readonly ILogger<VentasService> _logger;

    public VentasService(IFacturaRepository facturaRepository, ILogger<VentasService> logger)
    {
        _facturaRepository = facturaRepository;
        _logger = logger;
    }

    public Task<IReadOnlyList<Factura>> FindFacturasByPersonaAsync(string identificacion, CancellationToken ct = default)
        => _facturaRepository.FindByPersonaIdentificacionAsync(identificacion, ct);

    public async Task<Factura> StoreFacturaAsync(string identificacion, Factura factura, CancellationToken ct = default)
    {
        var created = await _facturaRepository.AddAsync(identificacion, factura, ct);
        _logger.LogInformation("Factura creada. PersonaIdentificación={Identificacion} FacturaId={FacturaId}", identificacion, created.Id);
        return created;
    }
}
