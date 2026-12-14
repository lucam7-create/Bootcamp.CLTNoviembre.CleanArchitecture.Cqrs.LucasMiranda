using System.Reflection;
using Serilog;
using Serilog.Events;

namespace BootcampCLTNoviembreLucasMiranda7088006.Api.Logging;

/// <summary>
/// Configura Serilog para la API: define el formato en consola, agrega datos extra
/// a cada log y envía los mensajes de forma asíncrona a consola y (opcionalmente) a Seq.
/// </summary>
public static class SerilogConfiguration
{
    // Nombre de la aplicación que aparece en todos los logs
    public const string ApplicationName = "BootcampCLTNoviembre.Api";

    // Formato de cada línea en consola:
    // hora.milisegundos | nivel | clase | mensaje | CorrelationId | salto de línea y error
    private const string ConsoleTemplate =
        "[{Timestamp:HH:mm:ss.fff} {Level:u3}] {SourceContext} {Message:lj} " +
        "{{CorrelationId={CorrelationId}}}{NewLine}{Exception}";

    /// <summary>
    /// Crea un logger inicial para capturar errores antes de que termine de armarse la app.
    /// </summary>
    public static Serilog.ILogger CreateBootstrapLogger() => new LoggerConfiguration()
        .MinimumLevel.Information() // Muestra logs desde Information hacia arriba
        .Enrich.WithProperty("Application", ApplicationName) // Identifica la app en cada log
        .WriteTo.Console() // Escribe directo en consola al arrancar
        .CreateBootstrapLogger(); // Construye el logger temporal de inicio

    /// <summary>
    /// Configura el logger principal con configuración, contexto, entorno y destinos asíncronos.
    /// </summary>
    public static void Configure(
        LoggerConfiguration logger, IConfiguration configuration, IHostEnvironment environment)
    {
        // Obtiene la versión sin el sufijo '+' (si existe); si no hay, usa "unknown"
        var version = Assembly.GetEntryAssembly()?
            .GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion?.Split('+')[0] ?? "unknown";

        logger
            .ReadFrom.Configuration(configuration) // Lee niveles y reglas desde appsettings o variables de entorno
            .Enrich.FromLogContext() // Incluye datos del request actual (como CorrelationId)
            .Enrich.WithMachineName() // Agrega el nombre de la máquina o del pod en Kubernetes
            .Enrich.WithThreadId() // Agrega el ID del hilo actual
            .Enrich.WithProcessId() // Agrega el ID del proceso actual
            .Enrich.WithProperty("Application", ApplicationName) // Agrega el nombre de la API
            .Enrich.WithProperty("Environment", environment.EnvironmentName) // Agrega el entorno actual
            .Enrich.WithProperty("Version", version); // Agrega la versión de la API

        // Agrega variables de entorno de Kubernetes solo si tienen valor
        AddFromEnv(logger, "PodName", "POD_NAME");
        AddFromEnv(logger, "PodNamespace", "POD_NAMESPACE");
        AddFromEnv(logger, "PodIp", "POD_IP");
        AddFromEnv(logger, "NodeName", "NODE_NAME");

        // Escribe en consola de forma asíncrona para no frenar las peticiones
        logger.WriteTo.Async(a => a.Console(outputTemplate: ConsoleTemplate));

        // Revisa si hay una URL configurada para Seq
        var seqUrl = configuration["Seq:ServerUrl"];

        // Solo activa Seq si se configuró una URL válida
        if (!string.IsNullOrWhiteSpace(seqUrl))
        {
            var apiKey = configuration["Seq:ApiKey"];

            // Envía logs a Seq en segundo plano desde el nivel Verbose
            logger.WriteTo.Async(a => a.Seq(
                seqUrl,
                apiKey: string.IsNullOrWhiteSpace(apiKey) ? null : apiKey,
                restrictedToMinimumLevel: LogEventLevel.Verbose));
        }
    }

    /// <summary>
    /// Agrega una propiedad a todos los logs solo si la variable de entorno existe y no está vacía.
    /// </summary>
    private static void AddFromEnv(LoggerConfiguration logger, string property, string variable)
    {
        var value = Environment.GetEnvironmentVariable(variable);

        if (!string.IsNullOrWhiteSpace(value))
            logger.Enrich.WithProperty(property, value);
    }
}