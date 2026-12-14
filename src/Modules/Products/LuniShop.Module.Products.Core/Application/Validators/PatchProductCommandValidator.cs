using FluentValidation;
using LuniShop.Module.Products.Core.Application.Products.Commands;

namespace LuniShop.Module.Products.Core.Application.Validators;

public class PatchProductCommandValidator : AbstractValidator<PatchProductCommand>
{
    public PatchProductCommandValidator()
    {
        RuleFor(x => x.Name)
            .MaximumLength(256)
            .WithMessage("Name can't be null, white space or exceed 256 characters.");

        RuleFor(x => x.Price)
            .GreaterThan(0)
            .WithMessage("Amount can't be 0 or below.");

        RuleFor(x => x.Stock)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Stock can't be below 0");
    }
}
