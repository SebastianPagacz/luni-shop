using LuniShop.Shared.Abstractions.Results;

namespace LuniShop.Module.Products.Core.Domain.Models;

public class Category
{
    public Guid Id { get; init; }
    public string Name { get; private set; } = string.Empty;

    private Category(string name)
    {
        Name = name;
    }

    private Category() {}

    public static Result<Category> CreateCategory(string name)
    {
        var trimmedName = name.Trim();

        if(string.IsNullOrWhiteSpace(trimmedName) || trimmedName.Length > 256)
            return ResultFactory.Failure<Category>("Name can't be empty or exceed 256 characters.");

        return ResultFactory.Success(new Category(trimmedName));
    }
    public Result<Category> ChangeName(string newName)
    {
        var trimmedName = newName.Trim();

        if(string.IsNullOrWhiteSpace(trimmedName) || trimmedName.Length > 256)
            return ResultFactory.Failure<Category>("Name can't be empty or exceed 256 characters.");

        Name = trimmedName;
        return ResultFactory.Success(this);
    }
}
