using LuniShop.Module.Products.Core.Domain.Models;
using LuniShop.Module.Products.Core.Domain.Repository;
using LuniShop.Shared.Abstractions.Mediator.Commands;
using LuniShop.Shared.Abstractions.Results;

namespace LuniShop.Module.Products.Core.Application.Categories.Commands;

public class PutCategoryHandler : ICommandHandler<PutCategoryCommand, Result<Category>>
{
    private readonly ICategoryRepository _repository;
    public PutCategoryHandler(ICategoryRepository repository)
    {
        _repository = repository;
    }
    public async Task<Result<Category>> HandleAsync(PutCategoryCommand command, CancellationToken ct = default)
    {
        Result<Category>? existingCategoryResult = null;

        if (command.Id.HasValue)
            existingCategoryResult = await _repository.GetByIdAsync((Guid)command.Id, ct);

        if (existingCategoryResult is null || !existingCategoryResult.IsSuccess)
        {
            var newCategoryResult = Category.CreateCategory(command.Name);

            if (newCategoryResult.IsSuccess)
            {
                _repository.Add(newCategoryResult.Value);
                await _repository.CommitAsync(ct);

                return ResultFactory.Success(newCategoryResult.Value);
            }

            return ResultFactory.Failure<Category>(newCategoryResult.ErrorMessage!);
        }

        var putResult = existingCategoryResult.Value.ChangeName(command.Name);

        if (putResult.IsSuccess)
        {
            await _repository.CommitAsync(ct);
            return ResultFactory.Success(putResult.Value);
        }

        return ResultFactory.Failure<Category>(putResult.ErrorMessage!);
    }
}
