using LoyaltyPointSystem.Shared.errors;

namespace LoyaltyPointSystem.Backend.Shared.Mappers;

public static class AppErrorHttpMapper
{
    private static readonly Dictionary<AppErrorType, int> Mappings = new();

    public static void Register(AppErrorType errorType, int statusCode)
    {
        Mappings[errorType] = statusCode;
    }

    public static int GetStatusCode(AppErrorType errorType)
    {
        return Mappings.GetValueOrDefault(errorType, StatusCodes.Status500InternalServerError);
    }
}