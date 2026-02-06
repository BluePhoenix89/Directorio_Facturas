using Directorio.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace Directorio.Infrastructure.Data;

public class DirectorioDbContext : DbContext
{
    public DirectorioDbContext(DbContextOptions<DirectorioDbContext> options) : base(options)
    {
    }

    public DbSet<Persona> Personas => Set<Persona>();
    public DbSet<Factura> Facturas => Set<Factura>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Persona>(entity =>
        {
            entity.HasIndex(p => p.Identificacion).IsUnique();

            entity.Property(p => p.Nombre).IsRequired();
            entity.Property(p => p.ApellidoPaterno).IsRequired();
            entity.Property(p => p.Identificacion).IsRequired();

            entity.HasMany(p => p.Facturas)
                  .WithOne(f => f.Persona!)
                  .HasForeignKey(f => f.PersonaId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Factura>(entity =>
        {
            entity.Property(f => f.Monto).HasColumnType("decimal(18,2)");
        });
    }
}
