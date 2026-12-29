using LuniShop.Module.Cart.Domain.Models;
using LuniShop.Module.Cart.Domain.Primitives;

namespace LuniShop.Carts.UnitTests.Domain;

public class ShoppingCartTests
{
    private static Guid _firstGuid = new Guid("4cecf1c2-c2b8-4ba6-b45e-2fe96ce6b7a7");
    private static Guid _secondGuid = new Guid("5b410a03-a80b-428f-9d9c-7734cd434c03");
    private static Guid _thirdGuid = new Guid("1234abab-a80b-428f-9d9c-7734cd434c03");
    private static List<ShoppingCartItem> _defaultItemsExpectedResult = new List<ShoppingCartItem>
        {
            new ShoppingCartItem
            {
                ProductId = _firstGuid,
                Quantitiy = 10
            },
            new ShoppingCartItem
            {
                ProductId = _secondGuid,
                Quantitiy = 7
            },
        };

    [Fact]
    public void CreateShoppingCart_ShouldReturnSuccessfulResult()
    {
        // Arrange & Act
        var ShoppingCartResult = ShoppingCart.CreateCart();

        // Assert
        Assert.True(ShoppingCartResult.IsSuccess);
        Assert.Empty(ShoppingCartResult.Value.CartItems);
        Assert.False(ShoppingCartResult.Value.IsDeleted);
    }

    public static TheoryData<List<ShoppingCartItem>> AddCartItems_ShouldNotAddProductIds_WhenProvidingInvalidValues_Data => new()
    {
        new List<ShoppingCartItem>
        {
            {new ShoppingCartItem
            {
                ProductId = _firstGuid,
                Quantitiy = 0
            }},
        },

        new List<ShoppingCartItem>
        {
            new ShoppingCartItem
            {
                ProductId = _firstGuid,
                Quantitiy = -1
            },
            new ShoppingCartItem
            {
                ProductId = _secondGuid,
                Quantitiy = -7
            }
        },

        new List<ShoppingCartItem>(),
    };

    [Theory]
    [MemberData(nameof(AddCartItems_ShouldNotAddProductIds_WhenProvidingInvalidValues_Data))]
    public void AddCartItems_ShouldNotAddProductIds_WhenProvidingInvalidValues(List<ShoppingCartItem> values)
    {
        // Arrange
        var cart = ShoppingCart.CreateCart().Value;

        // Act
        cart!.AddCartItems(values);

        // Assert
        Assert.Empty(cart.CartItems);
    }

    [Fact]
    public void AddCartItems_ShouldAddCartItems_WhenProvidingValidValues()
    {
        // Arrange
        var cart = ShoppingCart.CreateCart().Value;

        var toAdd = new List<ShoppingCartItem>
        {
            new ShoppingCartItem
            {
                ProductId = _firstGuid,
                Quantitiy = 10
            },
            new ShoppingCartItem
            {
                ProductId = _secondGuid,
                Quantitiy = 7
            }
        };

        // Act
        cart!.AddCartItems(toAdd);

        // Assert
        Assert.Equivalent(toAdd, cart.CartItems);
    }

    [Fact]
    public void AddCartItems_ShouldShouldignoreValues_WhenProvidingSameId()
    {
        // Arrange
        var cart = ShoppingCart.CreateCart().Value;

        var firstToAdd = new List<ShoppingCartItem>
        {
            new ShoppingCartItem
            {
                ProductId = _firstGuid,
                Quantitiy = 10
            }
        };

        var secondToAdd = new List<ShoppingCartItem>
        {
            new ShoppingCartItem
            {
                ProductId = _firstGuid,
                Quantitiy = 7
            },
            new ShoppingCartItem
            {
                ProductId = _secondGuid,
                Quantitiy = 1
            }
        };

        var expectedResult = new List<ShoppingCartItem>
        {
            new ShoppingCartItem
            {
                ProductId = _firstGuid,
                Quantitiy = 10
            },
            new ShoppingCartItem
            {
                ProductId = _secondGuid,
                Quantitiy = 1
            }
        };

        // Act
        cart!.AddCartItems(firstToAdd);
        cart!.AddCartItems(secondToAdd);

        // Assert
        Assert.Equivalent(expectedResult, cart.CartItems);
        Assert.NotEqual(secondToAdd, cart.CartItems);
    }

    [Fact]
    public void DeleteProductId_ShouldReturnSuccessfulResult_WhenDeletingExistingId()
    {
        // Arrange
        var cart = SetupShoppingCartWithProducts();

        // Act & Assert
        var firstResult = cart.DeleteProductId(_firstGuid);
        Assert.True(firstResult.IsSuccess);
        Assert.Equivalent(new List<ShoppingCartItem>
        {
            new ShoppingCartItem
            {
                ProductId = _secondGuid,
                Quantitiy = 7
            }
        },
        cart.CartItems);

        var secondResult = cart.DeleteProductId(_secondGuid);
        Assert.True(secondResult.IsSuccess);
        Assert.Empty(cart.CartItems);
    }

