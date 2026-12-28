using LuniShop.Module.Cart.Domain.Primitives;
using LuniShop.Shared.Abstractions.Results;

namespace LuniShop.Module.Cart.Domain.Models;

public class ShoppingCart
{
    public Guid Id { get; init; }
    public IReadOnlyCollection<ShoppingCartItem> CartItems => _cartItems.AsReadOnly();
    private readonly List<ShoppingCartItem> _cartItems = new List<ShoppingCartItem>();
    public bool IsDeleted { get; private set; }
    // To be added sessionId or userId this class is only a blueprint

    private ShoppingCart() { }

    public static Result<ShoppingCart> CreateCart() => ResultFactory.Success(new ShoppingCart());

    public void AddCartItems(IList<ShoppingCartItem> cartItems)
    {
        foreach(var item in cartItems)
        {
            AddAbsentCartItems(item);
        }
    }
    public Result<ShoppingCart> UpdateCart(IList<ShoppingCartItem> cartItems)
    {
        foreach(var item in cartItems)
        {
            var addResult = AddAbsentCartItems(item);
            if (addResult is false && item.Quantitiy > 0)
            {
                var existingItem = _cartItems.FirstOrDefault(x => x.ProductId == item.ProductId);

                if (existingItem is not null)
                {
                    _cartItems.Remove(existingItem);
                    _cartItems.Add(new ShoppingCartItem{ ProductId = existingItem.ProductId, Quantitiy = item.Quantitiy });
                }
            }
        }

        return ResultFactory.Success(this);
    }
    public Result<ShoppingCart> DeleteProductId(Guid productId)
    {
        ShoppingCartItem? productToDelete = _cartItems.SingleOrDefault(x => x.ProductId == productId);

        if(productToDelete is not null && productToDelete.ProductId != Guid.Empty)
        {
            _cartItems.Remove(productToDelete);
            return ResultFactory.Success(this);
        }

        return ResultFactory.Failure<ShoppingCart>($"Cart item with Id: {productId} was not found.");
    }

    private bool AddAbsentCartItems(ShoppingCartItem cartItem)
    {
        if (!_cartItems.Any(x => x.ProductId.Equals(cartItem.ProductId)) && cartItem.Quantitiy > 0)
        {
            _cartItems.Add(cartItem);
            return true;
        }

        return false;
    }
}
