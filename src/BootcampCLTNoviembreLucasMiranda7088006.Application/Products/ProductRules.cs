using BootcampCLTNoviembreLucasMiranda7088006.Domain;

namespace BootcampCLTNoviembreLucasMiranda7088006.Application.Products;
/// <summary>
/// Clase interna y estática (no necesita instanciarse) para agrupar reglas de negocio de productos
/// </summary>
internal static class ProductRules
{
    /// <summary>
    /// Verifica que el 'stock' recibido cumpla con el 'minimumStock' configurado.
    /// </summary>
    /// <param name="stock"></param>
    /// <param name="minimumStock"></param>
    /// <exception cref="DomainException"></exception>
    public static void EnsureMinimumStock(int stock, int minimumStock)
    {
        //Si el stock está por debajo del mínimo, lanza una exception de dominio
        if (stock < minimumStock)
            throw new DomainException($"El stock debe ser mayor o igual a {minimumStock}.");
    }
}