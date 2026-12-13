using System;
using LuniShop.Module.Products.Core.Domain.Models;
using LuniShop.Shared.Abstractions.Persistence;
using LuniShop.Shared.Abstractions.Results;

namespace LuniShop.Module.Products.Core.Domain.Repository;

public interface ICategoryRepository : IRepository<Category>
{
    Task<PagedResult<Category>> GetCategoriesByIds(int pageSize, int currentPage, IList<Guid> categoriesIds, CancellationToken ct);
}
