using LuniShop.Module.Products.Core.Domain.Primitives;
using LuniShop.Shared.Abstractions.Results;

namespace LuniShop.Module.Products.Core.Domain.Models;

public class Product
{
    public Guid Id { get; init; }
    public string Name { get; private set; } = string.Empty;
    public Money Price { get; private set; } = null!;
    public int Stock { get; private set; }
    public DateTimeOffset CreatedAt { get; private init; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAt { get; private set; } = DateTimeOffset.UtcNow;
    // Relations
    public IReadOnlyCollection<Category> Categories => _categories.AsReadOnly();
    private readonly List<Category> _categories = new List<Category>();

    private const string _invalidNameMessage = "Name can't be null, white space or exceed 256 characters.";
    private const string _invalidStockMessage = "Stock can't be below 0";

    private Product(string name, Money price, int stock)
    {
        Name = name;
        Price = price;
        Stock = stock;
    }
    private Product() {}

    public static Result<Product> CreateProduct(string name, decimal price, int stock)
    {
        var trimmedName = name.Trim();

        if(string.IsNullOrWhiteSpace(trimmedName) || trimmedName.Length > 256)
        {
            return ResultFactory.Failure<Product>(_invalidNameMessage);
        }

        if(stock < 0)
        {
            return ResultFactory.Failure<Product>(_invalidStockMessage);
        }

        var money = Money.CreatePln(price);
        if (!money.IsSuccess)
        {
            return ResultFactory.Failure<Product>(money.ErrorMessage!);
        }

        return ResultFactory.Success(new Product(trimmedName, money.Value, stock));
    }
    public Result<Product> SetName(string newName)
    {
        var trimmedName = newName.Trim();

        if(string.IsNullOrWhiteSpace(trimmedName) || trimmedName.Length > 256)
        {
            return ResultFactory.Failure<Product>(_invalidNameMessage);
        }

        Name = trimmedName;
        Update();
        return ResultFactory.Success(this);
    }
    public Result<Product> SetPrice(decimal newPrice)
    {
        var newMoneyResult = Money.CreatePln(newPrice);
        if (!newMoneyResult.IsSuccess)
        {
            return ResultFactory.Failure<Product>(newMoneyResult.ErrorMessage!);
        }

        Price = newMoneyResult.Value;
        Update();
        return ResultFactory.Success(this);
    }
    public Result<Product> SetStock(int newStock)
    {
        if(newStock < 0)
        {
            return ResultFactory.Failure<Product>(_invalidStockMessage);
        }

        Stock = newStock;
        return ResultFactory.Success(this);
    }
    public Result<Product> IncreaseStock(int toIncrease)
    {
        if (toIncrease <= 0)
        {
            return ResultFactory.Failure<Product>("Can't increase by a non positive number.");
        }

        Stock += toIncrease;
        return ResultFactory.Success(this);
    }
    public Result<Product> DecreaseStock(int toDecrease)
    {
        if (toDecrease <= 0)
        {
            return ResultFactory.Failure<Product>("Can't decrease by a non positive number.");
        }

        if (Stock - toDecrease < 0)
        {
            return ResultFactory.Failure<Product>($"Not enough stock for {Name}");
        }

        Stock -= toDecrease;

        return ResultFactory.Success(this);
    }
    public void AssignCategories(IList<Category> categories) // Potencjalne miejsce na refaktor jak na dole, na razie mi odpowiada taka konstrukcja. Na logike informacja przy dodawaniu nie jest az tak wazna jak przy odejmowaniu
    {
        foreach(Category category in categories)
        {
            if (!_categories.Any(x => x.Id == category.Id))
            {
                _categories.Add(category);
            }
        }

        Update();
    }
    internal void ClearCategories()
    {
        _categories.Clear();
        Update();
    }

    private void Update()
    {
        UpdatedAt = DateTimeOffset.UtcNow;
    }
}
