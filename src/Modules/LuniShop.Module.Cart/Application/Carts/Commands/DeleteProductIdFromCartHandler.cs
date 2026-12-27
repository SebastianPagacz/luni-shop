using LuniShop.Module.Cart.Domain.Models;
using LuniShop.Shared.Abstractions.Mediator.Commands;
using LuniShop.Shared.Abstractions.Persistence;
using LuniShop.Shared.Abstractions.Results;

namespace LuniShop.Module.Cart.Application.Carts.Commands;

public class DeleteProductIdFromCartHandler : ICommandHandler<DeleteProductIdFromCartCommand, Result<ShoppingCart>>
{
    private readonly IRepository<ShoppingCart> _repository;
    public DeleteProductIdFromCartHandler(IRepository<ShoppingCart> repository)
    {
        _repository = repository;
    }
    public async Task<Result<ShoppingCart>> HandleAsync(DeleteProductIdFromCartCommand command, CancellationToken ct = default)
    {
        var existingCartResult = await _repository.GetByIdAsync(command.CartId, ct);

        if (existingCartResult.IsSuccess && existingCartResult.Value.ProductIdsAndQuantities.Count > 0)
        {
            foreach (var item in command.ProductIds)
            {
                existingCartResult.Value.DeleteProductId(item);
            }

            await _repository.CommitAsync(ct);
            return ResultFactory.Success(existingCartResult.Value);
        }
        return ResultFactory.Failure<ShoppingCart>("Cart was not found or ProductsIds were empty");
    }
}
