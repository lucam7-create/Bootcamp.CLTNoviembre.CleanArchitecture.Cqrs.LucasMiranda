using BootcampCLTNoviembreLucasMiranda7088006.Application.Products;

namespace BootcampCLTNoviembreLucasMiranda7088006.Application.Abstractions.Data;

/// <summary>
/// Puerto del MODELO DE LECTURA: devuelve DTOs listos para la repuestas, 
/// optimizados para consultar.
/// No pasa por el agregado ni aplica reglas de negocio
/// Interfaz que abstrae cómo se consultan productos optimizados para lectura
/// </summary>
public interface IProductsReadStore
{
    /// <summary>
    /// Obtiene un producto por su Id como ProductResponse (o null si no existe),
    /// aceptando token de cancelación
    /// </summary>
    /// <param name="id"></param>
    /// <param name="ct"></param>
    /// <returns></returns>
    Task<ProductResponse?> GetByIdAsync(int id, CancellationToken ct = default);

    /// <param name="search">Filtro opcional por nombre (contiene, sin distinguir mayusculas).</param>
    /// <param name="ct">Token de cancelacion.</param>
    /// Lista productos filtrados opcionalmente por texto de busqueda y devuelve una lista de solo 
    /// lectura
    Task<IReadOnlyList<ProductResponse>> ListAsync(string? search, CancellationToken ct = default);
}
