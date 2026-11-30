using BootcampCLTNoviembre.CleanArchitecture.Cqrs.Application.Abstractions;
using BootcampCLTNoviembre.CleanArchitecture.Cqrs.Application.DTOs;
using BootcampCLTNoviembre.CleanArchitecture.Cqrs.Domain.Entities;
using BootcampCLTNoviembre.CleanArchitecture.Cqrs.Domain.Repositories;

namespace BootcampCLTNoviembre.CleanArchitecture.Cqrs.Application.Products.Commands;

/// <summary>Datos para crear un producto.</summary>
public sealed record CreateProductCommand(string Name, string? Description, decimal Price, int Stock);

/// <summary>Ejecuta la creación de un producto validando nombre único.</summary>
public sealed class CreateProductCommandHandler(IProductRepository repository)
    : ICommandHandler<CreateProductCommand, ProductDto>
{
    /// <summary>Crea y guarda el producto si no existe otro con el mismo nombre.</summary>
    public async Task<ProductDto> HandleAsync(CreateProductCommand command, CancellationToken cancellationToken = default)
    {
        // Revisa si ya existe un producto con ese nombre (sin distinguir mayúsculas/minúsculas).
        if (await repository.ExistsByNameAsync(command.Name, cancellationToken: cancellationToken))
            throw new InvalidOperationException($"Ya existe un producto con el nombre '{command.Name}'.");

        // Crea la entidad de dominio.
        var product = new Product(command.Name, command.Description, command.Price, command.Stock);

        // Guarda en la base de datos (PostgreSQL asigna el Id y CreatedAt).
        await repository.AddAsync(product, cancellationToken);

        return new ProductDto(
            product.Id, product.Name, product.Description,
            product.Price, product.Stock, product.CreatedAt, product.UpdatedAt
        );
    }
}

/// <summary>Datos para actualizar un producto existente.</summary>
public sealed record UpdateProductCommand(int Id, string Name, string? Description, decimal Price, int Stock);

/// <summary>Ejecuta la actualización de un producto existente.</summary>
public sealed class UpdateProductCommandHandler(IProductRepository repository)
    : ICommandHandler<UpdateProductCommand, bool>
{
    /// <summary>Actualiza el producto si existe y el nombre no está usado por otro registro.</summary>
    public async Task<bool> HandleAsync(UpdateProductCommand command, CancellationToken cancellationToken = default)
    {
        // Busca el producto a editar.
        var product = await repository.GetByIdAsync(command.Id, cancellationToken);
        if (product is null)
            return false;

        // Evita duplicar el nombre de otro producto distinto (excluyendo el Id actual).
        if (await repository.ExistsByNameAsync(command.Name, excludeId: command.Id, cancellationToken: cancellationToken))
            throw new InvalidOperationException($"Ya existe otro producto con el nombre '{command.Name}'.");

        // Actualiza los datos en la entidad.
        product.Update(command.Name, command.Description, command.Price, command.Stock);

        // Guarda los cambios.
        await repository.UpdateAsync(product, cancellationToken);

        return true;
    }
}

/// <summary>Id del producto a eliminar.</summary>
public sealed record DeleteProductCommand(int Id);

/// <summary>Ejecuta la eliminación de un producto existente.</summary>
public sealed class DeleteProductCommandHandler(IProductRepository repository)
    : ICommandHandler<DeleteProductCommand, bool>
{
    /// <summary>Elimina el producto por Id si existe.</summary>
    public async Task<bool> HandleAsync(DeleteProductCommand command, CancellationToken cancellationToken = default)
    {
        var product = await repository.GetByIdAsync(command.Id, cancellationToken);
        if (product is null)
            return false;

        await repository.DeleteAsync(product, cancellationToken);
        return true;
    }
}