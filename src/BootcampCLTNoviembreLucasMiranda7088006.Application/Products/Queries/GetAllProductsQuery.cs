using BootcampCLTNoviembreLucasMiranda7088006.Application.Abstractions.Data;
using BootcampCLTNoviembreLucasMiranda7088006.Application.Abstractions.Messaging;

namespace BootcampCLTNoviembreLucasMiranda7088006.Application.Products.Queries;

public sealed record GetAllProductsQuery(string? Search = null) : IQuery<IReadOnlyList<ProductResponse>>;

internal sealed class GetAllProductsQueryHandler(IProductsReadStore readStore)
    : IQueryHandler<GetAllProductsQuery, IReadOnlyList<ProductResponse>>
{
    public async Task<IReadOnlyList<ProductResponse>> Handle(GetAllProductsQuery query, CancellationToken ct) =>
        await readStore.ListAsync(query.Search, ct);
}