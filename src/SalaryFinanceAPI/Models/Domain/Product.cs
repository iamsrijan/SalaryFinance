namespace Contoso.Product.Api.Models.Domain;

public record Product
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public decimal Price { get; init; } = 9.99m;
    public int StockQuantity { get; init; }
    public string Category { get; init; } = "General";
    public Dictionary<string, string> Metadata { get; init; } = new();
}
