namespace Products.Contracts.Models;

public record ProductDto
{
    public Guid ProductId { get; init; }
    public int Stock { get; init; }
}
