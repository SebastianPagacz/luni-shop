using Products.Contracts.Models;

namespace Products.Contracts.Abstractions;

public interface IProductCatalog
{
    Task<IReadOnlyCollection<ProductDto>> GetProductDtosByIdsAsync(IList<Guid> productIds, CancellationToken ct = default);
    Task<IReadOnlyCollection<ProductDto>> GetProductDtosByProductDtosAsync(IList<ProductDto> requestedProducts, CancellationToken ct = default);
}
