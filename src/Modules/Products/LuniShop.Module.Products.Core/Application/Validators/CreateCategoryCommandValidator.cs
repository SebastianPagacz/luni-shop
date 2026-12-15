using FluentValidation;
using LuniShop.Module.Products.Core.Application.Categories.Commands;

namespace LuniShop.Module.Products.Core.Application.Validators;

public class CreateCategoryCommandValidator : AbstractValidator<CreateCategoryCommand>
{
    public CreateCategoryCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Category name can't be null or white space");
    }
}
