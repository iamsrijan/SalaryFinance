namespace Contoso.Product.Api.Models.Domain;

public class Customer
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public Address ShippingAddress { get; set; } = new();
    public Address BillingAddress { get; set; } = new();
    public string LoyaltyTier { get; set; } = "Bronze";
}
