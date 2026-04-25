using LoyaltyPointSystem.Shared.errors;

namespace LoyaltyPointSystem.Backend.Features.Systems.V1;

public static class SystemErrors
{
    public static AppError NotFound(string message) => AppError.NotFound("System.NotFound", message);
    public static AppError Conflict(string message) => AppError.Conflict("System.Conflict", message);
}
