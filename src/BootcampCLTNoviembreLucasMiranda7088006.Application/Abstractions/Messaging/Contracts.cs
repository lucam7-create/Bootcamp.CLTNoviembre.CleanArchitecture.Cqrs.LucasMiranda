namespace BootcampCLTNoviembreLucasMiranda7088006.Application.Abstractions.Messaging;

// Interfaz base para cualquier petición (Command o Query) que devuelve una respuesta de tipo TResponse.
// 'out TResponse' indica covarianza en el tipo de salida.
public interface IRequest<out TResponse> { }

// Representa un Command (operación que modifica estado) que retorna TResponse.
public interface ICommand<out TResponse> : IRequest<TResponse> { }

// Representa una Query (operación de lectura) que retorna TResponse.
public interface IQuery<out TResponse> : IRequest<TResponse> { }

// Contrato genérico para un manejador que procesa TRequest y devuelve Task<TResponse>.
// 'in TRequest' indica contravarianza en la entrada.
public interface IRequestHandler<in TRequest, TResponse> where TRequest : IRequest<TResponse>
{
    // Ejecuta la lógica del request de forma asíncrona respetando el CancellationToken.
    Task<TResponse> Handle(TRequest request, CancellationToken ct);
}

// Especialización de IRequestHandler para Commands.
public interface ICommandHandler<in TCommand, TResponse> : IRequestHandler<TCommand, TResponse>
    where TCommand : ICommand<TResponse>;

// Especialización de IRequestHandler para Queries.
public interface IQueryHandler<in TQuery, TResponse> : IRequestHandler<TQuery, TResponse>
    where TQuery : IQuery<TResponse>;

// Delegado que representa el siguiente paso en la cadena de ejecución (otro behavior o el handler final).
public delegate Task<TResponse> RequestHandlerDelegate<TResponse>();

// Comportamiento transversal (middleware de aplicación) que envuelve la ejecución de un request.
public interface IPipelineBehavior<in TRequest, TResponse> where TRequest : IRequest<TResponse>
{
    // Intercepta el request, puede ejecutar lógica antes/después de llamar a 'next()' y devuelve TResponse.
    Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken ct);
}

// Interfaz del despachador que envía un IRequest y obtiene su respuesta.
public interface ISender
{
    // Envía un request al pipeline y su handler correspondiente.
    Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken ct = default);
}

// Tipo vacío inmutable (record struct) usado cuando un comando no necesita devolver un dato útil.
public readonly record struct Unit
{
    // Instancia única por defecto de Unit.
    public static readonly Unit Value = new();
}