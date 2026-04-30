namespace Contoso.Product.Api.Models.Requests;

public class UpdateOrderStatusRequest
{
    public string Status { get; set; } = string.Empty;
    public string? Reason { get; set; }
}
