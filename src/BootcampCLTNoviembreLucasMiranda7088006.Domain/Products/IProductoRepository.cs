namespace BootcampCLTNoviembreLucasMiranda7088006.Domain.Products;
/// <summary>
/// Contrato "Interfaz" que define que operaciones de base de datos necesita un Producto,
/// sin importar que motor de BD se use por debajo
/// </summary>
public interface IProductRepository
{
    //Busca un producto por su Id de firna asincrona, devuelve null sino  existe
    Task<Product?> GetByIdAsync(int id, CancellationToken ct = default);
    //Verifica que no exista otro producto con el mismo nombre
    //"excludeId" permite ignorar al propio producto cuando se está editando, sin excludeId el sistema
    //pensaria que está repitiendo y daría error
    Task EnsureUniqueNameAsync(string name, int? excludeId = null, CancellationToken ct = default);
    //Prepara un producto nuevo para ser guardado
    void Add(Product product);
    //Marca un producto existente para ser eliminado
    void Remove(Product product);
}
//Contrato de unidad de trabajo para confirmar todos los cambios 
//pendientes en bloque
public interface IUnitOfWork
{
    /// <summary>
    /// Guarda los cambios en la base de datos y devuelve la cantidad de filas afectadas
    /// </summary>
    /// <param name="ct"></param>
    /// <returns></returns>
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}