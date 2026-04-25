using LoyaltyPointSystem.Shared.Pagination;

namespace LoyaltyPointSystem.Frontend.Features.Redemptions.Models;

public enum RedemptionStatus
{
    Pending,
    Approved,
    Rejected,
    Cancelled
}

public class RedemptionDto
{
    public Guid Id { get; set; }
    public int PointsSpent { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? RewardType { get; set; }
    public string? ExternalUserId { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}

public class RedemptionDetailsModel : RedemptionDto
{
    public Guid SystemId { get; set; }
    public Guid AccountId { get; set; }
    public Guid RewardId { get; set; }
    public string RewardItemName { get; set; } = string.Empty;
    public List<RedemptionStatusHistoryDto> StatusHistory { get; set; } = new();
}

public class RedemptionStatusHistoryDto
{
    public Guid Id { get; set; }
    public string? OldStatus { get; set; }
    public string NewStatus { get; set; } = string.Empty;
    public string? ChangedBy { get; set; }
    public string? ChangeReason { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}

public class CreateRedemptionModel
{
    public Guid SystemId { get; set; }
    public Guid AccountId { get; set; }
    public Guid RewardId { get; set; }
}

public class GetRedemptionsModel : PaginationRequest
{
    public Guid? SystemId { get; set; }
    public Guid? AccountId { get; set; }
    public string? Status { get; set; }
    public string? SearchTerm { get; set; }
}
