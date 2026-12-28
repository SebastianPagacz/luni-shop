using LuniShop.Module.Cart.Domain.Models;
using LuniShop.Module.Cart.Domain.Primitives;
using LuniShop.Shared.Abstractions.Mediator.Commands;
using LuniShop.Shared.Abstractions.Results;

namespace LuniShop.Module.Cart.Application.Carts.Commands;

public record UpdateCartCommand(Guid Id, IList<ShoppingCartItem> CartItems) : ICommand<Result<ShoppingCart>>;
