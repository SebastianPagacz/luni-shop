using LuniShop.Module.Cart.Domain.Models;
using LuniShop.Shared.Abstractions.Mediator.Queries;
using LuniShop.Shared.Abstractions.Results;

namespace LuniShop.Module.Cart.Application.Carts.Queries;

public record GetCartByIdQuery(Guid Id) : IQuery<Result<ShoppingCart>>;
