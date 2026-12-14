using FluentValidation;
using BootcampCLTNoviembreLucasMiranda7088006.Application.Abstractions.Messaging;

namespace BootcampCLTNoviembreLucasMiranda7088006.Application.Behaviors;

/// <summary>
/// Clase
/// </summary> interna y sellada que envuelve cualquier IRequest<TResponse> en el pipeline
/// Recibe por inyección de dependencias todos los validadores registrados para TRequest.
/// <typeparam name="TRequest"></typeparam>
/// <typeparam name="TResponse"></typeparam>
/// <param name="validators"></param>
internal sealed class ValidationBehavior<TRequest, TResponse>(IEnumerable<IValidator<TRequest>> validators)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken ct)
    {
        //Si este request (por ejemplo, una Query) no tiene validadores registrados,
        //pas directo al siguiente paso del pipeline o al handler
        if (!validators.Any())
            return await next();
        //Crea un contexto de FluetValidation con el objeto command/query recibido
        var context = new ValidationContext<TRequest>(request);
        //Ejecuta todos los validadores de forma asincrona y en paralelo
        var results = await Task.WhenAll(validators.Select(v => v.ValidateAsync(context, ct)));
        //Junta todos los errores de todos los resultados y descarta entradas nulas
        var errores = results.SelectMany(r => r.Errors).Where(e => e is not null).ToList();

        //Si se encontró al menos un error, corta la ejecución aquí y lanza ValidationException
        if (errores.Count != 0)
            throw new ValidationException(errores);
        //Si no hubo errores, continúa hacia el siguiente behavior o hacia el handler 
        return await next();
    }
}
