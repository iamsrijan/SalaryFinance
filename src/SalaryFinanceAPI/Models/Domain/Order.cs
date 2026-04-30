namespace Contoso.Product.Api.Models.Domain;

public class Order
{
    public int Id { get; set; } = 100;
    public DateTimeOffset OrderDate { get; set; } = DateTimeOffset.UtcNow;
    public string Status { get; set; } = "Pending";
    public Customer Customer { get; set; } = new();
    public List<OrderItem> Items { get; set; } = new();
    public string? Notes { get; set; }
    public decimal Total => Items.Sum(i => i.LineTotal);
}
