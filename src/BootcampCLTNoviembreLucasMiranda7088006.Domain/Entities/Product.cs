namespace BootcampCLTNoviembre.CleanArchitecture.Cqrs.Domain.Entities;

/// <summary>
/// Representa un producto del catálogo y las reglas que siempre debe cumplir.
/// </summary>
public class Product
{
    /// <summary>Identificador numérico único del producto (generado en PostgreSQL).</summary>
    public int Id { get; private set; }

    /// <summary>Nombre único del producto (no distingue mayúsculas o minúsculas).</summary>
    public string Name { get; private set; } = string.Empty;

    /// <summary>Descripción opcional del producto.</summary>
    public string? Description { get; private set; }

    /// <summary>Precio unitario en USD (debe ser mayor o igual a cero).</summary>
    public decimal Price { get; private set; }

    /// <summary>Unidades disponibles en inventario (debe ser mayor o igual a cero).</summary>
    public int Stock { get; private set; }

    /// <summary>Fecha y hora con zona horaria en que se creó el registro.</summary>
    public DateTimeOffset CreatedAt { get; private set; }

    /// <summary>Fecha y hora de la última modificación; null si nunca se modificó.</summary>
    public DateTimeOffset? UpdatedAt { get; private set; }

    /// <summary>Constructor vacío para Entity Framework Core.</summary>
    private Product() { }

    /// <summary>Crea un producto nuevo validando nombre, precio y stock.</summary>
    public Product(string name, string? description, decimal price, int stock)
    {
        // Valida y asigna los datos iniciales.
        ApplyDetails(name, description, price, stock);

        // Asigna la fecha actual con zona horaria.
        CreatedAt = DateTimeOffset.UtcNow;

        // Al crearse, todavía no fue modificado.
        UpdatedAt = null;
    }

    /// <summary>Actualiza los datos de un producto ya existente y registra la fecha de modificación.</summary>
    public void Update(string name, string? description, decimal price, int stock)
    {
        // Valida y actualiza los campos.
        ApplyDetails(name, description, price, stock);

        // Registra el momento en que se editó.
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    /// <summary>Valida las reglas de negocio y asigna los valores limpios.</summary>
    private void ApplyDetails(string name, string? description, decimal price, int stock)
    {
        // El nombre no puede estar vacío ni tener solo espacios.
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("El nombre del producto es obligatorio.", nameof(name));

        // El precio no puede ser negativo.
        if (price < 0)
            throw new ArgumentException("El precio no puede ser negativo.", nameof(price));

        // El stock no puede ser negativo.
        if (stock < 0)
            throw new ArgumentException("El stock no puede ser negativo.", nameof(stock));

        // Quita espacios a los extremos del nombre.
        Name = name.Trim();

        // Si hay descripción, le quita espacios a los extremos; si es null o vacía, la normaliza.
        Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();

        Price = price;
        Stock = stock;
    }
}