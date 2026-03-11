namespace MiniERP.Application.Common.Models;

public sealed class PagedResult<T>
{
    public int PageNumber { get; init; }
    public int PageSize { get; init; }
    public int TotalCount { get; init; }
    public IReadOnlyCollection<T> Items { get; init; } = Array.Empty<T>();
}
