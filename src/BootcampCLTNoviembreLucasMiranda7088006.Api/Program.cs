using BootcampCLTNoviembre.CleanArchitecture.Cqrs.Api.Endpoints;
using BootcampCLTNoviembre.CleanArchitecture.Cqrs.Application;
using BootcampCLTNoviembre.CleanArchitecture.Cqrs.Infrastructure;
using Scalar.AspNetCore;

// Crea el "constructor" de la aplicación web y carga configuración (como appsettings.json).
var builder = WebApplication.CreateBuilder(args);

// Registra el servicio para generar la especificación OpenAPI (el "mapa" técnico de los endpoints).
builder.Services.AddOpenApi();

// Registra los casos de uso/manejadores de Commands y Queries (CQRS) de la capa Application.
builder.Services.AddApplication();

// Registra la base de datos PostgreSQL (BootcampDb) y los repositorios de la capa Infrastructure.
builder.Services.AddInfrastructure(builder.Configuration);

// Arma la aplicación con todos los servicios registrados arriba.
var app = builder.Build();

// Solo en entorno de desarrollo (cuando programás/probás en tu PC):
if (app.Environment.IsDevelopment())
{
    // Expone el JSON/documento OpenAPI.
    app.MapOpenApi();

    // Expone la interfaz visual de Scalar para probar los endpoints desde el navegador.
    app.MapScalarApiReference();
}

// Si alguien entra por HTTP, lo redirige automáticamente a HTTPS.
app.UseHttpsRedirection();

// Registra las rutas de la API de productos (GET, POST, PUT, DELETE en /api/products).
app.MapProductEndpoints();

// Arranca el servidor y deja la API escuchando peticiones.
app.Run();