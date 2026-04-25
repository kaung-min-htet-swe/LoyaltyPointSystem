using LoyaltyPointSystem.Shared.errors;

namespace LoyaltyPointSystem.Backend.Features.Accounts.V1;

public static class AccountErrors
{
    public static AppError NotFound(string message) => AppError.NotFound("Account.NotFound", message);
    public static AppError Conflict(string message) => AppError.Conflict("Account.Conflict", message);
}
