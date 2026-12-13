using System.Data;
using System.Globalization;
using LuniShop.Module.Products.Core.Application.Services;
using LuniShop.Module.Products.Core.Domain.Models;
using LuniShop.Module.Products.Core.Infrastructure.Context;
using LuniShop.Shared.Abstractions.Results;
using Microsoft.EntityFrameworkCore;

namespace LuniShop.Module.Products.Core.Infrastructure.Implementations.QueryServices;

public class CategoryQueryService : ICategoryQueryService
{
    private readonly AppDbContext _context;
    public CategoryQueryService(AppDbContext context)
    {
        _context = context;
    }
    public async Task<PagedResult<Category>> GetNonTrackingCategoriesAsync(
        int pageSize,
        int currentPage,
        string? sortOrder,
        IList<Guid>? categoriesIds,
        CancellationToken ct = default)
    {
        var categories = _context
            .Categories
            .AsNoTracking();

        if (!string.IsNullOrWhiteSpace(sortOrder) && sortOrder.ToLower(CultureInfo.CurrentCulture).Trim() == "descending")
        {
            categories = categories.OrderByDescending(x => x.Name);
        }
        else
        {
            categories = categories.OrderBy(x => x.Name);
        }

        if (categoriesIds is not null && categoriesIds.Count > 0) // Better performance than Any()
        {
            categories = categories.Where(category => categoriesIds.Any(id => id == category.Id));
        }

        var validatedPageSize = pageSize > 100 ? 100 : pageSize;

        var totalCount = await categories
            .AsNoTracking()
            .CountAsync(ct);

        var materializedCategories = await categories
            .Skip((currentPage - 1) * validatedPageSize)
            .Take(validatedPageSize)
            .ToListAsync(ct);

        return PagedResultFactory.Create(materializedCategories, validatedPageSize, currentPage, totalCount);
    }

    public async Task<Result<Category>> GetNonTrackingCategoryByIdAsync(Guid id, CancellationToken ct = default)
    {
        var category = await _context
            .Categories
            .AsNoTracking()
            .SingleOrDefaultAsync(x => x.Id == id, ct);

        if (category is not null)
            return ResultFactory.Success(category);

        return ResultFactory.Failure<Category>($"Category with Id: {id} was not found.");
    }
}
