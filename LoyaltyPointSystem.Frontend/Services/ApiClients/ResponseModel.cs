namespace LoyaltyPointSystem.Frontend.Services.ApiClients;

public class ResponseModel<TData>
{
    public TData? Data { get; set; }
    public string Message { get; set; } = string.Empty;
    public bool IsSuccess { get; set; }

    public static ResponseModel<TData> Success(TData data, string message)
    {
        return new ResponseModel<TData>
        {
            Data = data,
            Message = message,
            IsSuccess = true
        };
    }

    public static ResponseModel<TData> Failure(string message)
    {
        return new ResponseModel<TData>
        {
            Data = default,
            Message = message,
            IsSuccess = false
        };
    }
}

public class ResponseModel
{
    public string Message { get; set; } = string.Empty;
    public bool IsSuccess { get; set; }

    public static ResponseModel Success(string message)
    {
        return new ResponseModel
        {
            Message = message,
            IsSuccess = true
        };
    }

    public static ResponseModel Failure(string message)
    {
        return new ResponseModel
        {
            Message = message,
            IsSuccess = false
        };
    }
}