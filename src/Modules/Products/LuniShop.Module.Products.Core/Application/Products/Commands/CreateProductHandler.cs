using LuniShop.Module.Products.Core.Domain.Models;
using LuniShop.Shared.Abstractions.Mediator.Commands;
using LuniShop.Shared.Abstractions.Persistence;
using LuniShop.Shared.Abstractions.Results;

namespace LuniShop.Module.Products.Core.Application.Products.Commands;

internal sealed class CreateProductHandler : ICommandHandler<CreateProductCommand, Result<Product>>
{
    private readonly IRepository<Product> _repository;
    internal CreateProductHandler(IRepository<Product> repository)
    {
        _repository = repository;
    }

    public async Task<Result<Product>> HandleAsync(CreateProductCommand command, CancellationToken ct)
    {
        var productCreationResult = Product.CreateProduct(command.Name, command.Price, command.Stock);

        if (productCreationResult.IsSuccess)
        {
            _repository.Add(productCreationResult.Value);
            await _repository.CommitAsync(ct);
        }

        return productCreationResult;
    }
}
