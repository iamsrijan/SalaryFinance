namespace Contoso.Product.Api.Models.Domain;

public class GenericWrapper<T> where T : class
{
    public T Data { get; set; } = default!;
    public DateTimeOffset Timestamp { get; set; } = DateTimeOffset.UtcNow;
    public string? CorrelationId { get; set; }
    public Dictionary<string, string> Tags { get; set; } = new();
}
