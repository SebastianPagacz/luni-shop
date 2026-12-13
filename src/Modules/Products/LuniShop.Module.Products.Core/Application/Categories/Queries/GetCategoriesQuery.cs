using LuniShop.Module.Products.Core.Domain.Models;
using LuniShop.Shared.Abstractions.Mediator.Queries;
using LuniShop.Shared.Abstractions.Results;

namespace LuniShop.Module.Products.Core.Application.Categories.Queries;

public record GetCategoriesQuery(int PageSize, int CurrentPage, string? SortOrder, IList<Guid>? CategoryId) : IQuery<PagedResult<Category>>;
