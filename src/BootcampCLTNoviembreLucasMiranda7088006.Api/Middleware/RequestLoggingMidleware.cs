using System.Diagnostics;
using Serilog.Context;

namespace BootcampCLTNoviembreLucasMiranda7088006.Api.Middleware;
/// <summary>
/// Middleware HTTP que mide duración y registra logs por petición
/// </summary>
/// <param name="next"></param>
/// <param name="logger"></param>
public sealed class RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
{
    //Nombre estandar de cabecera para rastrear una petición entre capas
    public const string CorrelationIdHeader = "X-Correlation-Id";

    public async Task InvokeAsync(HttpContext context)
    {
        //Usa la cabecera entrante si existe, si no, usa TraceIdentifier(Cada peticion tiene el
        //suyo propio aunque lleguen varias al mismo tiempo)
        var correlationId = context.Request.Headers.TryGetValue(CorrelationIdHeader, out var headerValue) &&
                            !string.IsNullOrWhiteSpace(headerValue)
            ? headerValue.ToString()
            : context.TraceIdentifier;
        //Devuelve CorrelationId a LogContext solo durante este request
        //CorrelationId(soporte y depuración más rápida): si un usuario reporta
        //un fallo y te pasa el CorrelationId (o tú lo ves en la respuesta o en los logs)
        //puedes ubicar exactamente qué pasó sin adivinar entre miles de peticiones
        context.Response.Headers[CorrelationIdHeader] = correlationId;
        //Agrega CorrelationId a LogContext solo durante este request
        using var _ = LogContext.PushProperty("CorrelationId", correlationId);

        //Toma marca de tiempo de alta precisión antes de ejecutar next
        var start = Stopwatch.GetTimestamp();
        var method = context.Request.Method;
        var path = context.Request.Path;

        try
        {
            //Continúa con el resto del pipeline HTTP y los endpoints
            await next(context);
            //Calcula duración total en milisegundos y lee estado HTTP
            var elapsedMs = Stopwatch.GetElapsedTime(start).TotalMilliseconds;
            var statusCode = context.Response.StatusCode;
            //Elige nivel de log según severidad del código de estado
            if (statusCode >= StatusCodes.Status500InternalServerError)
                logger.LogError("HTTP {Method} {Path} respondió {StatusCode} en {ElapsedMs:N1} ms", method, path, statusCode, elapsedMs);
            else if (statusCode >= StatusCodes.Status400BadRequest)
                logger.LogWarning("HTTP {Method} {Path} respondió {StatusCode} en {ElapsedMs:N1} ms", method, path, statusCode, elapsedMs);
            else
                logger.LogInformation("HTTP {Method} {Path} respondió {StatusCode} en {ElapsedMs:N1} ms", method, path, statusCode, elapsedMs);
        }
        catch (Exception)
        {
            //Registra fallo y relanza para que el manejo de errores actúe
            var elapsedMs = Stopwatch.GetElapsedTime(start).TotalMilliseconds;
            logger.LogError("HTTP {Method} {Path} falló con excepción no manejada en {ElapsedMs:N1} ms", method, path, elapsedMs);
            throw;
        }
    }
}