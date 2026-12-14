using BootcampCLTNoviembreLucasMiranda7088006.Application.Abstractions.Data;
using BootcampCLTNoviembreLucasMiranda7088006.Application.Abstractions.Messaging;
using BootcampCLTNoviembreLucasMiranda7088006.Domain.Products;
using BootcampCLTNoviembreLucasMiranda7088006.Infrastructure.Persistence;
using BootcampCLTNoviembreLucasMiranda7088006.Infrastructure.ReadModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BootcampCLTNoviembreLucasMiranda7088006.Infrastructure;

public static class DependencyInjection
{
    //Registra el DbContext de PostgreSQL, repositorio y almacen de lectura 
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        //Lee la cadena de conexion "BootcampDb"; si no existe, corta
        //el arranque lanzando InvalidOperationException.
        var connectionString = configuration.GetConnectionString("BootcampDb")
            ?? throw new InvalidOperationException("Falta la cadena de conexión 'BootcampDb'.");
        //Registra AppDbContext configurado con el proveedor Npgsql
        //(PostgreSQL) usando la cadena obtenida 
        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(connectionString));
        //Reutiliza la misma instancia Scoped de AppDbContext como IUnitOfWork
        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<AppDbContext>());
        //Registra las implementaciones concretas para escritura y lectura 
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<IProductsReadStore, ProductsReadStore>();

        return services;
    }
}