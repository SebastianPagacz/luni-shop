using LuniShop.Module.Products.Core.Application.Products.Commands;
using LuniShop.Module.Products.Core.Application.Services;
using LuniShop.Module.Products.Core.Domain.Models;
using LuniShop.Shared.Abstractions.Persistence;
using LuniShop.Shared.Abstractions.Results;
using Moq;

namespace LuniShop.Products.UnitTests.Application.Products;

public class PatchProductHandlerTests
{
    private readonly Mock<IRepository<Product>> _productRepositoryMock;
    private readonly Mock<ICategoryQueryService> _categoryQueryServiceMock;
    private readonly PatchProductHandler _handler;
    public PatchProductHandlerTests()
    {
        _productRepositoryMock = new Mock<IRepository<Product>>();
        _categoryQueryServiceMock = new Mock<ICategoryQueryService>();

        _handler = new PatchProductHandler(_productRepositoryMock.Object, _categoryQueryServiceMock.Object);
    }

    private static Guid ProductGuid => new Guid(); // To jest jakas beznadzieja i trzeba to zrefaktorowac

    private const string _validName = "TestName";
    private const decimal _validPrice = 12.99m;
    private const int _validStock = 10;

    [Fact]
    public async Task HandleAsync_ShouldReturnSuccessfulResult_WhenRecievingCorrectData()
    {
        // Arrange
        var guid = ProductGuid;
        var existingProduct = CreateProduct();
        var request = new PatchProductCommand(guid, _validName, _validPrice, _validStock, null);

        _productRepositoryMock.Setup(x => x.GetByIdAsync(guid)).ReturnsAsync(existingProduct);

        // Act
        var result = await _handler.HandleAsync(request, CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(_validName, result.Value.Name);
        Assert.Equal(_validPrice, result.Value.Price.Amount);
        Assert.Equal(_validStock , result.Value.Stock);

        _productRepositoryMock.Verify(x => x.CommitAsync(CancellationToken.None), Times.Once);
        _productRepositoryMock.Verify(x => x.GetByIdAsync(guid), Times.Once);
        _categoryQueryServiceMock.Verify(x => x.GetNonTrackingCategoriesAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string?>(), It.IsAny<IList<Guid>?>()), Times.Never);
    }

    public static TheoryData<PatchProductCommand> HandleAsync_ShouldIgnoreInvalidValues_WhenValuesAreNull_Data => new()
    {
        new PatchProductCommand(ProductGuid, null, null, null, null),
        new PatchProductCommand(ProductGuid, _validName, null, null, null),
        new PatchProductCommand(ProductGuid, null, _validPrice, null, null),
        new PatchProductCommand(ProductGuid, null, null, _validStock, null),
    };
    [Theory]
    [MemberData(nameof(HandleAsync_ShouldIgnoreInvalidValues_WhenValuesAreNull_Data))]
    public async Task HandleAsync_ShouldIgnoreInvalidValues_WhenValuesAreNull(PatchProductCommand request)
    {
        // Arrange
        var guid = ProductGuid;
        var existingProduct = CreateProduct();

        _productRepositoryMock.Setup(x => x.GetByIdAsync(guid)).ReturnsAsync(existingProduct);

        // Act
        var result = await _handler.HandleAsync(request, CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        
        var expectedName = request.Name == null ? existingProduct.Value!.Name : request.Name;
        Assert.Equal(expectedName, result.Value.Name);

        var expectedPriceAmount = request.Price == null ? existingProduct.Value!.Price.Amount : request.Price;
        Assert.Equal(expectedPriceAmount, result.Value.Price.Amount);

        var expectedStock = request.Stock == null ? existingProduct.Value!.Stock : request.Stock;
        Assert.Equal(expectedStock, result.Value.Stock);

        _productRepositoryMock.Verify(x => x.CommitAsync(CancellationToken.None), Times.Once);
        _productRepositoryMock.Verify(x => x.GetByIdAsync(guid), Times.Once);
        _categoryQueryServiceMock.Verify(x => x.GetNonTrackingCategoriesAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string?>(), It.IsAny<IList<Guid>?>()), Times.Never);
    }

    private static Result<Product> CreateProduct() => Product.CreateProduct("ValidName", 99.99m, 100);
}
