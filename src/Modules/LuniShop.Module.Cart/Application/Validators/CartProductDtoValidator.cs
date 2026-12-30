using FluentValidation;
using Products.Contracts.Models;

namespace LuniShop.Module.Cart.Application.Validators;

public class CartProductDtoValidator : AbstractValidator<ProductDto>
{
    public CartProductDtoValidator()
    {
        RuleFor(x => x.Stock)
            .GreaterThan(0)
            .WithMessage("Stock must be greater than 0.");
    }
}
