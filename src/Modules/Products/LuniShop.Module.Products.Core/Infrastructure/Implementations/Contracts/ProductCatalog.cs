using System;
using LuniShop.Module.Products.Core.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
using Products.Contracts.Abstractions;
using Products.Contracts.Models;

namespace LuniShop.Module.Products.Core.Infrastructure.Implementations.Contracts;

public class ProductCatalog : IProductCatalog
{
    private readonly AppDbContext _context;
    public ProductCatalog(AppDbContext context)
    {
        _context = context;
    }
    public async Task<IReadOnlyCollection<ProductDto>> GetProductDtosByIdsAsync(IList<Guid> productIds, CancellationToken ct = default)
    {
        return await _context.Products
            .Where(x => productIds.Contains(x.Id))
            .Select(x => new ProductDto
            {
                ProductId = x.Id,
                Stock = x.Stock,
            })
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyCollection<ProductDto>> GetProductDtosByProductDtosAsync(IList<ProductDto> requestedProducts, CancellationToken ct = default)
    {
        var productIds = requestedProducts.Select(x => x.ProductId);

        var productDtos = await _context.Products // posprzatac nazwy
        .Where(x => productIds.Contains(x.Id))
        .Select(x => new ProductDto
        {
            ProductId = x.Id,
            Stock = x.Stock,
        })
        .ToListAsync(ct);

        return productDtos.Where(x => x.Stock >= requestedProducts.SingleOrDefault(y => y.ProductId == x.ProductId)!.Stock)
        .Select(x => new ProductDto
        {
            ProductId = x.ProductId,
            Stock = requestedProducts.FirstOrDefault(y => y.ProductId == x.ProductId)!.Stock,
        }).ToList();
    }
}
