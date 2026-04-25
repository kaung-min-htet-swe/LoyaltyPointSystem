namespace LoyaltyPointSystem.Frontend.Features.Rewards.Models;

public class CreateRewardModel
{
    public Guid SystemId { get; set; }
    public string ItemId { get; set; } = string.Empty;
    public string ItemName { get; set; } = string.Empty;
    public string ItemCategory { get; set; } = string.Empty;
    public string RewardType { get; set; } = string.Empty;
    public int StockCount { get; set; }
    public int PointCost { get; set; }
}