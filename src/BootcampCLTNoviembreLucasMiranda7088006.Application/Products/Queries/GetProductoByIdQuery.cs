using BootcampCLTNoviembreLucasMiranda7088006.Application.Abstractions.Data;
using BootcampCLTNoviembreLucasMiranda7088006.Application.Abstractions.Messaging;

namespace BootcampCLTNoviembreLucasMiranda7088006.Application.Products.Queries;

public sealed record GetProductByIdQuery(int Id) : IQuery<ProductResponse?>;

internal sealed class GetProductByIdQueryHandler(IProductsReadStore readStore)
    : IQueryHandler<GetProductByIdQuery, ProductResponse?>
{
    public async Task<ProductResponse?> Handle(GetProductByIdQuery query, CancellationToken ct) =>
        await readStore.GetByIdAsync(query.Id, ct);
}