using LoyaltyPointSystem.Backend.Shared.Mappers;
using LoyaltyPointSystem.Shared.errors;

namespace LoyaltyPointSystem.Backend.Extensions;

public static class ErrorMappingExtension
{
    public static IServiceCollection AddErrorMappings(this IServiceCollection services)
    {
        AppErrorHttpMapper.Register(AppErrorType.SystemErr, StatusCodes.Status500InternalServerError);
        AppErrorHttpMapper.Register(AppErrorType.NotFound, StatusCodes.Status404NotFound);
        AppErrorHttpMapper.Register(AppErrorType.Unauthorized, StatusCodes.Status401Unauthorized);
        AppErrorHttpMapper.Register(AppErrorType.ValidationErr, StatusCodes.Status400BadRequest);
        AppErrorHttpMapper.Register(AppErrorType.Forbidden, StatusCodes.Status403Forbidden);
        AppErrorHttpMapper.Register(AppErrorType.Conflict, StatusCodes.Status409Conflict);

        return services;
    }
}