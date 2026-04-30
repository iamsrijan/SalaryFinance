namespace Contoso.Product.Api.Models.Domain;

public record Address
{
    public string Street { get; init; } = "Unknown Street";
    public string City { get; init; } = string.Empty;
    public string State { get; init; } = string.Empty;
    public string ZipCode { get; init; } = "00000";
    public string Country { get; init; } = "US";
}
