using System.Text.Json.Serialization;
using BootcampCLTNoviembreLucasMiranda7088006.Api.Endpoints;
using BootcampCLTNoviembreLucasMiranda7088006.Api.ExceptionHandling;
using BootcampCLTNoviembreLucasMiranda7088006.Api.Logging;
using BootcampCLTNoviembreLucasMiranda7088006.Api.Middleware;
using BootcampCLTNoviembreLucasMiranda7088006.Application;
using BootcampCLTNoviembreLucasMiranda7088006.Application.Products;
using BootcampCLTNoviembreLucasMiranda7088006.Infrastructure;
using Scalar.AspNetCore;
using Serilog;
//Logger inicial para capturar fallos antes de construir el host
Log.Logger = SerilogConfiguration.CreateBootstrapLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);
    //Reemplaza el logging del host por Serilog configurado con appsettings
    builder.Host.UseSerilog((context, _, logger) =>
        SerilogConfiguration.Configure(logger, context.Configuration, context.HostingEnvironment));
    //Serializa enums como texto (string) en JSON HTTP
    builder.Services.ConfigureHttpJsonOptions(o => o.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));
    //Registra OpenApi, soporte ProblemDetails y GlobalExceptionHandler
    builder.Services.AddOpenApi();
    builder.Services.AddProblemDetails();
    builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
    //Lee MinimumStock desde configuación o usa el valor por defecto
    var minimumStock = builder.Configuration.GetValue<int?>(
        $"{ProductSettings.SectionName}:{nameof(ProductSettings.MinimumStock)}")
        ?? ProductSettings.DefaultMinimumStock;

    //Registra capas Application e Infraestructure ene el contenedor DI
    builder.Services.AddApplication(new ProductSettings(minimumStock));
    builder.Services.AddInfrastructure(builder.Configuration);

    var app = builder.Build();
    //Registra CorrelationId/tiempos y luego captura excepciones
    app.UseMiddleware<RequestLoggingMiddleware>();
    app.UseExceptionHandler();
    //Expone documentación OpenAPI y Scalar solo en Development
    if (app.Environment.IsDevelopment())
    {
        app.MapOpenApi();
        app.MapScalarApiReference();
    }
    //Registra las rutas de productos bajo /v1/api/products
    app.MapProductEndpoints();

    Log.Information("Iniciando {Application} en entorno {Environment}",
        SerilogConfiguration.ApplicationName, app.Environment.EnvironmentName);
    app.Run();
    return 0;
}
//Ignora HostAbortedExeption (usada por herramientas como EF/hosting)
catch (Exception ex) when (ex is not HostAbortedException)
{
    Log.Fatal(ex, "La aplicacion termino inesperadamente durante el arranque");
    return 1;
}
finally
{
    //Vacía y cierra los buffers asíncronos de Serilog al salir 
    Log.CloseAndFlush();//
}