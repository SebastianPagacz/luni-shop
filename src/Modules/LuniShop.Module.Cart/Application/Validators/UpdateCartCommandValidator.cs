using FluentValidation;
using LuniShop.Module.Cart.Application.Carts.Commands;

namespace LuniShop.Module.Cart.Application.Validators;

public class UpdateCartCommandValidator : AbstractValidator<UpdateCartCommand>
{
    public UpdateCartCommandValidator()
    {
        RuleForEach(x => x.ProductDtos)
            .SetValidator(new CartProductDtoValidator());

        RuleFor(x => x.ProductDtos)
            .Must(p => p.Select(product => product.ProductId).Distinct().Count() == p.Count)
            .When(x => x.ProductDtos is not null)
            .WithMessage("Products must be unique");
    }
}
