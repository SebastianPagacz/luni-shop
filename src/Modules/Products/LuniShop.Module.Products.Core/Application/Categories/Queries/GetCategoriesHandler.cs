using LuniShop.Module.Products.Core.Application.Services;
using LuniShop.Module.Products.Core.Domain.Models;
using LuniShop.Shared.Abstractions.Mediator.Queries;
using LuniShop.Shared.Abstractions.Results;

namespace LuniShop.Module.Products.Core.Application.Categories.Queries;

public class GetCategoriesHandler : IQueryHandler<GetCategoriesQuery, PagedResult<Category>>
{
    private readonly ICategoryQueryService _queryService;
    public GetCategoriesHandler(ICategoryQueryService queryService)
    {
        _queryService = queryService;
    }
    public async Task<PagedResult<Category>> HandleAsync(GetCategoriesQuery query, CancellationToken ct = default)
    {
        if (query.PageSize <= 0 || query.CurrentPage <= 0)
            return PagedResultFactory.Create(Array.Empty<Category>(), 0, 0, 0);

        return await _queryService.GetNonTrackingCategoriesAsync(query.PageSize, query.CurrentPage, query.SortOrder, query.CategoryId, ct);
    }
}
