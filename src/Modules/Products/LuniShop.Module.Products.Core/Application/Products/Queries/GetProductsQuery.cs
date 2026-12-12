using LuniShop.Module.Products.Core.Domain.Models;
using LuniShop.Shared.Abstractions.Mediator.Queries;
using LuniShop.Shared.Abstractions.Results;

namespace LuniShop.Module.Products.Core.Application.Products.Queries;

public sealed record GetProductsQuery(int PageSize, int CurrentPage, string? SortColumn, string? SortOrder, IList<Guid>? CategoriesIds) : IQuery<PagedResult<Product>>; // Musze przemyslec czy to moze zostac public czy jednka internal?
