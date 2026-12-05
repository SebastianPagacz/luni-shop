using LuniShop.Module.Products.Core.Domain.Models;
using LuniShop.Module.Products.Core.Infrastructure.Context;
using LuniShop.Shared.Abstractions.Mediator.Queries;
using LuniShop.Shared.Abstractions.Results;
using Microsoft.EntityFrameworkCore;

namespace LuniShop.Module.Products.Core.Application.Categories.Queries;

public class GetCategoriesHandler : IQueryHandler<GetCategoriesQuery, PagedResult<Category>>
{
    private readonly AppDbContext _context;
    public GetCategoriesHandler(AppDbContext context)
    {
        _context = context;
    }
    public async Task<PagedResult<Category>> HandleAsync(GetCategoriesQuery query, CancellationToken ct = default)
    {
        var categories = await _context
            .Categories
            .AsNoTracking()
            .Skip((query.CurrentPage - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync(ct);

        var totalCount = await _context
            .Categories
            .AsNoTracking()
            .CountAsync(ct);

        return PagedResultFactory.Create(categories, query.PageSize, query.CurrentPage, totalCount);
    }
}
