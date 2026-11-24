namespace BootcampCLTNoviembre.CleanArchitecture.Cqrs.Application.Abstractions
{
    /// <summary>
    /// Contrato para clases que ejecutan un comando(crear, actualizar o borrar) y devuelve un resultado
    /// </summary>
    /// <typeparam name="TCommand">El tipo de comando que llega(por ejemplo CreateProductCommand)</typeparam>
    /// <typeparam name="TResult">Es el tipo de dato que devuelve al terminar (por ejemplo, Guid con el ID creado,
    /// un bool, un DTO o un objeto de resultado/error)
    /// </typeparam>
    public interface ICommandHandler<in TCommand, TResult>
    {
        //Ejecuta el comando y devuelve el resultado
        Task<TResult> HandleAsync(TCommand command, CancellationToken cancellationToken = default);
    }
    /// <summary>
    /// Contrato para clases que ejecutan una consulta (leer datos) devuelven un resultado
    /// </summary>
    /// <typeparam name="TQuery">El tipo de la consulta de entrada (ejempl, GetProductByIdQuery)</typeparam>
    /// <typeparam name="TResult">El tipo de loque devuelve la lectura(por ejemplo, ProductDto? o 
    /// IReadOnlyList<ProductDto>)</typeparam>
    
    public interface IQueryHandler<in TQuery, TResult>
    {
        /// <summary>
        /// Ejecuta la consulta y devuelve los datos encontrados
        /// </summary>
        /// <param name="query"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        Task<TResult> HandleAsync(TQuery query, CancellationToken cancellationToken = default);
    }
}
