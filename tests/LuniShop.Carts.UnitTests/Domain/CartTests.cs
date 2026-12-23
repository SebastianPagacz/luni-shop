using LuniShop.Module.Cart.Domain.Models;

namespace LuniShop.Carts.UnitTests.Domain;

public class CartTests
{
    private static Guid _firstGuid = new Guid("4cecf1c2-c2b8-4ba6-b45e-2fe96ce6b7a7");
    private static Guid _secondGuid = new Guid("5b410a03-a80b-428f-9d9c-7734cd434c03");
    private static Guid _thirdGuid = new Guid("1234abab-a80b-428f-9d9c-7734cd434c03");

    [Fact]
    public void CreateCart_ShouldReturnSuccessfulResult()
    {
        // Arrange & Act
        var cartResult = Cart.CreateCart();

        // Assert
        Assert.True(cartResult.IsSuccess);
        Assert.Empty(cartResult.Value.ProductIdsAndQuantities);
        Assert.False(cartResult.Value.IsDeleted);
    }

    public static TheoryData<Dictionary<Guid, int>> AddProductIdsAndQuantities_ShouldNotAddProductIds_WhenProvidingInvalidValues_Data => new()
    {
        new Dictionary<Guid, int>
        {
            { _firstGuid, 0 },
        },
        new Dictionary<Guid, int>
        {
            { _firstGuid, -1 },
            { _secondGuid, -7 },
        },
        new Dictionary<Guid, int>(),
    };

    [Theory]
    [MemberData(nameof(AddProductIdsAndQuantities_ShouldNotAddProductIds_WhenProvidingInvalidValues_Data))]
    public void AddProductIdsAndQuantities_ShouldNotAddProductIds_WhenProvidingInvalidValues(Dictionary<Guid, int> values)
    {
        // Arrange
        var cart = Cart.CreateCart().Value;

        // Act
        cart!.AddProductIdsAndQuantities(values);

        // Assert
        Assert.Empty(cart.ProductIdsAndQuantities);
    }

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

    [Fact]
    public void AddProductIdsAndQuantities_ShouldShouldignoreValues_WhenProvidingSameId()
    {
        // Arrange
        var cart = Cart.CreateCart().Value;

        var firstToAdd = new Dictionary<Guid, int>
        {
            { _firstGuid, 10 },
        };

        var secondToAdd = new Dictionary<Guid, int>
        {
            { _firstGuid, 7 },
            { _secondGuid, 1 }
        };

        var expectedResult = new Dictionary<Guid, int>
        {
            { _firstGuid, 10 },
            { _secondGuid, 1 }
        };

        // Act
        cart!.AddProductIdsAndQuantities(firstToAdd);
        cart!.AddProductIdsAndQuantities(secondToAdd);

        // Assert
        Assert.Equivalent(expectedResult, cart.ProductIdsAndQuantities);
        Assert.NotEqual(secondToAdd, cart.ProductIdsAndQuantities);
    }

    [Fact]
    public void DeleteProductId_ShouldReturnSuccessfulResult_WhenDeletingExistingId()
    {
        // Arrange
        var cart = SetupCartWithProducts();

        // Act & Assert
        var firstResult = cart.DeleteProductId(_firstGuid);
        Assert.True(firstResult.IsSuccess);
        Assert.Equivalent(new Dictionary<Guid, int>{{ _secondGuid, 7 }}, cart.ProductIdsAndQuantities);

        var secondResult = cart.DeleteProductId(_secondGuid);
        Assert.True(secondResult.IsSuccess);
        Assert.Empty(cart.ProductIdsAndQuantities);
    }

    [Fact]
    public void DeleteProductId_ShouldNotDelete_WhenDeletingNonExistingId()
    {
        // Arrange
        var cart = SetupCartWithProducts();

        var expectedResult = new Dictionary<Guid, int>
        {
            { _firstGuid, 10 },
            { _secondGuid, 7 }
        };

        // Act
        var result = cart.DeleteProductId(_thirdGuid);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal($"Cart item with Id: {_thirdGuid} was not found.", result.ErrorMessage);
        Assert.Equivalent(expectedResult, cart.ProductIdsAndQuantities);
    }

    [Fact]
    public void UpdateCart_ShouldAdjustQuantities_WhenProductsAreInTheCart()
    {
        // Arrange
        var cart = SetupCartWithProducts();

        var request = new Dictionary<Guid, int>
        {
            { _firstGuid, 8 },
            { _secondGuid, 9 }
        };

        // Act
        var result = cart.UpdateCart(request);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(8, result.Value.ProductIdsAndQuantities[_firstGuid]);
        Assert.Equal(9, result.Value.ProductIdsAndQuantities[_secondGuid]);
    }

    [Fact]
    public void UpdateCart_ShouldAddProductIdAndQuantity_WhenProductIsNotInTheCart()
    {
        // Arrange
        var cart = SetupCartWithProducts();

        var request = new Dictionary<Guid, int>
        {
            { _thirdGuid, 1 }
        };

        var expectedResult = new Dictionary<Guid, int>
        {
            { _firstGuid, 10 },
            { _secondGuid, 7 },
            { _thirdGuid, 1 },
        };

        // Act
        var result = cart.UpdateCart(request);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equivalent(expectedResult, result.Value.ProductIdsAndQuantities);
    }

    [Fact]
    public void UpdateCart_ShouldAddAbsentAndUpdateNonExisting_WhenRequestContainsBothTypes()
    {
        // Arrange
        var cart = SetupCartWithProducts();

        var request = new Dictionary<Guid, int>
        {
            { _secondGuid, 1 },
            { _thirdGuid, 1 }
        };

        var expectedResult = new Dictionary<Guid, int>
        {
            { _firstGuid, 10 },
            { _secondGuid, 1 },
            { _thirdGuid, 1 },
        };

        // Act
        var result = cart.UpdateCart(request);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equivalent(expectedResult, result.Value.ProductIdsAndQuantities);
    }

    [Fact]
    public void UpdateCart_ShouldIgnoreProductIds_WhenRequestingInvalidQuantities()
    {
        // Arrange
        var cart = SetupCartWithProducts();

        var request = new Dictionary<Guid, int>
        {
            { _secondGuid, -1 },
            { _thirdGuid, 0 }
        };

        var expectedResult = new Dictionary<Guid, int>
        {
            { _firstGuid, 10 },
            { _secondGuid, 7 },
        };

        // Act
        var result = cart.UpdateCart(request);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equivalent(expectedResult, result.Value.ProductIdsAndQuantities);
    }

    private static Cart SetupCartWithProducts()
    {
        var cart = Cart.CreateCart().Value;

        var productIdsAndQuantities = new Dictionary<Guid, int>
        {
            { _firstGuid, 10 },
            { _secondGuid, 7 }
        };

        cart!.AddProductIdsAndQuantities(productIdsAndQuantities);
        return cart;
    }
}
