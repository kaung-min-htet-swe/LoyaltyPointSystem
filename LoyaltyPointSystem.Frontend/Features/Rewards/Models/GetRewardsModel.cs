namespace LoyaltyPointSystem.Frontend.Features.Rewards.Models;

public class GetRewardsModel
{
    public Guid SystemId { get; set; }
    public string SearchTerm { get; set; } = string.Empty;
    public string? Status { get; set; }
    public int CurrentPage { get; set; } = 1;
    public int PageSize { get; set; } = 10;

    public string ToQuery()
    {
        var q = $"?systemId={SystemId}&searchTerm={Uri.EscapeDataString(SearchTerm)}&page={CurrentPage}&size={PageSize}";
        if (Status != null && Status.Equals("active", StringComparison.CurrentCultureIgnoreCase))
        {
            q += "&isActive=true";
        }

        if (Status != null && Status.Equals("inactive", StringComparison.CurrentCultureIgnoreCase))
        {
            q += "&isActive=false";
        }

        return q;
    }
}