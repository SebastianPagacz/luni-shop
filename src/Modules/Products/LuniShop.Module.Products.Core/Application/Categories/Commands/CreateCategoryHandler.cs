using LuniShop.Module.Products.Core.Domain.Models;
using LuniShop.Module.Products.Core.Domain.Repository;
using LuniShop.Module.Products.Core.Infrastructure.Context;
using LuniShop.Shared.Abstractions.Mediator.Commands;
using LuniShop.Shared.Abstractions.Results;
using Microsoft.EntityFrameworkCore;

namespace LuniShop.Module.Products.Core.Application.Categories.Commands;

public class CreateCategoryHandler : ICommandHandler<CreateCategoryCommand, Result<Category>>
{
    private readonly ICategoryRepository _repository;
    private readonly AppDbContext _context;
    public CreateCategoryHandler(ICategoryRepository repository, AppDbContext context)
    {
        _repository = repository;
        _context = context;
    }
    public async Task<Result<Category>> HandleAsync(CreateCategoryCommand command, CancellationToken ct = default)
    {
        var existingCategory = await _context
            .Categories
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Name == command.Name, ct);

        if (existingCategory is not null)
            return ResultFactory.Failure<Category>($"Category with name {command.Name} already exisits.");

        var newCategoryResult = Category.CreateCategory(command.Name);

        if (!newCategoryResult.IsSuccess)
            return newCategoryResult;

        _repository.Add(newCategoryResult.Value);
        await _repository.CommitAsync(ct);

        return newCategoryResult;
    }
}
