using LuniShop.Module.Products.Core.Domain.Models;
using LuniShop.Shared.Abstractions.Mediator.Queries;
using LuniShop.Shared.Abstractions.Results;

namespace LuniShop.Module.Products.Core.Application.Products.Queries;

internal sealed record GetProductsQuery(int PageSize, int CurrentPage) : IQuery<PagedResult<Product>>;
