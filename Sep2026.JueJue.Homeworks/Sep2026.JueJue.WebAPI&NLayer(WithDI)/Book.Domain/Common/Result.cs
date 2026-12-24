using System;
using System.Collections.Generic;
using System.Text;

namespace Book.Domain.Common;

// Represents the kind of outcome (used by the Controller to pick HTTP 200, 400, 404, 500, etc.)
public enum ResultStatus
{
    Success,
    ValidationError,
    NotFound,
    Conflict,
    SystemError
}

// Non-generic Result: used when an operation doesn't return data (e.g., Delete)
public class Result
{
    public bool IsSuccess { get; }

    // Computed properties so callers can check result.IsError or result.IsFailure
    public bool IsError => !IsSuccess;
    public bool IsFailure => IsError;

    public string Message { get; }
    public ResultStatus Status { get; }

    public Result(bool isSuccess, string message, ResultStatus status)
    {
        // Safety rule: a failed result must always explain why it failed
        if (!isSuccess && string.IsNullOrEmpty(message))
            throw new InvalidOperationException("Failure result must have an error message.");

        IsSuccess = isSuccess;
        Message = message;
        Status = status;
    }

    // Helper factory methods so you don't have to write "new Result(...)" everywhere
    public static Result Success(string message = "Success")
        => new(true, message, ResultStatus.Success);

    public static Result Failure(string error, ResultStatus status = ResultStatus.ValidationError)
        => new(false, error, status);
}

// Generic Result<T>: inherits from Result and adds a "Data" property to carry Business Objects (e.g., TblBook)
public class Result<T> : Result
{
    public T? Data { get; }

    public Result(bool isSuccess, T? data, string message, ResultStatus status)
        : base(isSuccess, message, status)
    {
        Data = data;
    }

    // Use this when returning data (e.g., GetBooks, GetBook, CreateBook)
    public static Result<T> Success(T value, string message = "Success")
        => new(true, value, message, ResultStatus.Success);

    // Use this when failing on a method that normally returns T (Data stays null/default)
    public static new Result<T> Failure(string error, ResultStatus status = ResultStatus.ValidationError)
        => new(false, default, error, status);
}
