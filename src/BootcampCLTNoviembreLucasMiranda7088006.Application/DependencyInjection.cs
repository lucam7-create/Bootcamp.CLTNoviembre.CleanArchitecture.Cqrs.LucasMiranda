using BootcampCLTNoviembreLucasMiranda7088006.Application.Abstractions.Messaging;
using BootcampCLTNoviembreLucasMiranda7088006.Application.Behaviors;
using BootcampCLTNoviembreLucasMiranda7088006.Application.Messaging;
using BootcampCLTNoviembreLucasMiranda7088006.Application.Products;
using BootcampCLTNoviembreLucasMiranda7088006.Application.Products.Commands.CreateProduct;
using BootcampCLTNoviembreLucasMiranda7088006.Application.Products.Commands.PatchProduct;
using BootcampCLTNoviembreLucasMiranda7088006.Application.Products.Commands.UpdateProduct;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace BootcampCLTNoviembreLucasMiranda7088006.Application;

public static class DependencyInjection
{
    //Registra en el contenedor de DI todo lo necesario para Application
    public static IServiceCollection AddApplication(this IServiceCollection services, ProductSettings productSettings)
    {
        //Impide arrancar si el stock mínimo configurado es negativ
        if (productSettings.MinimumStock < 0)
            throw new InvalidOperationException("ProductSettings:MinimumStock no puede ser negativo.");

        var assembly = typeof(DependencyInjection).Assembly;
        //Servicio singleton y el mediador ISender por petición (Scope)
        services.AddSingleton(productSettings);
        services.AddSingleton(TimeProvider.System);
        services.AddScoped<ISender, Sender>();
        //Busca y registra todos los IRequestHandler<,> del ensamblado
        var handlers = assembly.GetTypes()
            .Where(t => t is { IsAbstract: false, IsInterface: false, IsGenericTypeDefinition: false })
            .SelectMany(t => t.GetInterfaces()
                .Where(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IRequestHandler<,>))
                .Select(i => (Service: i, Implementation: t)));
        
        foreach (var (service, implementation) in handlers)
            services.AddScoped(service, implementation);
        //Registra los behaviors del pipeline en orden de ejecución
        services.AddScoped(typeof(IPipelineBehavior<,>), typeof(LoggingBehavior<,>));
        services.AddScoped(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
        //Registra los valiadores de FluentValidation para los comandos
        services.AddScoped<IValidator<CreateProductCommand>, CreateProductCommandValidator>();
        services.AddScoped<IValidator<UpdateProductCommand>, UpdateProductCommandValidator>();
        services.AddScoped<IValidator<PatchProductCommand>, PatchProductCommandValidator>();

        return services;
    }
}