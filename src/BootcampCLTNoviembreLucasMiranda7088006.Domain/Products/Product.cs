namespace BootcampCLTNoviembreLucasMiranda7088006.Domain.Products;
/// <summary>
/// Represents a product and manages its domain details.
/// </summary>
/// <remarks>Product names and descriptions are trimmed. Names and descriptions have maximum lengths of 150 and
/// 500 characters, respectively. Prices and stock quantities cannot be negative.</remarks>
public class Product
{
    //Constates con el largo máximo permitido para nombre y descripcion
    public const int NameMaxLength = 150;
    public const int DescriptionMaxLength = 500;
    /// <summary>
    /// Propiedades del producto con "private set" para que solo esta clase
    /// pueda modificarlas
    /// </summary>
    public int Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public decimal Price { get; private set; }
    public int Stock { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset? UpdatedAt { get; private set; }
    /// <summary>
    /// Constructor vacio privado: evita crear productos sin validar desde afuera
    /// y permite que Entity Framework Core reconstruya el objeto al leer de la BD
    /// </summary>
    private Product() { }
    /// <summary>
    /// Metodo frabrica estático para crear un producto nuevo de forma válida
    /// y controlada. Se asegura que el producto no se cree con datos inválidos
    /// </summary>
    /// <param name="name"></param>
    /// <param name="description"></param>
    /// <param name="price"></param>
    /// <param name="stock"></param>
    /// <param name="createdAt"></param>
    /// <returns></returns>

    public static Product Create(
        string name,
        string? description,
        decimal price,
        int stock,
        DateTimeOffset createdAt)
    {
        //Instancia el producto asignado fehca de creación y dejando UpdatedAt en el null,
        //luego delega la validación de los demás campos al método ApplyDetails
        var product = new Product
        {
            CreatedAt = createdAt,
            UpdatedAt = null
        };
        //Valida y asigna los datos principales del producto (nombre, descripción, precio y stock)
        product.ApplyDetails(name, description, price, stock);
        //Devuelve el producto ya listo y válido
        return product;
    }
    /// <summary>
    /// Updates the product details and the last-modified timestamp.
    /// </summary>
    /// <param name="name">The product name.</param>
    /// <param name="description">The optional product description.</param>
    /// <param name="price">The product price.</param>
    /// <param name="stock">The quantity of the product in stock.</param>
    /// <param name="updatedAt">The timestamp at which the product was updated.</param>
    public void Update(
        string name,
        string? description,
        decimal price,
        int stock,
        DateTimeOffset updatedAt)
    {
        //Valida y aplica los nuevos valores
        ApplyDetails(name, description, price, stock);
        //Registra la fecha y hora de actualización
        UpdatedAt = updatedAt;
    }
    /// <summary>
    /// Metodo privado que centraliza todas las validaciones y limpieza de datos
    /// </summary>
    /// <param name="name"></param>
    /// <param name="description"></param>
    /// <param name="price"></param>
    /// <param name="stock"></param>
    /// <exception cref="DomainException"></exception>
    private void ApplyDetails(string name, string? description, decimal price, int stock)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("El nombre del producto es obligatorio.");
        //Quita espaciso al inicio/final y verifica que no supere el largo máximo permitido
        var cleanName = name.Trim();
        if (cleanName.Length > NameMaxLength)
            throw new DomainException($"El nombre no puede superar los {NameMaxLength} caracteres.");
        //Si la descripción es null o vacía, la deja en null; sino,
        //le quita espacios al inicio/final y verifica largo máximo

        var cleanDescription = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
        if (cleanDescription is not null && cleanDescription.Length > DescriptionMaxLength)
            throw new DomainException($"La descripción no puede superar los {DescriptionMaxLength} caracteres.");

        if (price < 0)
            throw new DomainException("El precio no puede ser negativo.");

        if (stock < 0)
            throw new DomainException("El stock no puede ser negativo.");
        //Si todo es válido, asigna los valores a las propiedades del producto
        Name = cleanName;
        Description = cleanDescription;
        Price = price;
        Stock = stock;
    }
}