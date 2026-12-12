using LuniShop.Module.Products.Core.Application.Services;
using LuniShop.Module.Products.Core.Domain.Models;
using LuniShop.Shared.Abstractions.Mediator.Queries;
using LuniShop.Shared.Abstractions.Results;

namespace LuniShop.Module.Products.Core.Application.Products.Queries;

public sealed class GetProductsHandler : IQueryHandler<GetProductsQuery, PagedResult<Product>>
{
    private readonly IProductQueryService _queryService;
    public GetProductsHandler(IProductQueryService queryService)
    {
        _queryService = queryService;
    }
    public async Task<PagedResult<Product>> HandleAsync(GetProductsQuery query, CancellationToken ct = default)
    {
        if (query.CurrentPage < 1 || query.PageSize < 1)
            return PagedResultFactory.Create(Array.Empty<Product>(), 0, 0, 0);

        return await _queryService.GetNonTrackingProductsAsync(query.PageSize, query.CurrentPage, query.SortColumn, query.SortOrder, query.CategoriesIds, ct);
    }
}
