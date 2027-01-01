namespace MT.PosSystem.NLayer.Domain.Common;

public enum ErrorType
{
    None,
    Validation,
    NotFound,
    Conflict,
    Disabled,
    ServiceUnavailable
}

public class Result<T>
{
    public bool IsSuccess { get; private set; }
    public T? Data { get; private set; }
    public string ErrorMessage { get; private set; }
    public ErrorType ErrorType { get; private set; }

    private Result(
        bool isSuccess,
        T? data,
        string errorMessage,
        ErrorType errorType)
    {
        IsSuccess = isSuccess;
        Data = data;
        ErrorMessage = errorMessage;
        ErrorType = errorType;
    }

    public static Result<T> Success(T data)
    {
        return new Result<T>(
            true,
            data,
            string.Empty,
            ErrorType.None);
    }

    public static Result<T> Failure(
        string errorMessage,
        ErrorType errorType)
    {
        return new Result<T>(
            false,
            default,
            errorMessage,
            errorType);
    }
}
