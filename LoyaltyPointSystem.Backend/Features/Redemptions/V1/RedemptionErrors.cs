using LoyaltyPointSystem.Shared.errors;

namespace LoyaltyPointSystem.Backend.Features.Redemptions.V1;

public static class RedemptionErrors
{
    public static AppError NotFound(string message) => AppError.NotFound("Redemption.NotFound", message);
    public static AppError InsufficientPoints(string message) => AppError.Validation("Redemption.InsufficientPoints", message);
    public static AppError OutOfStock(string message) => AppError.Conflict("Redemption.OutOfStock", message);
    public static AppError InvalidStatus(string message) => AppError.Validation("Redemption.InvalidStatus", message);
}
