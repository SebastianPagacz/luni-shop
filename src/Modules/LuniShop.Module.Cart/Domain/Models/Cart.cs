using LuniShop.Shared.Abstractions.Results;

namespace LuniShop.Module.Cart.Domain.Models;

public class Cart
{
    public Guid CartId { get; init; }
    public IReadOnlyDictionary<Guid, int> ProductIdsAndQuantities => _productIdsAndQuantities.AsReadOnly();
    private Dictionary<Guid, int> _productIdsAndQuantities = new Dictionary<Guid, int>();
    public bool IsDeleted { get; private set; }
    // To be added sessionId or userId this class is only a blueprint

    private Cart() { }

    public static Result<Cart> CreateCart() => ResultFactory.Success(new Cart());

    public void AddProductIdsAndQuantities(IDictionary<Guid, int> productIdsAndQuantities)
    {
        foreach(var item in productIdsAndQuantities)
        {
            AddAbsentProductIdAndQuantity(item);
        }
    }
    public Result<Cart> UpdateCart(IDictionary<Guid, int> productIdsAndQuantities)
    {
        foreach(var item in productIdsAndQuantities)
        {
            AddAbsentProductIdAndQuantity(item);
            if (item.Value > 0)
            {
                _productIdsAndQuantities[item.Key] = item.Value;
            }
        }

        return ResultFactory.Success(this);
    }
    public Result<Cart> DeleteProductId(Guid productId)
    {
        Guid? productToDelete = _productIdsAndQuantities.Keys.SingleOrDefault(x => x == productId);

        if(productToDelete is not null && productToDelete != Guid.Empty)
        {
            _productIdsAndQuantities.Remove(productId);
            return ResultFactory.Success(this);
        }

        return ResultFactory.Failure<Cart>($"Cart item with Id: {productId} was not found.");
    }

    private void AddAbsentProductIdAndQuantity(KeyValuePair<Guid, int> item)
    {
        if (!_productIdsAndQuantities.Any(x => x.Key.Equals(item.Key)) && item.Value > 0)
        {
            _productIdsAndQuantities.Add(item.Key, item.Value);
        }
    }
}
