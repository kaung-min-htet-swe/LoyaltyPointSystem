namespace LoyaltyPointSystem.Shared.Pagination;

public class PaginationRequest
{
    private const int MaxPageSize = 100;
    private const int DefaultCurrentPage = 1;
    private const int DefaultPageSize = 10;
    private const string DefaultSortBy = "createdAt";
    private const string DefaultOrderBy = "desc";

    private int _currentPage { get; set; } = DefaultCurrentPage;
    private int _pageSize { get; set; } = DefaultPageSize;

    public int Page
    {
        get => _currentPage;
        set => _currentPage = value < DefaultCurrentPage ? DefaultCurrentPage : value;
    }

    public int Size
    {
        get => _pageSize;
        set => _pageSize = value < DefaultPageSize
            ? DefaultPageSize
            : value > MaxPageSize
                ? MaxPageSize
                : value;
    }

    public string SortBy { get; set; } = DefaultSortBy;
    public string OrderBy { get; set; } = DefaultOrderBy;
}