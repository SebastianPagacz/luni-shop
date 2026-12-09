using LuniShop.Module.Products.Core.Application.Services;
using LuniShop.Module.Products.Core.Domain.Models;
using LuniShop.Shared.Abstractions.Mediator.Queries;
using LuniShop.Shared.Abstractions.Results;

namespace LuniShop.Module.Products.Core.Application.Products.Queries;

public class GetProductByIdHandler : IQueryHandler<GetProductByIdQuery, Result<Product>>
{
    private readonly IProductQueryService _queryService;
    public GetProductByIdHandler(IProductQueryService queryService)
    {
        _queryService = queryService;
    }
    public async Task<Result<Product>> HandleAsync(GetProductByIdQuery query, CancellationToken ct = default)
    {
        return await _queryService.GetNonTrackingProductByIdAsync(query.Id, ct);
    }
}
