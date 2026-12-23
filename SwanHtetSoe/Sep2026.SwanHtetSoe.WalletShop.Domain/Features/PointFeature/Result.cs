namespace Sep2026.WalletShop.Domain.Features.PointFeature;

public class Result
{
    public bool IsSuccess  { get; protected set; }
    public bool IsDisabled { get; protected set; }
    public string? Error   { get; protected set; }

    protected Result() { }

    public static Result Ok()                  => new() { IsSuccess = true };
    public static Result Disabled()            => new() { IsDisabled = true };
    public static Result Failure(string error) => new() { Error = error };

    public Result<T> To<T>() => IsDisabled
        ? Result<T>.Disabled()
        : Result<T>.Failure(Error!);

    public void Match(
        Action         success,
        Action         disabled,
        Action<string> failure)
    {
        if (IsSuccess)  { success();  return; }
        if (IsDisabled) { disabled(); return; }
        failure(Error!);
    }
}

public class Result<T> : Result
{
    public T? Value { get; private set; }

    public static Result<T> Ok(T value)           => new() { IsSuccess = true,  Value = value };
    public static new Result<T> Disabled()        => new() { IsDisabled = true };
    public static new Result<T> Failure(string error) => new() { Error = error };

    public void Match(
        Action<T>      success,
        Action         disabled,
        Action<string> failure)
    {
        if (IsSuccess)  { success(Value!); return; }
        if (IsDisabled) { disabled();      return; }
        failure(Error!);
    }
}

