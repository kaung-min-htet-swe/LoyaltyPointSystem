namespace LoyaltyPointSystem.Frontend.Features.Rewards.Models;

public class RewardDetailsModel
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
