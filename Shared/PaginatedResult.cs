namespace Shared
{
    public record PaginatedResult<TData>
        (int PageIndex, int PageSize, int totalCount, IEnumerable<TData> Data)
    {
    }
}
