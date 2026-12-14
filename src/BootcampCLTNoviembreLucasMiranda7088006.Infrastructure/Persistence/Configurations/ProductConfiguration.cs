using BootcampCLTNoviembreLucasMiranda7088006.Domain.Products;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BootcampCLTNoviembreLucasMiranda7088006.Infrastructure.Persistence.Configurations;
/// <summary>
/// ProductConfiguration define como Entity Framework Core mapea la entidad Product
/// hacia la tabla public.products en PostgreSQL, incluyendo claves, tipos de columna, valores por defecto
/// y restricciones.
/// Configura la entidad Product para la base de datos usando Fluent API
/// </summary>
internal sealed class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        //Mapea la entidad a la tabla "products" dentro del esquema "public"
        builder.ToTable("products", "public");
        //Define la clave primaria "id" con nombre explícito y autoincremental
        builder.HasKey(p => p.Id).HasName("pk_products");
        builder.Property(p => p.Id)
            .HasColumnName("id")
            .ValueGeneratedOnAdd();
        //Columna "name": obligatorio y con longitud máxima de Product.NameMaxLength caracteres
        builder.Property(p => p.Name)
            .HasColumnName("name")
            .HasMaxLength(Product.NameMaxLength)
            .IsRequired();
        //Columna "description": opcional, con longitud máxima de DescriptionMaxLength
        builder.Property(p => p.Description)
            .HasColumnName("description")
            .HasMaxLength(Product.DescriptionMaxLength);
        //Columna "price": obligatorio, tipo numérico con 18 dígitos y 2 decimales en PostgreSQL y obligatorio
        builder.Property(p => p.Price)
            .HasColumnName("price")
            .HasColumnType("numeric(18,2)")
            .IsRequired();
        //Columna "stock": obligatorio, valor por defecto 0 en base de datos
        builder.Property(p => p.Stock)
            .HasColumnName("stock")
            .HasDefaultValue(0)
            .IsRequired();
        //Columna "created_at": obligatorio, valor por defecto la fecha y hora actual en UTC en base de datos
        builder.Property(p => p.CreatedAt)
            .HasColumnName("created_at")
            .HasDefaultValueSql("now()")
            .ValueGeneratedOnAdd()
            .IsRequired();
        //Columna "updated_at": opcional, valor por defecto null en base de datos
        builder.Property(p => p.UpdatedAt)
            .HasColumnName("updated_at");
        //Crea un indice único sobre Name con nombre ux_products_name_lower.
        builder.HasIndex(p => p.Name)
            .IsUnique()
            .HasDatabaseName("ux_products_name_lower");
    }
}