using Directorio.Domain.Models;
using Directorio.Domain.Repositories;
using Directorio.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Directorio.Infrastructure.Repositories;

public class PersonaRepository : IPersonaRepository
{
    private readonly DirectorioDbContext _db;

    public PersonaRepository(DirectorioDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<Persona>> FindAllAsync(CancellationToken ct = default)
    {
        return await _db.Personas
            .AsNoTracking()
            .OrderBy(p => p.Nombre)
            .ThenBy(p => p.ApellidoPaterno)
            .ToListAsync(ct);
    }

    public async Task<Persona?> FindByIdentificacionAsync(string identificacion, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(identificacion)) return null;

        var normalized = identificacion.Trim();

        return await _db.Personas
            .Include(p => p.Facturas)
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Identificacion == normalized, ct);
    }

    public async Task<Persona> AddAsync(Persona persona, CancellationToken ct = default)
    {
        _db.Personas.Add(persona);
        await _db.SaveChangesAsync(ct);
        return persona;
    }

    public async Task<bool> DeleteByIdentificacionAsync(string identificacion, CancellationToken ct = default)
    {
        var normalized = identificacion?.Trim();
        if (string.IsNullOrWhiteSpace(normalized)) return false;

        var persona = await _db.Personas.FirstOrDefaultAsync(p => p.Identificacion == normalized, ct);
        if (persona is null) return false;

        _db.Personas.Remove(persona);
        await _db.SaveChangesAsync(ct);

        return true;
    }
}
