namespace Contoso.Product.Api.Models.Domain;

public record OrderItem
{
    public int ProductId { get; init; }
    public string ProductName { get; init; } = string.Empty;
    public int Quantity { get; init; } = 1;
    public decimal UnitPrice { get; init; }
    public decimal LineTotal => Quantity * UnitPrice;
}
