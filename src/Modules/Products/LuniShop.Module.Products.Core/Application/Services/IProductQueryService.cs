using LuniShop.Module.Products.Core.Domain.Models;
using LuniShop.Shared.Abstractions.Results;

namespace LuniShop.Module.Products.Core.Application.Services;

public interface IProductQueryService
{
    Task<PagedResult<Product>> GetNonTrackingProductsAsync(int pageSize, int currentPage, string? sortColumn, string? sortOrder, IList<Guid>? categoriesIds, CancellationToken ct = default);
    Task<Result<Product>> GetNonTrackingProductByIdAsync(Guid id, CancellationToken ct = default);
}
