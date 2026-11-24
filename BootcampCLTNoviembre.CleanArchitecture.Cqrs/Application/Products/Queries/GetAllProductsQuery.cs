using BootcampCLTNoviembre.CleanArchitecture.Cqrs.Application.Abstractions;
using BootcampCLTNoviembre.CleanArchitecture.Cqrs.Application.DTOs;
using BootcampCLTNoviembre.CleanArchitecture.Cqrs.Domain.Repositories;

namespace BootcampCLTNoviembre.CleanArchitecture.Cqrs.Application.Products.Queries;

/// <summary>Consulta para obtener todos los productos.</summary>
public sealed record GetAllProductsQuery();

/// <summary>Obtiene el listado de productos.</summary>
public sealed class GetAllProductsQueryHandler(IProductRepository repository)
    : IQueryHandler<GetAllProductsQuery, IReadOnlyList<ProductDto>>
{
    /// <summary>Devuelve todos los productos ordenados por Id.</summary>
    public async Task<IReadOnlyList<ProductDto>> HandleAsync(GetAllProductsQuery query, CancellationToken cancellationToken = default)
    {
        var products = await repository.GetAllAsync(cancellationToken);

        return products.Select(p => new ProductDto(
            p.Id, p.Name, p.Description,
            p.Price, p.Stock, p.CreatedAt, p.UpdatedAt
        )).ToList();
    }
}

/// <summary>Consulta para buscar un producto por su Id numérico.</summary>
public sealed record GetProductByIdQuery(int Id);

/// <summary>Obtiene un producto por su Id.</summary>
public sealed class GetProductByIdQueryHandler(IProductRepository repository)
    : IQueryHandler<GetProductByIdQuery, ProductDto?>
{
    /// <summary>Devuelve el producto si existe o null si no se encuentra.</summary>
    public async Task<ProductDto?> HandleAsync(GetProductByIdQuery query, CancellationToken cancellationToken = default)
    {
        var product = await repository.GetByIdAsync(query.Id, cancellationToken);
        if (product is null)
            return null;

        return new ProductDto(
            product.Id, product.Name, product.Description,
            product.Price, product.Stock, product.CreatedAt, product.UpdatedAt
        );
    }
}