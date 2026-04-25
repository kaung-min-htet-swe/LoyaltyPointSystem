using LoyaltyPointSystem.Shared.errors;

namespace LoyaltyPointSystem.Backend.Features.Rewards.V1;

public static class RewardErrors
{
    public static AppError NotFound(string message) => AppError.NotFound("Reward.NotFound", message);
    public static AppError Conflict(string message) => AppError.Conflict("Reward.Conflict", message);
}
