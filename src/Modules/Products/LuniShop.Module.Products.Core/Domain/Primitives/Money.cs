using LuniShop.Shared.Abstractions.Results;

namespace LuniShop.Module.Products.Core.Domain.Primitives;

public sealed record Money
{
    public decimal Amount { get; init; }
    public string Currency { get; init; } = string.Empty;

    private Money(decimal amount, string currency)
    {
        Amount = amount;
        Currency = currency;
    }
    private Money() {}

    public static Result<Money> CreatePln(decimal amount)
    {
        var roundedAmount = Math.Round(amount, 2, MidpointRounding.AwayFromZero);
        if (roundedAmount <= 0)
            return ResultFactory.Failure<Money>("Amount can't be 0 or below.");

        return ResultFactory.Success(new Money(roundedAmount, "PLN"));
    }
}
