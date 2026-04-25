using Microsoft.AspNetCore.Components;

namespace LoyaltyPointSystem.Frontend.Components;

public abstract class UriStateComponentBase : ComponentBase
{
    [Inject] protected NavigationManager Navigation { get; set; } = default!;

    [Parameter]
    [SupplyParameterFromQuery(Name = "q")]
    public string SearchTerm { get; set; } = string.Empty;

    [Parameter]
    [SupplyParameterFromQuery(Name = "page")]
    public int CurrentPage { get; set; } = 1;

    [Parameter]
    [SupplyParameterFromQuery(Name = "size")]
    public int PageSize { get; set; } = 10;

    protected override void OnParametersSet()
    {
        SearchTerm ??= string.Empty;

        if (CurrentPage <= 0)
            CurrentPage = 1;

        if (PageSize <= 0)
            PageSize = 10;
    }

    private void UpdateUrlState(string term, int page = 1, int size = 10)
    {
        var queries = new Dictionary<string, object?>
        {
            { "q", term },
            { "page", page },
            { "size", size }
        };
        var newUrl = Navigation.GetUriWithQueryParameters(queries);
        Navigation.NavigateTo(newUrl, replace: false);
    }

    protected void HandleQueryChanged(string key, string value)
    {
        var queries = new Dictionary<string, object?>
        {
            [key] = value
        };
        var newUrl = Navigation.GetUriWithQueryParameters(queries);
        Navigation.NavigateTo(newUrl, replace: false);
    }

    protected void HandleSearchTermChanged(string term)
    {
        UpdateUrlState(term, CurrentPage, PageSize);
    }

    protected void HandlePageChanged(int page)
    {
        UpdateUrlState(SearchTerm, page, PageSize);
    }

    protected void HandlePageSizeChanged(int size)
    {
        UpdateUrlState(SearchTerm, CurrentPage, size);
    }
}