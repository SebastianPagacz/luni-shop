using LuniShop.Module.Cart.Domain.Models;
using LuniShop.Shared.Abstractions.Mediator.Commands;
using LuniShop.Shared.Abstractions.Persistence;
using LuniShop.Shared.Abstractions.Results;

namespace LuniShop.Module.Cart.Application.Carts.Commands;

public class CreateCartHandler : ICommandHandler<CreateCartCommand, Result<ShoppingCart>>
{
    private readonly IRepository<ShoppingCart> _repository;
    public CreateCartHandler(IRepository<ShoppingCart> repository)
    {
        _repository = repository;
    }
    public async Task<Result<ShoppingCart>> HandleAsync(CreateCartCommand command, CancellationToken ct = default)
    {
        // Obecnie - nie mam id usera (mam sesje ale jeszcze nie zdecyowalem co bedzie uzywane)
        // wiec nie sprawdzam czy koszyk dla usera istnieje. Na kazdy request tworze nowy koszyk.
        // Oczekiwany refactor.
        var newCartResult = ShoppingCart.CreateCart();

        if (newCartResult.IsSuccess && command.ProductIdsAndQuantities is not null)
        {
            newCartResult.Value.AddProductIdsAndQuantities(command.ProductIdsAndQuantities);
        }

        _repository.Add(newCartResult.Value!);
        await _repository.CommitAsync(ct);

        return ResultFactory.Success(newCartResult.Value!); // Zawsze sukces
    }
}
