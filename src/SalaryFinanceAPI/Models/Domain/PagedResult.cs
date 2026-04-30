namespace Contoso.Product.Api.Models.Domain;

public class PagedResult<T> where T : class
{
    public List<T> Items { get; set; } = new();
    public int TotalCount { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 25;
    public bool HasNextPage => Page * PageSize < TotalCount;
}
