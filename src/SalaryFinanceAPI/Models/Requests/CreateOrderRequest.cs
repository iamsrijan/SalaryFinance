using Contoso.Product.Api.Models.Domain;

namespace Contoso.Product.Api.Models.Requests;

public class CreateOrderRequest
{
    public Customer Customer { get; set; } = new();
    public List<OrderItem> Items { get; set; } = new();
    public string? Notes { get; set; }
}
