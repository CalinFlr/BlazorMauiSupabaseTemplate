namespace AppName.Domain.Common;

public class Result
{
    public bool IsSuccess { get; }
    public bool IsFailure => !IsSuccess;
    public string? Error { get; }
    public ResultErrorType? ErrorType { get; }

    protected Result(bool isSuccess, string? error, ResultErrorType? errorType)
    {
        IsSuccess = isSuccess;
        Error = error;
        ErrorType = errorType;
    }

    public static Result Success() => new(true, null, null);
    public static Result Failure(string error) => new(false, error, ResultErrorType.Validation);
    public static Result NotFound(string error) => new(false, error, ResultErrorType.NotFound);
    public static Result Conflict(string error) => new(false, error, ResultErrorType.Conflict);
    public static Result Forbidden(string error) => new(false, error, ResultErrorType.Forbidden);
}

public class Result<T> : Result
{
    public T? Value { get; }

    private Result(bool isSuccess, T? value, string? error, ResultErrorType? errorType)
        : base(isSuccess, error, errorType) => Value = value;

    public static Result<T> Success(T value) => new(true, value, null, null);
    public new static Result<T> Failure(string error) => new(false, default, error, ResultErrorType.Validation);
    public new static Result<T> NotFound(string error) => new(false, default, error, ResultErrorType.NotFound);
    public new static Result<T> Conflict(string error) => new(false, default, error, ResultErrorType.Conflict);
    public new static Result<T> Forbidden(string error) => new(false, default, error, ResultErrorType.Forbidden);
}

public enum ResultErrorType
{
    Validation = 0,
    NotFound = 1,
    Conflict = 2,
    Forbidden = 3
}
