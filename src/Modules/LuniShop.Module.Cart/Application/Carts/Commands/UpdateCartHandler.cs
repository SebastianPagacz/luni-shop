using LuniShop.Module.Cart.Domain.Models;
using LuniShop.Shared.Abstractions.Mediator.Commands;
using LuniShop.Shared.Abstractions.Persistence;
using LuniShop.Shared.Abstractions.Results;

namespace LuniShop.Module.Cart.Application.Carts.Commands;

public class UpdateCartHandler : ICommandHandler<UpdateCartCommand, Result<ShoppingCart>>
{
    private readonly IRepository<ShoppingCart> _repository;
    public UpdateCartHandler(IRepository<ShoppingCart> repository)
    {
        _repository = repository;
    }
    public async Task<Result<ShoppingCart>> HandleAsync(UpdateCartCommand command, CancellationToken ct = default)
    {
        var existingCartResult = await _repository.GetByIdAsync(command.Id, ct);

        if (existingCartResult.IsSuccess)
        {
            existingCartResult.Value.UpdateCart(command.ProductIdsAndQuantities);
            await _repository.CommitAsync(ct);

            return ResultFactory.Success(existingCartResult.Value);
        }

        var newCartResult = ShoppingCart.CreateCart();

        if (newCartResult.IsSuccess)
        {
            newCartResult.Value.AddProductIdsAndQuantities(command.ProductIdsAndQuantities);

            _repository.Add(newCartResult.Value);
            await _repository.CommitAsync(ct);

            return ResultFactory.Success(newCartResult.Value);
        }

        return ResultFactory.Failure<ShoppingCart>($"Could not find cart with Id: {command.Id}.");
    }
}
