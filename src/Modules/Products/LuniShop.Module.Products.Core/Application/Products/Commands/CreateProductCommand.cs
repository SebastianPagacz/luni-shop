using LuniShop.Module.Products.Core.Domain.Models;
using LuniShop.Module.Products.Core.Domain.Primitives;
using LuniShop.Shared.Abstractions.Mediator.Commands;
using LuniShop.Shared.Abstractions.Results;

namespace LuniShop.Module.Products.Core.Application.Products.Commands;

public sealed record CreateProductCommand(string Name, decimal Price, int Stock) : ICommand<Result<Product>>;
