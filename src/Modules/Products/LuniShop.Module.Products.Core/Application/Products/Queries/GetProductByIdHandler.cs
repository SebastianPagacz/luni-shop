using System;
using LuniShop.Module.Products.Core.Domain.Models;
using LuniShop.Module.Products.Core.Infrastructure.Context;
using LuniShop.Shared.Abstractions.Mediator.Queries;
using LuniShop.Shared.Abstractions.Results;
using Microsoft.EntityFrameworkCore;

namespace LuniShop.Module.Products.Core.Application.Products.Queries;

public class GetProductByIdHandler : IQueryHandler<GetProductByIdQuery, Result<Product>>
{
    private readonly AppDbContext _context;
    public GetProductByIdHandler(AppDbContext context)
    {
        _context = context;
    }
    public async Task<Result<Product>> HandleAsync(GetProductByIdQuery query, CancellationToken ct = default)
    {
        var existingProduct = await _context
            .Products
            .AsNoTracking()
            .SingleOrDefaultAsync(x => x.Id == query.Id, ct);

        if (existingProduct is not null)
            return ResultFactory.Success(existingProduct);

        return ResultFactory.Failure<Product>($"Product with id: {query.Id} was not found.");
    }
}
