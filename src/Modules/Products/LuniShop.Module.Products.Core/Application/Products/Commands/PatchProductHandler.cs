using LuniShop.Module.Products.Core.Domain.Models;
using LuniShop.Module.Products.Core.Domain.Primitives;
using LuniShop.Shared.Abstractions.Mediator.Commands;
using LuniShop.Shared.Abstractions.Persistence;
using LuniShop.Shared.Abstractions.Results;

namespace LuniShop.Module.Products.Core.Application.Products.Commands;

public class PatchProductHandler : ICommandHandler<PatchProductCommand, Result<Product>>
{
    private readonly IRepository<Product> _repository;
    public PatchProductHandler(IRepository<Product> repository)
    {
        _repository = repository;
    }
    public async Task<Result<Product>> HandleAsync(PatchProductCommand command, CancellationToken ct = default)
    {
        var existingProductResult = await _repository.GetByIdAsync(command.Id, ct);

        if (existingProductResult.Value is null)
            return ResultFactory.Failure<Product>($"Product with id: {command.Id} does not exisit.");

        if (!string.IsNullOrWhiteSpace(command.Name) && command.Name.Length <= 256)
            existingProductResult.Value.SetName(command.Name);

        if(command.Price is not null)
        {
            var newMoneyResult = Money.CreatePln((decimal)command.Price); // Tu potrzeba refacotra, co jezeli dodamy wiele walut? Co jezeli chcemy byc niezlaezni od currency?
            if (newMoneyResult.IsSuccess)
                existingProductResult.Value.SetPrice(newMoneyResult.Value);
        }

        if (command.Stock is not null && command.Stock >= 0)
            existingProductResult.Value.SetStock((int)command.Stock);

        _repository.Add(existingProductResult.Value);
        await _repository.CommitAsync(ct);

        return ResultFactory.Success(existingProductResult.Value);

    }
}
