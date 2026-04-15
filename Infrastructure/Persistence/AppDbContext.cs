using Inventario.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Inventario.Infrastructure.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options)
    : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.Entity<Product>(e =>
        {
            e.HasKey(p => p.Id);
            e.Property(p => p.Name).IsRequired().HasMaxLength(200);
            e.Property(p => p.SKU).IsRequired().HasMaxLength(50);
            e.Property(p => p.Category).IsRequired().HasMaxLength(100);
            e.Property(p => p.Price).HasColumnType("decimal(18,2)");

            // Índices para búsquedas rápidas
            e.HasIndex(p => p.SKU);
            e.HasIndex(p => p.IsDeleted);

            // 🔑 Global Query Filter: todos los queries excluyen
            // productos borrados automáticamente, sin escribir
            // .Where(p => !p.IsDeleted) en cada consulta
            e.HasQueryFilter(p => !p.IsDeleted);
        });

        builder.Entity<AuditLog>(e =>
        {
            e.HasKey(a => a.Id);
            e.Property(a => a.EntityName).IsRequired().HasMaxLength(100);
            e.Property(a => a.Action).IsRequired().HasMaxLength(50);
            e.Property(a => a.PerformedBy).IsRequired().HasMaxLength(200);

            e.HasIndex(a => a.EntityId);
            e.HasIndex(a => a.PerformedAt);
        });
    }
}