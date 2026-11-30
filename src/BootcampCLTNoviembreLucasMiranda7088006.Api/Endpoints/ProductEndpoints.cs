using BootcampCLTNoviembre.CleanArchitecture.Cqrs.Application.Abstractions;
using BootcampCLTNoviembre.CleanArchitecture.Cqrs.Application.DTOs;
using BootcampCLTNoviembre.CleanArchitecture.Cqrs.Application.Products.Commands;
using BootcampCLTNoviembre.CleanArchitecture.Cqrs.Application.Products.Queries;
using System.Runtime.CompilerServices;


namespace BootcampCLTNoviembre.CleanArchitecture.Cqrs.Api.Endpoints;
/// <summary>
/// Define los endpoints de Minimal API para el CRUD de productos
/// </summary>
public static class ProductEndpoints
{
    /// <summary>
    /// Registra todas las rutas de productos bajo /api/products
    /// </summary>
    /// <param name="app"></param>
    /// <returns></returns>
    public static IEndpointRouteBuilder MapProductEndpoints (this IEndpointRouteBuilder app)
    {
        //Agrupa todas las rutas de este archivo bajo "/api/products" y les pone la etiqueta "Products".
        var group = app.MapGroup("/api/products")
            .WithTags("Products");
        //GET /api/products -> Trae todos lo productos.

        group.MapGet("/", async (
            //Recibe el handler que busca la lista de productos
            IQueryHandler<GetAllProductsQuery, IReadOnlyList<ProductDto>> handler,
            //Permite cancelar la operación si el cliente corta la conexión
            CancellationToken cancellationToken) =>
        {
            //Pide toods los productos a la capa aplicación
            var products = await handler.HandleAsync(new GetAllProductsQuery(), cancellationToken);
            //Responde 200 OK con la lista de productos
            return Results.Ok(products);
        })
            //Nombre interno y de documentación para esta ruta
            .WithName("GetAllProducts")
            //Texto breve que se muesnta en OpenApi / Scalar
            .WithSummary("Obtiene todos los productos");

        //----------------------------------------------------------
        //----------------------------------------------------------

        //GET /api/products/{id} -> Busca un producto por su ID numérico
        group.MapGet("/{id:int}", async (
            //Toma el ID de la URL y exige que sea un número entero
            int id,
            //Recibe el handler que busca un producto por ID
            IQueryHandler<GetProductByIdQuery, ProductDto> handler,
            //Token pro si se cancela la petición
            CancellationToken cancellationToken) =>
        {
            //Busca el producto con ese ID
            var product = await handler.HandleAsync(new GetProductByIdQuery(id), cancellationToken);
            //Si no existe devuelve 404 Not Found; si existe devuelve 200 Ok con el producto
            return product is null ? Results.NotFound() : Results.Ok(product);
        })
            //Nombre de la ruta(tambien se usa en CreatedAtRoute al crear  un producto)
            .WithName("GetProductById")
            //Texto descriptivo para OpenAPI / Scalar
            .WithSummary("Obtiene un producto por su Id entero");

        //----------------------------------------------------------
        //----------------------------------------------------------
        //Post /api/products -> Crea un producto nuevo
        group.MapPost("/", async (
            //Toma los datos del JSON enviado en el cuerpo de la petición
            CreateProductCommand command,
            //Recibe el handler que valida y guarda el producto nuevo
            ICommandHandler<CreateProductCommand, ProductDto> handler,
            //Token por si se cancela la peticion
            CancellationToken cancellationToken) =>
        {
            try
            {
                //Crea el producto y obtiene el resultado ya guardado
                var created = await handler.HandleAsync(command, cancellationToken);
                //Devuelve 201 Created junto con el producto creado y la URL para consultarlo
                return Results.CreatedAtRoute("GetProductById", new { id = created.Id }, created);
            }
            //Si faltan datos válidos o el nombre ya existe
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
            {
                //Devuelve 400 Bad Request con el mensaje de error
                return Results.BadRequest(new { error = ex.Message });
            }
        })
            //Nombre de la ruta en OpenApi / Scalar
            .WithName("CreatedProduc")
            //Texto descriptivo para OpenApi / Scalar
            .WithSummary("Crea un nuevo producto");
        //----------------------------------------------------------
        //----------------------------------------------------------
        //PUT /api/products/{id} -> Edita un producto que ya existe
        group.MapPut("/{id:int}", async (
            //Toma el ID de la URL
            int id,
            //Toma los nuevos datos del producto desde el cuerpo JSON
            UpdateProductCommand command,
            //Recibe el handler que actualiza el producto
            ICommandHandler<UpdateProductCommand, bool> handler,
            //Token por si se cancela la petición
            CancellationToken cancellationToken) =>
        {
            //Revisa que el ID de la URL sea iugal al ID que viene dentro del JSON
            if (id != command.Id)
                //Si no coinceden, devuelve 400 Bad Request
                return Results.BadRequest(new
                {
                    error = "El ID de la ruta no coincide con el Id del cuerpo"
                });
            try
            {
                //Intenta actualizar el producto
                var updated = await handler.HandleAsync(command, cancellationToken);
                //Si se actualizó devuelve 204 No Content; si no existia el ID devuelve 404 Not Found
                return updated ? Results.NoContent() : Results.NotFound();
            }
            //Si hay algún dato invalido o nombre repetido en otro producto, entra acá
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
            {
                //Devuelve 400 Bad Request con el motivo del error
                return Results.BadRequest(new { error = ex.Message });
            }
        })
            //Nombre de la ruta en OpenApi / Scalar
            .WithName("UpdaterProduct")
            //Texto Descriptivo para OpenApi /Scalar
            .WithSummary("Actualiza un producto existene");
        //----------------------------------------------------------
        //----------------------------------------------------------
        //DELETE /api/products/{id}-> Borra un producto por su ID
        group.MapDelete("/{id:int}", async (
            //Toma el Id dle producto a eliminar desde la URL
            int id,
            //Recibe el handler que borra el producto
            ICommandHandler<DeleteProductCommand, bool> handler,
            //Token por si se cancela la petición
            CancellationToken cancellationToken) =>
        {
            //Intenta borrar el producto con ese ID
            var deleted = await handler.HandleAsync(new DeleteProductCommand(id), cancellationToken);
            //Si se borra devuelve 204 No Content : si no existía devuelve 404 Not Found
            return deleted ? Results.NoContent() : Results.NotFound();
        })
            //Nombre de la ruta en OpenApi / Scalar
            .WithName("DeleteProduct")
            //Texto Descriptivo para OpenApi/ Scalar
            .WithSummary("Elimina un producto pro su Id entero");
        //Devuelve la app para seguir encadenando configuración si hace falta
        return app;
    }
}