namespace Contoso.Product.Api.Models.Requests;

public record CreateProductRequest
{
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public decimal Price { get; init; }
    public int StockQuantity { get; init; }
    public string Category { get; init; } = "General";
    public Dictionary<string, string> Metadata { get; init; } = new();
}
