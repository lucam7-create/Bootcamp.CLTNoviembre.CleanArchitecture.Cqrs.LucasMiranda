using System.Collections.Concurrent;
using BootcampCLTNoviembreLucasMiranda7088006.Application.Abstractions.Messaging;
using Microsoft.Extensions.DependencyInjection;

namespace BootcampCLTNoviembreLucasMiranda7088006.Application.Messaging;
/// <summary>
/// Implementación interna de ISender. Recibe IServiceProvider para resolver
/// en tiempo de ejecución el handler y los behaviors correspondientes al request.
/// </summary>
/// <param name="serviceProvider"></param>
internal sealed class Sender(IServiceProvider serviceProvider) : ISender
{
    /// <summary>
    /// Caché compartida y segura entre hilos (thread-safe) para no crear
    /// el mismo wrapper por reflexión más de una vez por tipo de request
    /// </summary>
    private static readonly ConcurrentDictionary<Type, object> Wrappers = new();

    public Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken ct = default)
    {
        //Evita ejecutar con un request nulo
        ArgumentNullException.ThrowIfNull(request);
        //Obtiene el wrapper para request.GetType() desde la caché
        //si aún no existe, contruye RequestHandlerWrapperImpl<TRequest, TResponse>
        var wrapper = (RequestHandlerWrapper<TResponse>)Wrappers.GetOrAdd(
            request.GetType(),
            requestType => Activator.CreateInstance(
                typeof(RequestHandlerWrapperImpl<,>).MakeGenericType(requestType, typeof(TResponse)))!);
        //Delega la ejecución real del pipeline y del handler al wrapper
        return wrapper.Handle(request, serviceProvider, ct);
    }
    /// <summary>
    /// Clase base abstracta para poder guardar wrapper de distintos tipos
    /// bajo una misma firma común Task<TResponse>
    /// </summary>
    /// <typeparam name="TResponse"></typeparam>
    private abstract class RequestHandlerWrapper<TResponse>
    {
        public abstract Task<TResponse> Handle(IRequest<TResponse> request, IServiceProvider sp, CancellationToken ct);
    }
    
    private sealed class RequestHandlerWrapperImpl<TRequest, TResponse> : RequestHandlerWrapper<TResponse>
        where TRequest : IRequest<TResponse>
    {

        public override Task<TResponse> Handle(IRequest<TResponse> request, IServiceProvider sp, CancellationToken ct)
        {
            //Convierte el request genérico a su tipo concreto (ej. CreateProductCommand)
            var typedRequest = (TRequest)request;
            //Resuelve el handler registrado para este comando o consulta
            var handler = sp.GetRequiredService<IRequestHandler<TRequest, TResponse>>();
            //Paso base de la cadena: al final de todo, se ejecuta handler.Handle(...).
            RequestHandlerDelegate<TResponse> pipeline = () => handler.Handle(typedRequest, ct);
            //Recorre los behaviors en orden inverso (.Reverso()) para envolver 'pipeline'
            //de adentro hacia afuera: el primer behavior registrado será el primero en ejecutarse
            foreach (var behavior in sp.GetServices<IPipelineBehavior<TRequest, TResponse>>().Reverse())
            {
                //Se copia 'pipeline' en una variable local 'next' para evitar problemas
                //de captura de variable dentro de la expresión lambda
                var next = pipeline;
                pipeline = () => behavior.Handle(typedRequest, next, ct);
            }
            //Dispara la cadena completa desde el primer behavior hasta el handler
            return pipeline();
        }
    }
}