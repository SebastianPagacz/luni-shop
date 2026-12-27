using LuniShop.Module.Cart.Domain.Models;
using LuniShop.Module.Cart.Infrastructure.context;
using LuniShop.Shared.Abstractions.Persistence;
using LuniShop.Shared.Abstractions.Results;
using Microsoft.EntityFrameworkCore;

namespace LuniShop.Module.Cart.Infrastructure.Repository;

public class CartRepository : IRepository<ShoppingCart>
{
    private readonly CartDbContext _context;
    public CartRepository(CartDbContext context)
    {
        _context = context;
    }
    public void Add(ShoppingCart item)
    {
        _context.Add(item);
    }

    public async Task CommitAsync(CancellationToken ct = default)
    {
        await _context.SaveChangesAsync(ct);
    }

    public async Task<PagedResult<ShoppingCart>> GetAsync(int pageSize, int currentPage, CancellationToken ct = default)
    {
        var validatedPageSize = pageSize;
        if (validatedPageSize <= 0 || validatedPageSize > 50)
        {
            validatedPageSize = 50;
        }

        var validatedCurrentPage = currentPage > 0 ? currentPage : 1;


        var carts = await _context.ShoppingCarts
            .OrderBy(x => x.Id)
            .Skip(validatedPageSize * (validatedCurrentPage - 1))
            .Take(validatedPageSize)
            .ToListAsync(ct);

        var totalCount = await _context.ShoppingCarts
            .CountAsync(ct);

        return PagedResultFactory.Create(carts, validatedPageSize, validatedCurrentPage, totalCount);
    }

    public async Task<Result<ShoppingCart>> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var existingCart = await _context.ShoppingCarts.Include(x => x.CartItems).SingleOrDefaultAsync(x => x.Id == id, ct);

        if (existingCart is null)
        {
            return ResultFactory.Failure<ShoppingCart>($"Product with Id: {id} was not found.");
        }

        return ResultFactory.Success(existingCart);
    }
}
