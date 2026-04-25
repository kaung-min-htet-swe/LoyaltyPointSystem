using LoyaltyPointSystem.Shared.Pagination;

namespace LoyaltyPointSystem.Frontend.Features.Systems.Models;

public class GetSystemsModel : PaginationRequest
{
    public string? SearchTerm { get; set; }
    public string? Status { get; set; }
}
