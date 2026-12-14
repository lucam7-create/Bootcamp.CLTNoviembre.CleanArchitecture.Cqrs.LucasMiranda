using BootcampCLTNoviembreLucasMiranda7088006.Application.Abstractions.Messaging;
using BootcampCLTNoviembreLucasMiranda7088006.Application.Common;
using BootcampCLTNoviembreLucasMiranda7088006.Domain;
using FluentValidation;
using Microsoft.Extensions.Logging;
using System.Diagnostics;

namespace BootcampCLTNoviembreLucasMiranda7088006.Application.Behaviors;

/// <summary>
/// Clase sellada (no se hereda) e interna(solo visible dentro de Application)
/// Envuelve cualquier IRequest<TResponse> (Command o Query) en el pipeline
/// </summary>
/// <typeparam name="TRequest"></typeparam>
/// <typeparam name="TResponse"></typeparam>
/// <param name="logger"></param>
internal sealed class LoggingBehavior<TRequest, TResponse>(ILogger<LoggingBehavior<TRequest, TResponse>> logger)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    //'next' representa el siguiente paso en la cadena (otro behavior o el handler final)
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken ct)
    {
        //Obtiene el nombre de la clase de inicio con alta precision
        var nombre = typeof(TRequest).Name;
        //Guarda el instante exacto de inicio con alta precision
        var inicio = Stopwatch.GetTimestamp();
        //Registra en nivel Debug que empieza la ejecucion del request (Command o Query)
        logger.LogDebug("Ejecutando {Request}", nombre);
        try
        {
            //Ejecuta el siguiente paso del pipeline o el handler y espera su respuesta
            var response = await next();
            //Calcula cuantos milisegundos pasaron desde el inicio y registra el éxito
            logger.LogDebug("{Request} completado en {ElapsedMs:N1} ms", nombre, Stopwatch.GetElapsedTime(inicio).TotalMilliseconds);
            //Devuelve el resultado normal hacia quien llamó a ISender.Send(...).
            return response;
        }
        //Si falló por validación, regla de dominio o recurso no encontrado
        //(casos esperados /4xx):
        catch (Exception ex) when (ex is ValidationException or DomainException or NotFoundException)
        {
            // Rechazo esperado (4xx): no es un fallo del sistema.
            logger.LogDebug("{Request} rechazado en {ElapsedMs:N1} ms: {Reason}", nombre, Stopwatch.GetElapsedTime(inicio).TotalMilliseconds, ex.Message);
           //Vuelve a lanzar la misma excepción para que GlobalExceptionHandler la convierta en HTTP
            throw;
        }
        //Si ocurrió cualquier otro error inesperado (ej. Fallo de base de datos o null reference)
        catch (Exception)
        {
            logger.LogDebug("{Request} fallo en {ElapsedMs:N1} ms (el detalle se registra en el manejador global)", nombre, Stopwatch.GetElapsedTime(inicio).TotalMilliseconds);
            throw;
        }
    }
}
