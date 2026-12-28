namespace LuniShop.Module.Cart.Domain.Primitives;

public record ShoppingCartItem
{
    public Guid ProductId { get; init; }
    public int Quantitiy { get; init; }
}
