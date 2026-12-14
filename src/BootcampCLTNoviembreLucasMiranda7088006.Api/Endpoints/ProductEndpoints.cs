using BootcampCLTNoviembreLucasMiranda7088006.Application.Abstractions.Messaging;
using BootcampCLTNoviembreLucasMiranda7088006.Application.Products;
using BootcampCLTNoviembreLucasMiranda7088006.Application.Products.Commands.CreateProduct;
using BootcampCLTNoviembreLucasMiranda7088006.Application.Products.Commands.DeleteProduct;
using BootcampCLTNoviembreLucasMiranda7088006.Application.Products.Commands.PatchProduct;
using BootcampCLTNoviembreLucasMiranda7088006.Application.Products.Commands.UpdateProduct;
using BootcampCLTNoviembreLucasMiranda7088006.Application.Products.Queries;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Http.HttpResults;

namespace BootcampCLTNoviembreLucasMiranda7088006.Api.Endpoints;
//DTO del cuerpo JSON para PUT: reemplazo completo de campos requeridos
public sealed record UpdateProductRequest(string Name, string? Description, decimal Price, int Stock);
//DTO del cuerpo JSON para PATCH: campos opcionales/anulables
public sealed record PatchProductRequest(string? Name, string? Description, decimal? Price, int? Stock);

public static class ProductEndpoints
{
    //Registra todas las rutas HTTP de productos sobre la aplicación
    public static IEndpointRouteBuilder MapProductEndpoints(this IEndpointRouteBuilder app)
    {
        //Agrupa rutas bajo "/v1/api/products" y etiqueta en OpenAPI
        var group = app.MapGroup("/v1/api/products").WithTags("Products");
        // GET /v1/api/products?search=...-> lista productos (200 OK)
        group.MapGet("/", async (string? search, ISender sender, CancellationToken ct) =>
                TypedResults.Ok(await sender.Send(new GetAllProductsQuery(search), ct)))
            .WithName("GetProducts")
            .WithSummary("Lista todos los productos.");
        //GET /v1/api/products/{id:int} -> busca por id; devuelve 200 o 404
        group.MapGet("/{id:int}", async Task<Results<Ok<ProductResponse>, NotFound>> (int id, ISender sender, CancellationToken ct) =>
        {
            var product = await sender.Send(new GetProductByIdQuery(id), ct);
            return product is null ? TypedResults.NotFound() : TypedResults.Ok(product);
        })
            .WithName("GetProductById")
            .WithSummary("Obtiene un producto por id.")
            .ProducesProblem(StatusCodes.Status404NotFound);
        // POST /v1/api/products -> crea producto y responde 201 Created
        //apuntando a la ruta nombrada "GetProductById"
        group.MapPost("/", async (CreateProductCommand command, ISender sender, CancellationToken ct) =>
        {
            var product = await sender.Send(command, ct);
            return TypedResults.CreatedAtRoute(product, "GetProductById", new { id = product.Id });
        })
            .WithName("CreateProduct")
            .WithSummary("Crea un producto.")
            .ProducesValidationProblem();
        //PUT /v1/api/products/{id:int}-> combina ruta (id) + body y 
        //envía UpdateProductCommand, reponde 200 OK
        group.MapPut("/{id:int}", async Task<Results<Ok<ProductResponse>, NotFound>> (
            int id,
            UpdateProductRequest body,
            ISender sender,
            CancellationToken ct) =>
        {
            var updated = await sender.Send(
                new UpdateProductCommand(id, body.Name, body.Description, body.Price, body.Stock), ct);
            return TypedResults.Ok(updated);
        })
            .WithName("UpdateProduct")
            .WithSummary("Reemplaza todos los datos de un producto.")
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status404NotFound);
        //PATCH /v1/api/products/{id:int} -> envía PatchProductCommand con 
        //los campos presentes en el JSON, responde 200 OK
        group.MapPatch("/{id:int}", async Task<Results<Ok<ProductResponse>, NotFound>> (
            int id,
            PatchProductRequest body,
            ISender sender,
            CancellationToken ct) =>
        {
            var updated = await sender.Send(
                new PatchProductCommand(id, body.Name, body.Description, body.Price, body.Stock), ct);
            return TypedResults.Ok(updated);
        })
            .WithName("PatchProduct")
            .WithSummary("Modifica solo los campos enviados.")
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status404NotFound);
        //DELETE /v1/api/products/{id:int} -> elimina y devuelve 204
        group.MapDelete("/{id:int}", async Task<Results<NoContent, NotFound>> (int id, ISender sender, CancellationToken ct) =>
        {
            await sender.Send(new DeleteProductCommand(id), ct);
            return TypedResults.NoContent();
        })
            .WithName("DeleteProduct")
            .WithSummary("Elimina un producto.")
            .ProducesProblem(StatusCodes.Status404NotFound);

        return app;
    }
}