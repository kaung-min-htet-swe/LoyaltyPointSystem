using LoyaltyPointSystem.Shared.errors;

namespace LoyaltyPointSystem.Shared.Result;

public class Result<TValue>
{
    public bool IsSuccess { get; }
    public TValue? Data { get; }
    public AppError? Error { get; }

    public Result(bool isSuccess, TValue? data, AppError? error)
    {
        IsSuccess = isSuccess;
        Data = data;
        Error = error;
    }

    public static Result<TValue> Success(TValue data) => new Result<TValue>(true, data, null);
    public static Result<TValue> Failure(AppError appError) => new Result<TValue>(false, default, appError);
}

public class Result
{
    public bool IsSuccess { get; }
    public AppError? Error { get; }

    public Result(bool isSuccess, AppError? error)
    {
        IsSuccess = isSuccess;
        Error = error;
    }

    public static Result Success() => new Result(true, null);
    public static Result Failure(AppError appError) => new Result(false, appError);
}