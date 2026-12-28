using Products.Contracts.Models;

namespace Products.Contracts.Abstractions;

public interface IProductCatalog
{
    Task<IReadOnlyCollection<ProductDto>> GetProductDtosByIdsAsync(IList<Guid> productIds, CancellationToken ct = default);
}
