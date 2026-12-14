using BootcampCLTNoviembreLucasMiranda7088006.Application.Common;
using BootcampCLTNoviembreLucasMiranda7088006.Domain;
using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace BootcampCLTNoviembreLucasMiranda7088006.Api.ExceptionHandling;
//Manejador centralizado de excepciones registrado en el middleware
//de excepciones de ASP .NET Core
public sealed class GlobalExceptionHandler : IExceptionHandler
{
    /// <summary>
    /// Devuelve true si la excepcion fue manejada y se escribió la r
    /// respuesta, devuelve false para que otros handlers o el fallback continúen
    /// </summary>
    /// <param name="httpContext"></param>
    /// <param name="exception"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        //Errores lanzados por FluentValidation (ej. ValidationBehavior)
        if (exception is ValidationException validationException)
        {
            //Agrupa los mensajes de error por nombre de propiedad
            var errors = validationException.Errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());
            //Contruye repuesta 400 con detalle estructurado por campo
            var problem = new ValidationProblemDetails(errors)
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Error de validación"
            };

            httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
            await httpContext.Response.WriteAsJsonAsync(problem, cancellationToken);
            return true;
        }
        //Recurso inexistente -> responde HTTP 404 Not Found
        if (exception is NotFoundException)
        {
            var problem = new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Recurso no encontrado",
                Detail = exception.Message
            };

            httpContext.Response.StatusCode = StatusCodes.Status404NotFound;
            await httpContext.Response.WriteAsJsonAsync(problem, cancellationToken);
            return true;
        }
        //Reglas de dominio o argumentos/operaciones invalidas -> 400
        if (exception is DomainException or ArgumentException or InvalidOperationException)
        {
            var problem = new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Solicitud inválida",
                Detail = exception.Message
            };

            httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
            await httpContext.Response.WriteAsJsonAsync(problem, cancellationToken);
            return true;
        }
        //Cualquier otra excepción no mapeada aquí retorna false 
        return false;
    }
}