using BootcampCLTNoviembreLucasMiranda7088006.Application.Abstractions.Messaging;
using BootcampCLTNoviembreLucasMiranda7088006.Domain.Products;
using Microsoft.EntityFrameworkCore;

namespace BootcampCLTNoviembreLucasMiranda7088006.Infrastructure.Persistence;
/// <summary>
/// Es la clase de EntityFrameworkCore que representa la sesión
/// con la base de datos PostgreSQL y también implementa IUnitOfWork
/// para confirmar cambios en una sola transacción
/// Clase sellada (no heredable) que hereda de DbContext e implementa IUnitOfWork(Unidad de trabajo).
/// Recibe las opciones de conexion vía constructor primario
/// </summary>
/// <param name="options"></param>
public sealed class AppDbContext(DbContextOptions<AppDbContext> options)
    : DbContext(options), IUnitOfWork
{
    //Expone la colección de entidades Product mapeada a la tabla de BD
    //Usa Set<Product>() para obtener o inicializar el DbSet.
    public DbSet<Product> Products => Set<Product>();
    //Se ejecuta al construir el modelo de EF Core en memoria
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        //Busca y aplica automaticamente todas las clases
        //IEntityTypeConfiguration<> (como ProductConfiguration) del assembly
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}