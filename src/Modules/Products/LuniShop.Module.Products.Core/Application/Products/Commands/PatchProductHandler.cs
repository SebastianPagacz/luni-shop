using LuniShop.Module.Products.Core.Application.Services;
using LuniShop.Module.Products.Core.Domain.Models;
using LuniShop.Module.Products.Core.Domain.Primitives;
using LuniShop.Shared.Abstractions.Mediator.Commands;
using LuniShop.Shared.Abstractions.Persistence;
using LuniShop.Shared.Abstractions.Results;

namespace LuniShop.Module.Products.Core.Application.Products.Commands;

public class PatchProductHandler : ICommandHandler<PatchProductCommand, Result<Product>>
{
    private readonly IRepository<Product> _productRepository;
    private readonly ICategoryQueryService _queryService;
    public PatchProductHandler(IRepository<Product> productRepository, ICategoryQueryService queryService)
    {
        _productRepository = productRepository;
        _queryService = queryService;
    }
    public async Task<Result<Product>> HandleAsync(PatchProductCommand command, CancellationToken ct = default)
    {
        var existingProductResult = await _productRepository.GetByIdAsync(command.Id, ct);

        if (existingProductResult.Value is null)
            return ResultFactory.Failure<Product>($"Product with id: {command.Id} does not exisit.");

        if (!string.IsNullOrWhiteSpace(command.Name) && command.Name.Length <= 256)
            existingProductResult.Value.SetName(command.Name);

        if(command.Price.HasValue && command.Price > 0)
        {
            existingProductResult.Value.SetPrice((decimal)command.Price);
        }

        if (command.Stock is not null && command.Stock >= 0)
            existingProductResult.Value.SetStock((int)command.Stock);

        if (command.CategoryIds is not null)
        {
            var categories = new List<Category>(); // I just wanna see if it works with non tracking (probably not)
            foreach(var categoryId in command.CategoryIds) // placeholder for now, does not make sense to make N db calls
            {
                var existingCategoryResult = await _queryService.GetNonTrackingCategoryByIdAsync(categoryId, ct);

                if (existingCategoryResult.IsSuccess)
                    categories.Add(existingCategoryResult.Value);
            }

            existingProductResult.Value.AssignCategories(categories);
        }

        await _productRepository.CommitAsync(ct);

        return ResultFactory.Success(existingProductResult.Value);

    }
}
