using FluentValidation;
using LuniShop.Module.Products.Core.Application.Products.Commands;

namespace LuniShop.Module.Products.Core.Application.Validators;

public class CreateProductCommandValidator : AbstractValidator<CreateProductCommand>
{
    public CreateProductCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Name can't be null or white space.")
            .MaximumLength(256)
            .WithMessage("Name can't exceed 256 characters.");

        RuleFor(x => x.Price)
            .GreaterThan(0)
            .WithMessage("Amount can't be 0 or below.");

        RuleFor(x => x.Stock)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Stock can't be below 0");
    }
}
