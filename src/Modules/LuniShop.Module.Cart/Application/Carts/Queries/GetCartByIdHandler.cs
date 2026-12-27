using LuniShop.Module.Cart.Domain.Models;
using LuniShop.Shared.Abstractions.Mediator.Queries;
using LuniShop.Shared.Abstractions.Persistence;
using LuniShop.Shared.Abstractions.Results;

namespace LuniShop.Module.Cart.Application.Carts.Queries;

public class GetCartByIdHandler : IQueryHandler<GetCartByIdQuery, Result<ShoppingCart>>
{
    private readonly IRepository<ShoppingCart> _repository; // na razie bedzie korzystal z repozytorium || ToDo: dodac cart service
    public GetCartByIdHandler(IRepository<ShoppingCart> repository)
    {
        _repository = repository;
    }
    public async Task<Result<ShoppingCart>> HandleAsync(GetCartByIdQuery query, CancellationToken ct = default)
    {
        var existingCartResult = await _repository.GetByIdAsync(query.Id, ct); // Na razie implementuje zwyklego CRUD'a - moze w przyszlosci jezeli nie zjade cartu stworze nowy? To dopiero po zmianie z Id na session/user-ID

        if (existingCartResult.IsSuccess)
        {
            return ResultFactory.Success(existingCartResult.Value);
        }

        return ResultFactory.Failure<ShoppingCart>($"Cart with Id: {query.Id} was not found.");
    }
}
