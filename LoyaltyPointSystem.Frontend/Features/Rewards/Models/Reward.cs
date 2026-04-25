namespace LoyaltyPointSystem.Frontend.Features.Rewards.Models;

public class Reward
{
    public Guid Id { get; set; }
    public Guid SystemId { get; set; }
    public string ItemId { get; set; } = string.Empty;
    public string ItemName { get; set; } = string.Empty;
    public string ItemCategory { get; set; } = string.Empty;
    public string RewardType { get; set; } = string.Empty;
    public int StockCount { get; set; }
    public int PointCost { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public DateTimeOffset? DeletedAt { get; set; }
    public bool IsActive { get; set; }
    public string? Description { get; set; }
}