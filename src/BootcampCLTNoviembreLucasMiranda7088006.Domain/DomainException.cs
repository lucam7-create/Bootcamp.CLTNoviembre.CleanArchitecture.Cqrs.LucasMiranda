namespace BootcampCLTNoviembreLucasMiranda7088006.Domain;

/// <summary>
/// Exepcion personalizada que se lanza cuando se viola una regla del negocio
/// Recibe "message" en el contructor primario y se lo pasa a la clase base Exception
/// </summary>
/// <param name="message"></param>
public class DomainException(string message) : Exception(message);