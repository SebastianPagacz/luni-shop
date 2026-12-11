using System.Globalization;
using System.Linq.Expressions;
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

    public async Task<PagedResult<Product>> GetNonTrackingProductsAsync
    (int pageSize,
    int currentPage,
    string? sortColumn,
    string? sortOrder,
    CancellationToken ct = default)
    {
        var products = _context
            .Products
            .AsNoTracking();

        // Expression to typ dla strongly typed lambda
        // Func to delegat ktory przyjmuje Product a zwraca w tym przypadku obiekt, poniewaz typ Id to guid itp...
        Expression<Func<Product, object>> orderByKey = sortColumn?.ToLower(CultureInfo.CurrentCulture).Trim() switch
        {
            "id" => i => i.Id,
            "price" => i => i.Price.Amount,
            "stock" => i => i.Stock,
            _ => i => i.Name
        };

        if(!string.IsNullOrWhiteSpace(sortOrder) && sortOrder.ToLower(CultureInfo.CurrentCulture).Trim() == "descending")
        {
            products = products.OrderByDescending(orderByKey);
        }
        else
        {
            products = products.OrderBy(orderByKey);
        }

        var materializedProducts = await products
            .Skip((currentPage - 1) * pageSize)
            .Take(pageSize)
            .Include(x => x.Categories)
            .ToListAsync(ct);

        var totalProductsCount = await _context
            .Products
            .AsNoTracking()
            .CountAsync(ct);

        return PagedResultFactory.Create(materializedProducts, pageSize, currentPage, totalProductsCount);
    }
}
