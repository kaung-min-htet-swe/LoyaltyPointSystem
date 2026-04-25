using System;
using LoyaltyPointSystem.Shared.Pagination;

namespace LoyaltyPointSystem.Frontend.Features.Accounts.Models;

public class GetAccountsModel : PaginationRequest
{
    public Guid SystemId { get; set; }
    public string SearchTerm { get; set; } = string.Empty;
    public string? Status { get; set; }
}
