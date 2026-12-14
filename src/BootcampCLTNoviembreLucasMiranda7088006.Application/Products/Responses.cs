using BootcampCLTNoviembreLucasMiranda7088006.Domain.Products;

namespace BootcampCLTNoviembreLucasMiranda7088006.Application.Products;
/// <summary>
/// Define un DTO (Data Transfer Object) inmutable mediante "record" para representar
/// un producto en las respuestas de comandos y consultas
/// </summary>
/// <param name="Id"></param>
/// <param name="Name"></param>
/// <param name="Description"></param>
/// <param name="Price"></param>
/// <param name="Stock"></param>
/// <param name="CreatedAt"></param>
/// <param name="UpdatedAt"></param>
public record ProductResponse(
    int Id,
    string Name,
    string? Description,
    decimal Price,
    int Stock,
    DateTimeOffset CreatedAt,
    DateTimeOffset? UpdatedAt);
/// <summary>
/// Clase estática interna con método de estensión para transformar objetos del dominio 
/// en su representación de respuesta
/// </summary>
internal static class ProductMappings
{
    /// <summary>
    /// Metodo de extensión sobre "Product", permite llamar a "product.ToResponse()"
    /// como si fuera un método más de la instancia "p"
    /// </summary>
    /// <param name="p"></param>
    /// <returns></returns>
    public static ProductResponse ToResponse(this Product p)
        => new(p.Id, p.Name, p.Description, p.Price, p.Stock, p.CreatedAt, p.UpdatedAt);
}