    [Fact]
    public void DeleteProductId_ShouldNotDelete_WhenDeletingNonExistingId()
    {
        // Arrange
        var ShoppingCart = SetupShoppingCartWithProducts();

        // Act
        var result = ShoppingCart.DeleteProductId(_thirdGuid);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal($"Cart item with Id: {_thirdGuid} was not found.", result.ErrorMessage);
        Assert.Equivalent(_defaultItemsExpectedResult, ShoppingCart.CartItems);
    }

    [Fact]
    public void UpdateCart_ShouldAdjustQuantities_WhenProductsAreInTheShoppingCart()
    {
        // Arrange
        var ShoppingCart = SetupShoppingCartWithProducts();

        var request = new List<ShoppingCartItem>
        {
            new ShoppingCartItem
            {
                ProductId = _firstGuid,
                Quantitiy = 8
            },
            new ShoppingCartItem
            {
                ProductId = _secondGuid,
                Quantitiy = 9
            }
        };

        // Act
        var result = ShoppingCart.UpdateCart(request);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(8, result.Value.CartItems.FirstOrDefault(x => x.ProductId == _firstGuid)!.Quantitiy);
        Assert.Equal(9, result.Value.CartItems.FirstOrDefault(x => x.ProductId == _secondGuid)!.Quantitiy);
    }

    [Fact]
    public void UpdateCart_ShouldAddProductIdAndQuantity_WhenProductIsNotInTheShoppingCart()
    {
        // Arrange
        var ShoppingCart = SetupShoppingCartWithProducts();

        var request = new List<ShoppingCartItem>
        {
            new ShoppingCartItem
            {
                ProductId = _thirdGuid,
                Quantitiy = 1
            },
        };

        var expectedResult = new List<ShoppingCartItem>
        {
            new ShoppingCartItem
            {
                ProductId = _firstGuid,
                Quantitiy = 10
            },
            new ShoppingCartItem
            {
                ProductId = _secondGuid,
                Quantitiy = 7
            },
            new ShoppingCartItem
            {
                ProductId = _thirdGuid,
                Quantitiy = 1
            },
        };

        // Act
        var result = ShoppingCart.UpdateCart(request);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equivalent(expectedResult, result.Value.CartItems);
    }

    [Fact]
    public void UpdateCart_ShouldAddAbsentAndUpdateNonExisting_WhenRequestContainsAbsentAndPresentItems()
    {
        // Arrange
        var ShoppingCart = SetupShoppingCartWithProducts();

        var request = new List<ShoppingCartItem>
        {
            new ShoppingCartItem
            {
                ProductId = _secondGuid,
                Quantitiy = 1
            },
            new ShoppingCartItem
            {
                ProductId = _thirdGuid,
                Quantitiy = 1
            }
        };

        var expectedResult = new List<ShoppingCartItem>
        {
            new ShoppingCartItem
            {
                ProductId = _firstGuid,
                Quantitiy = 10
            },
            new ShoppingCartItem
            {
                ProductId = _secondGuid,
                Quantitiy = 1
            },
            new ShoppingCartItem
            {
                ProductId = _thirdGuid,
                Quantitiy = 1
            }
        };

        // Act
        var result = ShoppingCart.UpdateCart(request);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equivalent(expectedResult, result.Value.CartItems);
    }

    [Fact]
    public void UpdateCart_ShouldIgnoreProductIds_WhenRequestingInvalidQuantities()
    {
        // Arrange
        var ShoppingCart = SetupShoppingCartWithProducts();

        var request = new List<ShoppingCartItem>
        {
            new ShoppingCartItem
            {
                ProductId = _secondGuid,
                Quantitiy = 0
            },
            new ShoppingCartItem
            {
                ProductId = _thirdGuid,
                Quantitiy = -1
            }
        };

        // Act
        var result = ShoppingCart.UpdateCart(request);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equivalent(_defaultItemsExpectedResult, result.Value.CartItems);
    }

    [Fact]
    public void UpdateCart_ShouldIgnoreList_WhenProvidingEmptyList()
    {
        // Arrange
        var shoppingCart = SetupShoppingCartWithProducts();

        var emptyList = new List<ShoppingCartItem>();

        // Act
        var result = shoppingCart.UpdateCart(emptyList);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equivalent(_defaultItemsExpectedResult, result.Value.CartItems);
    }

    private static ShoppingCart SetupShoppingCartWithProducts()
    {
        var cart = ShoppingCart.CreateCart().Value;

        var productIdsAndQuantities = new List<ShoppingCartItem>
        {
            new ShoppingCartItem
            {
                ProductId = _firstGuid,
                Quantitiy = 10
            },
            new ShoppingCartItem
            {
                ProductId = _secondGuid,
                Quantitiy = 7
            },
        };

        cart!.AddCartItems(productIdsAndQuantities);
        return cart;
    }
}
