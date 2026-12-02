using System.Runtime;
using LuniShop.Module.Products.Core.Domain.Primitives;

namespace LuniShop.Products.UnitTests.Domain.Models;

public class MoneyTests
{
    private readonly decimal _correctPrice = 12.99m;
    private readonly string _currency = "PLN";

    [Fact]
    public void CreatePln_ReturnsSuccessfulResult_WhenInputingCorrectData()
    {
        // Arrange & Act
        var moneyResult = Money.CreatePln(_correctPrice);

        // Assert
        Assert.True(moneyResult.IsSuccess);
        Assert.Equal(_correctPrice, moneyResult.Value.Amount);
        Assert.Equal(_currency, moneyResult.Value.Currency);
    }

    public static TheoryData<decimal, decimal> CreatePln_CorrectlyFromatsAmount_WhenProvidingMoreThanTwoFloatingPoints_Data => new()
    {
        { 0.999m, 1m },
        { 0.501m, 0.50m },
    };
    [Theory]
    [MemberData(nameof(CreatePln_CorrectlyFromatsAmount_WhenProvidingMoreThanTwoFloatingPoints_Data))]
    public void CreatePln_CorrectlyFromatsAmount_WhenProvidingMoreThanTwoFloatingPoints(decimal incorrectPrice, decimal expectedRounded)
    {
        // Arrange & Act
        var moneyResult = Money.CreatePln(incorrectPrice);

        // Assert
        Assert.True(moneyResult.IsSuccess);
        Assert.Equal(expectedRounded, moneyResult.Value.Amount);
    }
}
