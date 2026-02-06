using Directorio.Domain.Models;
using Directorio.Domain.Repositories;
using Directorio.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Directorio.Infrastructure.Repositories;

public class FacturaRepository : IFacturaRepository
{
    private readonly DirectorioDbContext _db;

    public FacturaRepository(DirectorioDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<Factura>> FindByPersonaIdentificacionAsync(string identificacion, CancellationToken ct = default)
    {
        var normalized = identificacion?.Trim();
        if (string.IsNullOrWhiteSpace(normalized)) return Array.Empty<Factura>();

        return await _db.Facturas
            .AsNoTracking()
            .Include(f => f.Persona)
            .Where(f => f.Persona!.Identificacion == normalized)
            .OrderByDescending(f => f.Fecha)
            .ToListAsync(ct);
    }

    public async Task<Factura> AddAsync(string identificacion, Factura factura, CancellationToken ct = default)
    {
        var normalized = identificacion?.Trim();
        if (string.IsNullOrWhiteSpace(normalized))
            throw new ArgumentException("La identificación de la persona es obligatoria.", nameof(identificacion));

        var persona = await _db.Personas.FirstOrDefaultAsync(p => p.Identificacion == normalized, ct);
        if (persona is null)
            throw new InvalidOperationException("No existe una persona con la identificación indicada.");

        factura.PersonaId = persona.Id;

        _db.Facturas.Add(factura);
        await _db.SaveChangesAsync(ct);

        return factura;
    }
}
