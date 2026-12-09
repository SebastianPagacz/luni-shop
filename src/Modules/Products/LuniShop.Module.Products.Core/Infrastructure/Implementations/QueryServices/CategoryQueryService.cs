using System.Data;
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
    public async Task<PagedResult<Category>> GetNonTrackingCategoriesAsync(int pageSize, int currentPage, CancellationToken ct = default)
    {
        var categories = await _context
            .Categories
            .AsNoTracking()
            .Skip((currentPage - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        var totalCount = await _context
            .Categories
            .AsNoTracking()
            .CountAsync(ct);

        return PagedResultFactory.Create(categories, pageSize, currentPage, totalCount);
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
