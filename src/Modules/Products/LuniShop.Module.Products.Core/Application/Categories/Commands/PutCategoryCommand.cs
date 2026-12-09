using LuniShop.Module.Products.Core.Domain.Models;
using LuniShop.Shared.Abstractions.Mediator.Commands;
using LuniShop.Shared.Abstractions.Results;

namespace LuniShop.Module.Products.Core.Application.Categories.Commands;

public record PutCategoryCommand(Guid? Id, string Name) : ICommand<Result<Category>>;
