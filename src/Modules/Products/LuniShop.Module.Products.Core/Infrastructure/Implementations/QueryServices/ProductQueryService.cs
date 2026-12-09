using LuniShop.Module.Products.Core.Application.Services;
using LuniShop.Module.Products.Core.Domain.Models;
using LuniShop.Module.Products.Core.Infrastructure.Context;
using LuniShop.Shared.Abstractions.Results;
using Microsoft.EntityFrameworkCore;

namespace LuniShop.Module.Products.Core.Infrastructure.Implementations.QueryServices;

public class ProductQueryService : IProductQueryService
{
    private readonly AppDbContext _context;
    public ProductQueryService(AppDbContext context)
    {
        _context = context;
    }
    public async Task<Result<Product>> GetNonTrackingProductByIdAsync(Guid id, CancellationToken ct = default)
    {
        var existingProduct = await _context
            .Products
            .AsNoTracking()
            .SingleOrDefaultAsync(x => x.Id == id, ct);

        if (existingProduct is not null)
            return ResultFactory.Success(existingProduct);

        return ResultFactory.Failure<Product>($"Product with Id: {id} was not found.");
    }

    public async Task<PagedResult<Product>> GetNonTrackingProductsAsync(int pageSize, int currentPage, CancellationToken ct = default)
    {
        var products = await _context // TODO: I need to think about taking the logic here to another service
            .Products
            .AsNoTracking()
            .OrderBy(x => x.Name)
            .Skip((currentPage - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        var totalProductsCount = await _context
            .Products
            .AsNoTracking()
            .CountAsync(ct);

        return PagedResultFactory.Create(products, pageSize, currentPage, totalProductsCount);
    }
}
