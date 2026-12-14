using BootcampCLTNoviembreLucasMiranda7088006.Domain;
using BootcampCLTNoviembreLucasMiranda7088006.Domain.Products;
using Microsoft.EntityFrameworkCore;

namespace BootcampCLTNoviembreLucasMiranda7088006.Infrastructure.Persistence;
/// <summary>
/// Implementación interna del repositorio usando AppDbContext
/// </summary>
/// <param name="dbContext"></param>
internal sealed class ProductRepository(AppDbContext dbContext) : IProductRepository
{
    //Busca un producto por Id rastreandolo para poder actualizarlo o borrarlo
    public async Task<Product?> GetByIdAsync(int id, CancellationToken ct = default) =>
        await dbContext.Products.FirstOrDefaultAsync(p => p.Id == id, ct);
    //Verifica que no exista otro producto con el mismo nombre (sin mayúsculas)
    public async Task EnsureUniqueNameAsync(string name, int? excludeId = null, CancellationToken ct = default)
    {
        //Limpia espacios externos y pasa el nombre buscado a minúsculas
        var normalized = name.Trim().ToLowerInvariant();
        //Consulta sin tracking si ya hay un nombre igual, si se pasa excludeId 
        //(al editar), ignora el propio registro actual
        var exists = await dbContext.Products
            .AsNoTracking()
            .AnyAsync(
                p => p.Name.ToLower() == normalized && (!excludeId.HasValue || p.Id != excludeId.Value),
                ct);
        //Si ya existe, lanza DomainException para bloquear la operación
        if (exists)
            throw new DomainException($"Ya existe un producto con el nombre '{name.Trim()}'.");
    }
    
    //Marca el producto como nuevo en el change tracker de EF Core
    public void Add(Product product) =>
        dbContext.Products.Add(product);
    //Marca el producto como eliminado en el change tracker de EF Core
    public void Remove(Product product) =>
        dbContext.Products.Remove(product);
}