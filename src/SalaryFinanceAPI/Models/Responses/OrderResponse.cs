using Contoso.Product.Api.Models.Domain;

namespace Contoso.Product.Api.Models.Responses;

public class OrderResponse
{
    public int Id { get; set; }
    public DateTimeOffset OrderDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public Customer Customer { get; set; } = new();
    public List<OrderItem> Items { get; set; } = new();
    public decimal Total { get; set; }
    public string? Notes { get; set; }

    public static OrderResponse FromOrder(Order order) => new()
    {
        Id = order.Id,
        OrderDate = order.OrderDate,
        Status = order.Status,
        Customer = order.Customer,
        Items = order.Items,
        Total = order.Total,
        Notes = order.Notes
    };
}
