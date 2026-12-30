using LuniShop.Module.Cart.Application.Carts.Commands;
using LuniShop.Module.Cart.Domain.Models;
using LuniShop.Module.Cart.Domain.Primitives;
using LuniShop.Shared.Abstractions.Persistence;
using Moq;
using Products.Contracts.Abstractions;
using Products.Contracts.Models;

namespace LuniShop.Carts.UnitTests.Application;

public class CreateCartTests
{
    private readonly Mock<IRepository<ShoppingCart>> _repositoryMock = new();
    private readonly Mock<IProductCatalog> _productCatalogMock = new();
    private readonly CreateCartHandler _handler;

    public CreateCartTests()
    {
        _handler = new CreateCartHandler(_repositoryMock.Object, _productCatalogMock.Object);
    }

    private static readonly Guid _firstProductGuid = new Guid("b1c3004e-e45b-49ed-8f32-7a5e2ef89d3b");
    private static readonly Guid _secondProductGuid = new Guid("d41061b8-dec0-4a5b-b842-3018200aa721");

    [Fact]
    public async Task HandleAsync_ShouldReturnCartWithItems_WhenProvidingExistingProductsAndQuantities()
    {
        // Arrange
        var requestedProducts = SetupValidRequestItems();
        var request = new CreateCartCommand(requestedProducts);
        SetupProductCatalog();

        var expectedResult = requestedProducts.Select(x => new ShoppingCartItem
        {
            ProductId = x.ProductId,
            Quantity = x.Stock,
        });

        // Act
        var result = await _handler.HandleAsync(request, CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equivalent(expectedResult, result.Value.CartItems);

        _repositoryMock.Verify(x => x.Add(It.IsAny<ShoppingCart>()), Times.Once);
        _repositoryMock.Verify(x => x.CommitAsync(), Times.Once);
    }

    [Fact]
    public async Task HandleAsync_ReturnsSuccessfulResult_WhenNotProvidingAnyData()
    {
        // Arrange
        var request = new CreateCartCommand(null);

        // Act
        var result = await _handler.HandleAsync(request, CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Empty(result.Value.CartItems);

        _repositoryMock.Verify(x => x.Add(It.IsAny<ShoppingCart>()), Times.Once);
        _repositoryMock.Verify(x => x.CommitAsync(), Times.Once);
    }

    private static List<ProductDto> SetupValidRequestItems() => new List<ProductDto>
    {
        new ProductDto
        {
            ProductId = _firstProductGuid,
            Stock = 10,
        },
        new ProductDto
        {
            ProductId = _secondProductGuid,
            Stock = 25,
        },
    };

    private void SetupProductCatalog()
    {
        _productCatalogMock
            .Setup(x => x.GetProductDtosByProductDtosAsync(It.IsAny<List<ProductDto>>(), CancellationToken.None))
            .ReturnsAsync(new List<ProductDto>
            {
                new ProductDto
                {
                    ProductId = _firstProductGuid,
                    Stock = 10,
                },
                new ProductDto
                {
                    ProductId = _secondProductGuid,
                    Stock = 25,
                },
            });
    }
}
