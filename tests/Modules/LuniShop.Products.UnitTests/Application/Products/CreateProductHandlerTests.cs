using Moq;
using LuniShop.Module.Products.Core.Application.Products.Commands;
using LuniShop.Module.Products.Core.Domain.Models;
using LuniShop.Shared.Abstractions.Persistence;

namespace LuniShop.Products.UnitTests.Application.Products;

public class CreateProductHandlerTests
{
    private readonly Mock<IRepository<Product>> _repositoryMock;
    private readonly CreateProductHandler _handler;

    public CreateProductHandlerTests()
    {
        _repositoryMock = new Mock<IRepository<Product>>();

        _handler = new(_repositoryMock.Object);
    }

    private readonly string _testName = "Test product";
    private readonly decimal _testMoneyPln = 19.99m;
    private readonly int _testStock = 10;

    private readonly string _invalidNameMessage = "Name can't be null, white space or exceed 256 characters.";
    private readonly string _invalidPriceMessage = "Amount can't be 0 or below.";
    private readonly string _invalidStockMessage = "Stock can't be below 0";

    [Fact]
    public async Task HandleAsync_ReturnsSuccessfulResult_WhenSendingValidData()
    {
        // Arrange
        var request = new CreateProductCommand(_testName, _testMoneyPln, _testStock);

        // Act
        var result = await _handler.HandleAsync(request, CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(_testName, result.Value.Name);
        Assert.Equal(_testMoneyPln, result.Value.Price.Amount);
        Assert.Equal(_testStock, result.Value.Stock);
        _repositoryMock.Verify(x => x.Add(It.IsAny<Product>()), Times.Once);
        _repositoryMock.Verify(x => x.CommitAsync(CancellationToken.None), Times.Once);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("   ")]
    public async Task HandleAsync_ReturnsFailedResult_WhenSendingInvalidName(string invalidName)
    {
        // Arrange
        var request = new CreateProductCommand(invalidName, _testMoneyPln, _testStock);

        // Act
        var result = await _handler.HandleAsync(request, CancellationToken.None);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal(_invalidNameMessage, result.ErrorMessage);
        _repositoryMock.Verify(x => x.Add(It.IsAny<Product>()), Times.Never);
        _repositoryMock.Verify(x => x.CommitAsync(CancellationToken.None), Times.Never);
    }

    public static TheoryData<decimal> HandleAsync_ReturnsFailedResult_WhenSendingInvalidPrice_Data => new()
    {
        -1m,
        0m,
        -0.99m
    };
    [Theory]
    [MemberData(nameof(HandleAsync_ReturnsFailedResult_WhenSendingInvalidPrice_Data))]
    public async Task HandleAsync_ReturnsFailedResult_WhenSendingInvalidPrice(decimal invalidPrice)
    {
        // Arrange
        var request = new CreateProductCommand(_testName, invalidPrice, _testStock);

        // Act
        var result = await _handler.HandleAsync(request, CancellationToken.None);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal(_invalidPriceMessage, result.ErrorMessage);
        _repositoryMock.Verify(x => x.Add(It.IsAny<Product>()), Times.Never);
        _repositoryMock.Verify(x => x.CommitAsync(CancellationToken.None), Times.Never);
    }

    [Theory]
    [InlineData(-10)]
    [InlineData(-1)]
    public async Task HandleAsync_ReturnsFailedResult_WhenSendingInvalidStock(int invalidStock)
    {
        // Arrange
        var request = new CreateProductCommand(_testName, _testMoneyPln, invalidStock);

        // Act
        var result = await _handler.HandleAsync(request, CancellationToken.None);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal(_invalidStockMessage, result.ErrorMessage);
        _repositoryMock.Verify(x => x.Add(It.IsAny<Product>()), Times.Never);
        _repositoryMock.Verify(x => x.CommitAsync(CancellationToken.None), Times.Never);
    }
}
