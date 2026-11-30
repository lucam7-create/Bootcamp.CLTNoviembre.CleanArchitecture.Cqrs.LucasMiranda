using BootcampCLTNoviembre.CleanArchitecture.Cqrs.Domain.Entities;

namespace BootcampCLTNoviembre.CleanArchitecture.Cqrs.Domain.Repositories;

/// <summary>
/// Contrato de acceso a datos para productos.
/// </summary>
public interface IProductRepository
{
    /// <summary>Busca un producto por su Id numérico.</summary>
    Task<Product?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>Obtiene todos los productos.</summary>
    Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>Verifica si ya existe un producto con el mismo nombre (sin importar mayúsculas/minúsculas).</summary>
    Task<bool> ExistsByNameAsync(string name, int? excludeId = null, CancellationToken cancellationToken = default);

    /// <summary>Guarda un producto nuevo.</summary>
    Task AddAsync(Product product, CancellationToken cancellationToken = default);

    /// <summary>Guarda los cambios de un producto existente.</summary>
    Task UpdateAsync(Product product, CancellationToken cancellationToken = default);

    /// <summary>Elimina un producto existente.</summary>
    Task DeleteAsync(Product product, CancellationToken cancellationToken = default);
}