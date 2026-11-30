using BootcampCLTNoviembre.CleanArchitecture.Cqrs.Application.Abstractions;
using BootcampCLTNoviembre.CleanArchitecture.Cqrs.Application.DTOs;
using BootcampCLTNoviembre.CleanArchitecture.Cqrs.Application.Products.Commands;
using BootcampCLTNoviembre.CleanArchitecture.Cqrs.Application.Products.Queries;
using Microsoft.Extensions.DependencyInjection;

namespace BootcampCLTNoviembre.CleanArchitecture.Cqrs.Application;

/// <summary>
/// Registra los manejadores de comandos y consultas (CQRS sin MediatR) en el contenedor de dependencias.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Agrega los <see cref="ICommandHandler{TCommand,TResult}"/> y <see cref="IQueryHandler{TQuery,TResult}"/> al <see cref="IServiceCollection"/>.
    /// </summary>
    /// <param name="services">Colección de servicios de la aplicación.</param>
    /// <returns>La misma instancia de <see cref="IServiceCollection"/> para encadenar llamadas.</returns>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Comandos (escritura: crear, actualizar, eliminar)
        services.AddScoped<ICommandHandler<CreateProductCommand, ProductDto>, CreateProductCommandHandler>();
        services.AddScoped<ICommandHandler<UpdateProductCommand, bool>, UpdateProductCommandHandler>();
        services.AddScoped<ICommandHandler<DeleteProductCommand, bool>, DeleteProductCommandHandler>();

        // Consultas (lectura: listar todos, buscar por Id)
        services.AddScoped<IQueryHandler<GetAllProductsQuery, IReadOnlyList<ProductDto>>, GetAllProductsQueryHandler>();
        services.AddScoped<IQueryHandler<GetProductByIdQuery, ProductDto?>, GetProductByIdQueryHandler>();

        return services;
    }
}
