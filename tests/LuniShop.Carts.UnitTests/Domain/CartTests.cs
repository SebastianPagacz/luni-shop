using LuniShop.Module.Cart.Domain.Models;

namespace LuniShop.Carts.UnitTests.Domain;

public class CartTests
{
    [Fact]
    public void CreateCart_ShouldReturnSuccessfulResult_WhenUsing()
    {
        // Arrange & Act
        var cartResult = Cart.CreateCart();

        // Assert
        Assert.True(cartResult.IsSuccess);
        Assert.Empty(cartResult.Value.ProductIdsAndQuantities);
        Assert.False(cartResult.Value.IsDeleted);
    }

    // public static TheoryData<Dictionary<Guid, int>> AddProductIdsAndQuantities_ShouldAddProductIdsAndQuantities_WhenProvidingValidValues_Data => new()
    // {
    //     new Dictionary<Guid, int>
    //     {
    //         { new Guid(), 10 },
    //         { new Guid(), 7 },
    //     },
    //     new Dictionary<Guid, int>
    //     {
    //         { new Guid(), 10 },
    //         { new Guid(), -7 },
    //     },
    //     new Dictionary<Guid, int>(),
    // };

    // [Theory]
    // [MemberData(nameof(AddProductIdsAndQuantities_ShouldAddProductIdsAndQuantities_WhenProvidingValidValues_Data))]
    // public void AddProductIdsAndQuantities_ShouldAddProductIdsAndQuantities_WhenProvidingValidValues(Dictionary<Guid, int> dictionary)
    // {
    //     throw new NotImplementedException(dictionary.Keys.ToString());
    // }

    [Fact]
    public void AddProductIdsAndQuantities_ShouldAddProductIdsAndQuantities_WhenProvidingValidValues()
    {
        // Arrange
        var cart = Cart.CreateCart().Value;

        var toAdd = new Dictionary<Guid, int>
        {
            { Guid.NewGuid(), 10 },
            { Guid.NewGuid(), 7 },
        };

        // Act
        cart!.AddProductIdsAndQuantities(toAdd);

        // Assert
        Assert.Equivalent(toAdd, cart.ProductIdsAndQuantities);
    }
}
