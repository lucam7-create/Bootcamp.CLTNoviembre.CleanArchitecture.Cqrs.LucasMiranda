using BootcampCLTNoviembreLucasMiranda7088006.Application.Abstractions.Messaging;
using BootcampCLTNoviembreLucasMiranda7088006.Domain.Products;
using FluentValidation;
using Microsoft.Extensions.Logging;

namespace BootcampCLTNoviembreLucasMiranda7088006.Application.Products.Commands.CreateProduct;

public sealed record CreateProductCommand(string Name, string? Description, decimal Price, int Stock)
    : ICommand<ProductResponse>;

internal sealed class CreateProductCommandValidator : AbstractValidator<CreateProductCommand>
{
    public CreateProductCommandValidator(ProductSettings settings)
    {
        RuleFor(x => x.Name).ValidName();
        RuleFor(x => x.Description).ValidDescription();
        RuleFor(x => x.Price).ValidPrice();
        RuleFor(x => x.Stock).ValidStock(settings.MinimumStock);
    }
}

internal sealed class CreateProductCommandHandler(
    IProductRepository repository,
    IUnitOfWork unitOfWork,
    TimeProvider timeProvider,
    ILogger<CreateProductCommandHandler> logger) : ICommandHandler<CreateProductCommand, ProductResponse>
{
    public async Task<ProductResponse> Handle(CreateProductCommand command, CancellationToken ct)
    {
        //Verifica que no exista otro producto con el mismo nombre 
        await repository.EnsureUniqueNameAsync(command.Name, excludeId: null, ct);
        //Construye la entidad de dominio con la fecha UTC actual
        var product = Product.Create(
            command.Name,
            command.Description,
            command.Price,
            command.Stock,
            timeProvider.GetUtcNow());
        //Agrega al contexto y confirma la transaccion en base de datos
        repository.Add(product);
        await unitOfWork.SaveChangesAsync(ct);

        logger.LogInformation(
            "Producto creado {ProductId} {ProductName} (stock {Stock}, precio {Price})",
            product.Id, product.Name, product.Stock, product.Price);
        // Devuelve un DTO listo para responder al cliente
        return product.ToResponse();
    }
}