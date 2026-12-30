using LuniShop.Module.Cart.Domain.Models;
using LuniShop.Module.Cart.Domain.Primitives;
using LuniShop.Shared.Abstractions.Mediator.Commands;
using LuniShop.Shared.Abstractions.Persistence;
using LuniShop.Shared.Abstractions.Results;
using Products.Contracts.Abstractions;

namespace LuniShop.Module.Cart.Application.Carts.Commands;

public class UpdateCartHandler : ICommandHandler<UpdateCartCommand, Result<ShoppingCart>>
{
    private readonly IRepository<ShoppingCart> _repository;
    private readonly IProductCatalog _productCatalog;
    public UpdateCartHandler(IRepository<ShoppingCart> repository, IProductCatalog productCatalog)
    {
        _repository = repository;
        _productCatalog = productCatalog;
    }
    public async Task<Result<ShoppingCart>> HandleAsync(UpdateCartCommand command, CancellationToken ct = default)
    {
        var existingCartResult = await _repository.GetByIdAsync(command.Id, ct);
        IList<ShoppingCartItem> validatedShoppingCartItems = new List<ShoppingCartItem>();

        if (command.CartItems.Count > 0)
        {
            var productDtos = await _productCatalog
                .GetProductDtosByIdsAsync
                    (command.CartItems
                        .Select(x => x.ProductId)
                        .ToList(),
                    ct);

            var shoppingCartItems = productDtos.Select(x => new ShoppingCartItem
            {
                ProductId = x.ProductId,
                Quantity = x.Stock,
            }).ToList();

            validatedShoppingCartItems = shoppingCartItems
                .Where(x => x.Quantity >= command.CartItems.SingleOrDefault(y => y.ProductId == x.ProductId)!.Quantity)
                .Select(x =>
                new ShoppingCartItem
                {
                    ProductId = x.ProductId,
                    Quantity = command.CartItems.FirstOrDefault(y => y.ProductId == x.ProductId)!.Quantity,
                })
                .ToList(); // To musi informowac jezeli jakis produkt nie zotal dodany + moge to wydzielic do funkcji
        }

        if (existingCartResult.IsSuccess)
        {
            existingCartResult.Value.UpdateCart(validatedShoppingCartItems);
            await _repository.CommitAsync(ct);

            return ResultFactory.Success(existingCartResult.Value);
        }

        var newCartResult = ShoppingCart.CreateCart();

        if (newCartResult.IsSuccess)
        {
            newCartResult.Value.AddCartItems(validatedShoppingCartItems);

            _repository.Add(newCartResult.Value);
            await _repository.CommitAsync(ct);

            return ResultFactory.Success(newCartResult.Value);
        }

        return ResultFactory.Failure<ShoppingCart>($"Could not find cart with Id: {command.Id}.");
    }
}
