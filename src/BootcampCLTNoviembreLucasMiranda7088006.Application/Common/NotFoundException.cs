namespace BootcampCLTNoviembreLucasMiranda7088006.Application.Common;

/// <summary>
/// El recurso solicitado no existe HTTP 404
/// Define una exepción pública que hereda de System.Exception
/// Usa un contructor primario en C# que recibe 'message' y se lo pasa a Exception(message)
/// </summary>
/// <param name="message"></param>
public class NotFoundException(string message) : Exception(message)
{
    //Método de fábrica (factory method) estático para crear fácilmente
    //una NotFoundException con un mensaje estándar cuando no existe un producto
    public static NotFoundException Product(int id) => new($"No existe el producto {id}.");
}
