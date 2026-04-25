using LoyaltyPointSystem.Shared.errors;

namespace LoyaltyPointSystem.Backend.Features.Rules.V1;

public static class RuleErrors
{
    public static AppError NotFound(string message) => AppError.NotFound("Rule.NotFound", message);
    public static AppError Conflict(string message) => AppError.Conflict("Rule.Conflit", message);
}