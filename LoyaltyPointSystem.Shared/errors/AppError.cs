namespace LoyaltyPointSystem.Shared.errors;

public enum AppErrorType
{
    NotFound,
    Unauthorized,
    Conflict,
    ValidationErr,
    SystemErr,
    Forbidden,
}

public class AppError
{
    public AppErrorType ErrType { get; }
    public string ErrCode { get; }
    public string Message { get; }

    private AppError(AppErrorType errType, string errCode, string message)
    {
        ErrType = errType;
        ErrCode = errCode;
        Message = message;
    }

    public static AppError NotFound(string errCode, string message) => new AppError(AppErrorType.NotFound, errCode, message);
    public static AppError Validation(string errCode, string message) => new AppError(AppErrorType.ValidationErr, errCode, message);
    public static AppError Unauthorized(string errCode, string message) => new AppError(AppErrorType.Unauthorized, errCode, message);
    public static AppError SystemError(string errCode, string messaeg) => new AppError(AppErrorType.SystemErr, errCode, messaeg);
    public static AppError Conflict(string errCode, string messaeg) => new AppError(AppErrorType.Conflict, errCode, messaeg);
    public static AppError Forbidden(string errCode, string messaeg) => new AppError(AppErrorType.Forbidden, errCode, messaeg);
}
