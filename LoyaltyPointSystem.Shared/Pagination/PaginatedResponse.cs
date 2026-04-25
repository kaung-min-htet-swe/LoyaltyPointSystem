using LoyaltyPointSystem.Shared.Result;

namespace LoyaltyPointSystem.Shared.Pagination;

public class PaginationMeta
{
    public int CurrentPage { get; set; }
    public int PageSize { get; set; }
    public int TotalPages { get; set; }
    public int TotalCount { get; set; }
}

public class PaginatedResponse<TData>
{
    public IEnumerable<TData> Data { get; set; }
    public PaginationMeta Meta { get; set; }

    public PaginatedResponse(PagedResult<TData> result)
    {
        Data = result.Data;
        Meta = new PaginationMeta
        {
            CurrentPage = result.CurrentPage,
            PageSize = result.PageSize,
            TotalCount = result.TotalCount,
            TotalPages = result.TotalPages,
        };
    }
}