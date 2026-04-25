using LoyaltyPointSystem.Shared.Pagination;

namespace LoyaltyPointSystem.Backend.Features.Rewards.V1;

public class RewardDto
{
    public Guid Id { get; set; }
    public string RewardType { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public int StockCount { get; set; }
    public int PointCost { get; set; }
}

public class RewardDetails
{
    public Guid Id { get; set; }
    public string ItemId { get; set; } = string.Empty;
    public string ItemName { get; set; } = string.Empty;
    public string ItemCategory { get; set; } = string.Empty;
    public string RewardType { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public int StockCount { get; set; }
    public int PointCost { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}

public class CreateRewardRequest
{
    public Guid SystemId { get; set; }
    public string ItemId { get; set; } = string.Empty;
    public string ItemName { get; set; } = string.Empty;
    public string ItemCategory { get; set; } = string.Empty;
    public string RewardType { get; set; } = string.Empty;
    public int StockCount { get; set; }
    public int PointCost { get; set; }
}

public class CreateRewardResponse
{
    public Guid Id { get; set; }
}

public class UpdateRewardRequest
{
    public Guid RewardId { get; set; }
    public int StockCount { get; set; }
    public int PointCost { get; set; }
}

public class GetRewardsRequest : PaginationRequest
{
    public Guid SystemId { get; set; }
    public string? RewardType { get; set; }
    public string? ItemCategory { get; set; }
    public bool? Active { get; set; }
    public string? SearchTerm { get; set; }
}

public class GetRewardByIdRequest
{
    public Guid RewardId { get; set; }
}

public class DeleteRewardRequest
{
    public Guid RewardId { get; set; }
}

public class DeOrActivateRewardRequest
{
    public Guid RewardId { get; set; }
}