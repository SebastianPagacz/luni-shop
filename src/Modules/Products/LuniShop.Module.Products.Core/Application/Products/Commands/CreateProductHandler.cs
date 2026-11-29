using LuniShop.Module.Products.Core.Domain.Models;
using LuniShop.Module.Products.Core.Domain.Primitives;
using LuniShop.Shared.Abstractions.Mediator.Commands;
using LuniShop.Shared.Abstractions.Persistence;
using LuniShop.Shared.Abstractions.Results;

namespace LuniShop.Module.Products.Core.Application.Products.Commands;

public sealed class CreateProductHandler : ICommandHandler<CreateProductCommand, Result<Product>>
{
    private readonly IRepository<Product> _repository;
    public CreateProductHandler(IRepository<Product> repository)
    {
        _repository = repository;
    }

    public async Task<Result<Product>> HandleAsync(CreateProductCommand command, CancellationToken ct)
    {
        var plnPriceResult = Money.CreatePln(command.Price); // Potrzeba dto zeby utworzyc prawidlowo

        if (!plnPriceResult.IsSuccess && plnPriceResult.ErrorMessage is not null)
            return ResultFactory.Failure<Product>(plnPriceResult.ErrorMessage);

        var productCreationResult = Product.CreateProduct(command.Name, plnPriceResult.Value!, command.Stock); // Jak handlowac to inaczej? Nie podoba mi sie ani "!" ani sprawdzenie przed tym if-em

        if (productCreationResult.IsSuccess)
        {
            _repository.Add(productCreationResult.Value);
            await _repository.CommitAsync(ct);
        }

        return productCreationResult;
    }
}
