using LuniShop.Module.Products.Core.Domain.Models;
using LuniShop.Shared.Abstractions.Results;

namespace LuniShop.Module.Products.Core.Application.Services;

public interface ICategoryQueryService
{
    Task<PagedResult<Category>> GetNonTrackingCategoriesAsync(int pageSize, int currentPage, string? sortOrder, IList<Guid>? categoriesIds, CancellationToken ct = default);
    Task<Result<Category>> GetNonTrackingCategoryByIdAsync(Guid id, CancellationToken ct = default);
}
