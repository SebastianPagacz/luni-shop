using LuniShop.Module.Products.Core.Domain.Models;
using LuniShop.Module.Products.Core.Infrastructure.Context;
using LuniShop.Shared.Abstractions.Mediator.Queries;
using LuniShop.Shared.Abstractions.Results;
using Microsoft.EntityFrameworkCore;

namespace LuniShop.Module.Products.Core.Application.Products.Queries;

internal sealed class GetProductsHandler : IQueryHandler<GetProductsQuery, PagedResult<Product>>
{
    private readonly AppDbContext _context;
    internal GetProductsHandler(AppDbContext context)
    {
        _context = context;
    }
    public async Task<PagedResult<Product>> HandleAsync(GetProductsQuery query, CancellationToken ct = default)
    {
        if (query.CurrentPage < 1 || query.PageSize < 1)
            return PagedResultFactory.Create(Array.Empty<Product>(), 0, 0, 0);

        var products = await _context // TODO: I need to think about taking the logic here to another service
            .Products
            .AsNoTracking()
            .OrderBy(x => x.Name)
            .Skip((query.CurrentPage - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync(ct);

        var totalProductsCount = await _context
            .Products
            .AsNoTracking()
            .CountAsync(ct);

        return PagedResultFactory.Create(products, query.PageSize, query.CurrentPage, totalProductsCount);
    }
}
