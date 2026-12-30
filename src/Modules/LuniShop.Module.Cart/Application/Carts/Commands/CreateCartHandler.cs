using LuniShop.Module.Cart.Domain.Models;
using LuniShop.Module.Cart.Domain.Primitives;
using LuniShop.Shared.Abstractions.Mediator.Commands;
using LuniShop.Shared.Abstractions.Persistence;
using LuniShop.Shared.Abstractions.Results;
using Products.Contracts.Abstractions;

namespace LuniShop.Module.Cart.Application.Carts.Commands;

public class CreateCartHandler : ICommandHandler<CreateCartCommand, Result<ShoppingCart>>
{
    private readonly IRepository<ShoppingCart> _repository;
    private readonly IProductCatalog _productCatalog;
    public CreateCartHandler(IRepository<ShoppingCart> repository, IProductCatalog productCatalog)
    {
        _repository = repository;
        _productCatalog = productCatalog;
    }
    public async Task<Result<ShoppingCart>> HandleAsync(CreateCartCommand command, CancellationToken ct = default)
    {
        // Obecnie - nie mam id usera (mam sesje ale jeszcze nie zdecyowalem co bedzie uzywane)
        // wiec nie sprawdzam czy koszyk dla usera istnieje. Na kazdy request tworze nowy koszyk.
        // Oczekiwany refactor.
        var newCartResult = ShoppingCart.CreateCart();

        if (newCartResult.IsSuccess && command.CartItems is not null)
        {
            var readonlyProducts = await _productCatalog.GetProductDtosByIdsAsync(command.CartItems.Select(x => x.ProductId).ToList(), ct);
            var shoppingCartItems = readonlyProducts.Select(x => new ShoppingCartItem
            {
                ProductId = x.ProductId,
                Quantity = x.Stock, // To juz moze isc w requescie i z bazy moge wyciagac tylko jezeli stock sie zgadza
            }).ToList();

            var validatedShoppingCartItems = shoppingCartItems
                .Where(x => x.Quantity >= command.CartItems.SingleOrDefault(y => y.ProductId == x.ProductId)!.Quantity)
                .Select(x =>
                new ShoppingCartItem
                {
                    ProductId = x.ProductId,
                    Quantity = command.CartItems.FirstOrDefault(y => y.ProductId == x.ProductId)!.Quantity,
                })
                .ToList(); // To musi informowac jezeli jakis produkt nie zotal dodany + moge to wydzielic do funkcji

            newCartResult.Value.AddCartItems(validatedShoppingCartItems);
        }

        _repository.Add(newCartResult.Value!);
        await _repository.CommitAsync(ct);

        return ResultFactory.Success(newCartResult.Value!); // Zawsze sukces
    }
}
