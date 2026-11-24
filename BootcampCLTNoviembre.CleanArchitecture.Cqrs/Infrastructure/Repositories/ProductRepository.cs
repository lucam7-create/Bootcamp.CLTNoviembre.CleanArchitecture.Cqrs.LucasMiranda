using BootcampCLTNoviembre.CleanArchitecture.Cqrs.Domain.Entities;
using BootcampCLTNoviembre.CleanArchitecture.Cqrs.Domain.Repositories;
using BootcampCLTNoviembre.CleanArchitecture.Cqrs.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BootcampCLTNoviembre.CleanArchitecture.Cqrs.Infrastructure.Repositories;

/// <summary>
/// Implementación de <see cref="IProductRepository"/> con Entity Framework Core y PostgreSQL.
/// </summary>
public class ProductRepository(AppDbContext dbContext) : IProductRepository
{
    
    public async Task<Product?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        await dbContext.Products.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

  
    public async Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await dbContext.Products.AsNoTracking().OrderBy(p => p.Id).ToListAsync(cancellationToken);

   
    public async Task<bool> ExistsByNameAsync(string name, int? excludeId = null, CancellationToken cancellationToken = default)
    {
        var normalizedName = name.Trim().ToLower();

        return await dbContext.Products
            .AsNoTracking()
            .AnyAsync(p => p.Name.ToLower() == normalizedName && (!excludeId.HasValue || p.Id != excludeId.Value), cancellationToken);
    }

    
    public async Task AddAsync(Product product, CancellationToken cancellationToken = default)
    {
        await dbContext.Products.AddAsync(product, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    /// <summary>Actualiza el producto y evita sobreescribir CreatedAt con un valor nuevo si no corresponde.</summary>
    public async Task UpdateAsync(Product product, CancellationToken cancellationToken = default)
    {
        dbContext.Entry(product).Property(p => p.CreatedAt).IsModified = false;
        dbContext.Products.Update(product);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    /// <summary>
    /// Elimina el producto
    /// </summary>
    
    public async Task DeleteAsync(Product product, CancellationToken cancellationToken = default)
    {
        dbContext.Products.Remove(product);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}