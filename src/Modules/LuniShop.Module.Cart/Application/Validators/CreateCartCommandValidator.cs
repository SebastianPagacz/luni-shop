using FluentValidation;
using LuniShop.Module.Cart.Application.Carts.Commands;

namespace LuniShop.Module.Cart.Application.Validators;

public class CreateCartCommandValidator : AbstractValidator<CreateCartCommand>
{
    public CreateCartCommandValidator()
    {
        RuleForEach(x => x.ProductDtos)
            .SetValidator(new CartProductDtoValidator());
    }
}
