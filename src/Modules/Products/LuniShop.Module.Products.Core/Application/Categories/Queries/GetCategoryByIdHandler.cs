using LuniShop.Module.Products.Core.Application.Services;
using LuniShop.Module.Products.Core.Domain.Models;
using LuniShop.Module.Products.Core.Infrastructure.Context;
using LuniShop.Shared.Abstractions.Mediator.Queries;
using LuniShop.Shared.Abstractions.Results;
using Microsoft.EntityFrameworkCore;

namespace LuniShop.Module.Products.Core.Application.Categories.Queries;

public class GetCategoryByIdHandler : IQueryHandler<GetCategoryByIdQuery, Result<Category>>
{
    private readonly ICategoryQueryService _queryService;
    public GetCategoryByIdHandler(ICategoryQueryService queryService)
    {
        _queryService = queryService;
    }

    public async Task<Result<Category>> HandleAsync(GetCategoryByIdQuery query, CancellationToken ct = default)
    {
        return await _queryService.GetNonTrackingCategoryByIdAsync(query.Id, ct);
    }
}
