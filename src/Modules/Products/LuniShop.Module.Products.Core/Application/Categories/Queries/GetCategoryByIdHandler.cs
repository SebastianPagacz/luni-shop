using LuniShop.Module.Products.Core.Domain.Models;
using LuniShop.Module.Products.Core.Infrastructure.Context;
using LuniShop.Shared.Abstractions.Mediator.Queries;
using LuniShop.Shared.Abstractions.Results;
using Microsoft.EntityFrameworkCore;

namespace LuniShop.Module.Products.Core.Application.Categories.Queries;

public class GetCategoryByIdHandler : IQueryHandler<GetCategoryByIdQuery, Result<Category>>
{
    private readonly AppDbContext _context;
    public GetCategoryByIdHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Result<Category>> HandleAsync(GetCategoryByIdQuery query, CancellationToken ct = default)
    {
        var category = await _context
            .Categories
            .AsNoTracking()
            .SingleOrDefaultAsync(x => x.Id == query.Id, ct);

        if (category is null)
            return ResultFactory.Failure<Category>($"Category with Id: {query.Id} was not found.");

        return ResultFactory.Success(category);
    }
}
