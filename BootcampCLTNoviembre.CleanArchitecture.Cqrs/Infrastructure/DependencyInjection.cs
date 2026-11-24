using BootcampCLTNoviembre.CleanArchitecture.Cqrs.Domain.Repositories;
using BootcampCLTNoviembre.CleanArchitecture.Cqrs.Infrastructure.Persistence;
using BootcampCLTNoviembre.CleanArchitecture.Cqrs.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BootcampCLTNoviembre.CleanArchitecture.Cqrs.Infrastructure;

/// <summary>
/// Registra los servicios de infraestructura y la conexión a PostgreSQL.
/// </summary>
public static class DependencyInjection
{
    /// <summary>Configura AppDbContext con ConnectionStrings:BootcampDb y registra IProductRepository.</summary>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("BootcampDb")
            ?? throw new InvalidOperationException("Falta la cadena de conexión 'BootcampDb'.");

        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(connectionString));

        services.AddScoped<IProductRepository, ProductRepository>();

        return services;
    }
}