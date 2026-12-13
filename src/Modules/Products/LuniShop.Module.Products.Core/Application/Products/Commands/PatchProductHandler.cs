using LuniShop.Module.Products.Core.Application.Services;
using LuniShop.Module.Products.Core.Domain.Models;
using LuniShop.Module.Products.Core.Domain.Repository;
using LuniShop.Shared.Abstractions.Mediator.Commands;
using LuniShop.Shared.Abstractions.Persistence;
using LuniShop.Shared.Abstractions.Results;

namespace LuniShop.Module.Products.Core.Application.Products.Commands;

public class PatchProductHandler : ICommandHandler<PatchProductCommand, Result<Product>>
{
    private readonly IRepository<Product> _productRepository;
    private readonly ICategoryRepository _categoryRepository; // do zmiany na repository
    public PatchProductHandler(IRepository<Product> productRepository, ICategoryRepository categoryRepository)
    {
        _productRepository = productRepository;
        _categoryRepository = categoryRepository;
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
            existingProductResult.Value.ClearCategories(); // kategorie, ktore wyciagnalem juz z produktem sa faktycznie czyszczone 

            var pageSize = command.CategoryIds.Count;
            var categoriesResult = await _categoryRepository.GetCategoriesByIds(pageSize, 1, command.CategoryIds, ct);

            existingProductResult.Value.AssignCategories(categoriesResult.Values);
        }

        await _productRepository.CommitAsync(ct);

        return ResultFactory.Success(existingProductResult.Value);
    }
}
