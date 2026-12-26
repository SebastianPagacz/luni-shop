using LuniShop.Module.Cart.Domain.Models;
using LuniShop.Shared.Abstractions.Mediator.Commands;
using LuniShop.Shared.Abstractions.Results;

namespace LuniShop.Module.Cart.Application.Carts.Commands;

public record DeleteProductIdFromCartCommand(Guid CartId, IList<Guid> ProductIds) : ICommand<Result<ShoppingCart>>;
