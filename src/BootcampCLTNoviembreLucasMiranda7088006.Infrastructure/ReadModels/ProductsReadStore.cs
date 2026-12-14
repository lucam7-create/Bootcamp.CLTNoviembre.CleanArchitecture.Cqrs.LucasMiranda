using BootcampCLTNoviembreLucasMiranda7088006.Application.Abstractions.Data;
using BootcampCLTNoviembreLucasMiranda7088006.Application.Products;
using BootcampCLTNoviembreLucasMiranda7088006.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BootcampCLTNoviembreLucasMiranda7088006.Infrastructure.ReadModels;
/// <summary>
/// Implementación interna del almacén de lectura para consultas
/// </summary>
/// <param name="dbContext"></param>

internal sealed class ProductsReadStore(AppDbContext dbContext) : IProductsReadStore
{
    //Busca un producto por Id y lo proyecta directo a ProductResponse
    public async Task<ProductResponse?> GetByIdAsync(int id, CancellationToken ct = default) =>
        await dbContext.Products
            .AsNoTracking() //Evita el seguimiento de cambios en memoria
            .Where(p => p.Id == id) //Filtra por clave primaria
            .Select(p => new ProductResponse( //Transforma a DTO en SQL
                p.Id,
                p.Name,
                p.Description,
                p.Price,
                p.Stock,
                p.CreatedAt,
                p.UpdatedAt))
            .FirstOrDefaultAsync(ct);//Devuelve el DTO o null
    /// <summary>
    /// Lista productos ordenados por Id, con filtro opcional por nombre
    /// </summary>
    /// <param name="search"></param>
    /// <param name="ct"></param>
    /// <returns></returns>
    public async Task<IReadOnlyList<ProductResponse>> ListAsync(string? search, CancellationToken ct = default)
    {
        var query = dbContext.Products.AsNoTracking();
        //Si se envía texto de búsqueda, filtra ignorando mayúsculas
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLowerInvariant();
            query = query.Where(p => p.Name.ToLower().Contains(term));
        }
        //Ordena por Id, proyecta a ProductResponse y ejecuta la consulta
        return await query
            .OrderBy(p => p.Id)
            .Select(p => new ProductResponse(
                p.Id,
                p.Name,
                p.Description,
                p.Price,
                p.Stock,
                p.CreatedAt,
                p.UpdatedAt))
            .ToListAsync(ct);
    }
}