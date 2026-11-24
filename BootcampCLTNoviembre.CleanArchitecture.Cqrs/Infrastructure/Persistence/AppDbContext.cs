using BootcampCLTNoviembre.CleanArchitecture.Cqrs.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BootcampCLTNoviembre.CleanArchitecture.Cqrs.Infrastructure.Persistence;

/// <summary>
/// Contexto de Entity Framework Core para la tabla products en PostgreSQL.
/// </summary>
public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    /// <summary>Conjunto de productos en la base de datos.</summary>
    public DbSet<Product> Products => Set<Product>();

    /// <summary>Configura nombres de tabla, columnas, valores por defecto e índices.</summary>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>(entity =>
        {
            // Tabla "products" en el esquema "public"
            entity.ToTable("products", "public");

            // Clave primaria autoincremental en PostgreSQL
            entity.HasKey(p => p.Id).HasName("pk_products");
            entity.Property(p => p.Id)
                .HasColumnName("id")
                .ValueGeneratedOnAdd();

            // Nombre obligatorio hasta 150 caracteres
            entity.Property(p => p.Name)
                .HasColumnName("name")
                .HasMaxLength(150)
                .IsRequired();

            // Descripción opcional hasta 500 caracteres
            entity.Property(p => p.Description)
                .HasColumnName("description")
                .HasMaxLength(500);

            // Precio numeric(18,2)
            entity.Property(p => p.Price)
                .HasColumnName("price")
                .HasColumnType("numeric(18,2)")
                .IsRequired();

            // Stock entero con default 0 en BD
            entity.Property(p => p.Stock)
                .HasColumnName("stock")
                .HasDefaultValue(0)
                .IsRequired();

            // Fecha de creación TIMESTAMPTZ con default now() en BD
            entity.Property(p => p.CreatedAt)
                .HasColumnName("created_at")
                .HasDefaultValueSql("now()")
                .ValueGeneratedOnAdd()
                .IsRequired();

            // Fecha de última modificación TIMESTAMPTZ nullable
            entity.Property(p => p.UpdatedAt)
                .HasColumnName("updated_at");

            // Índice único sobre Name (la unicidad en minúsculas ya existe en BD como ux_products_name_lower)
            entity.HasIndex(p => p.Name)
                .IsUnique()
                .HasDatabaseName("ux_products_name_lower");
        });
    }
}