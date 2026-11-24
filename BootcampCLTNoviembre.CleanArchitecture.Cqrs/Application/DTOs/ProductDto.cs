namespace BootcampCLTNoviembre.CleanArchitecture.Cqrs.Application.DTOs;

/// <summary>
/// Datos de un producto devueltos por la aplicación.
/// </summary>
public sealed record ProductDto(
    int Id,
    string Name,
    string? Description,
    decimal Price,
    int Stock,
    DateTimeOffset CreatedAt,
    DateTimeOffset? UpdatedAt
);