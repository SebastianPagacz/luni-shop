using LuniShop.Module.Cart.Domain.Models;
using LuniShop.Shared.Abstractions.Mediator.Commands;
using LuniShop.Shared.Abstractions.Results;
using Products.Contracts.Models;

namespace LuniShop.Module.Cart.Application.Carts.Commands;

public record CreateCartCommand(IList<ProductDto>? ProductDtos) : ICommand<Result<ShoppingCart>>;
