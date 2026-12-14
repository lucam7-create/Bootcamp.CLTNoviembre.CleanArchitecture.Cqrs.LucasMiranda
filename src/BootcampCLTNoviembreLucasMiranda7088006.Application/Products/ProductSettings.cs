namespace BootcampCLTNoviembreLucasMiranda7088006.Application.Products;
/// <summary>
/// public sealed record define un tipo de dato imutable (no se puede heredar)
/// con una única propiedad posicional: MinimumStock (tipo int)
/// </summary>
/// <param name="MinimumStock"></param>
public sealed record ProductSettings(int MinimumStock)
{
    //Nombre de la sección en appsettings.json variables de entorno o ConfigMap
    //(por ejemplo, "ProductSettings:MinimumStock (de tipo int)")
    public const string SectionName = "ProductSettings";
    //Valor de respaldo (fallback) si no se encuentra configurado un MinimumStock explícito
    public const int DefaultMinimumStock = 1;
}