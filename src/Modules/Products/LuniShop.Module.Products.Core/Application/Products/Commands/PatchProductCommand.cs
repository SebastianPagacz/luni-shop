using LuniShop.Module.Products.Core.Domain.Models;
using LuniShop.Shared.Abstractions.Mediator.Commands;
using LuniShop.Shared.Abstractions.Results;

namespace LuniShop.Module.Products.Core.Application.Products.Commands;

public record PatchProductCommand(Guid Id, string? Name, decimal? Price, int? Stock) : ICommand<Result<Product>>;
