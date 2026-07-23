namespace ResultAnalysisSystem.Common.Models;

public readonly record struct Result
{
    public bool IsSuccess { get; }

    public bool IsFailure => !IsSuccess;

    public Error[] Errors { get; }

    public Error FirstError => Errors.Length > 0 ? Errors[0] : Error.None;

    private Result(bool isSuccess, Error[] errors)
    {
        IsSuccess = isSuccess;
        Errors = errors;
    }

    public static Result Success()
    {
        return new Result(true, []);
    }

    public static Result Failure(params Error[] errors)
    {
        return new Result(false, errors);
    }

    public static Result NotFound(params Error[] errors)
    {
        return new Result(false, errors);
    }

    public static Result BadRequest(params Error[] errors)
    {
        return new Result(false, errors);
    }

    public static Result Conflict(params Error[] errors)
    {
        return new Result(false, errors);
    }

    public static Result Unauthorized(params Error[] errors)
    {
        return new Result(false, errors);
    }

    public static Result Combine(params Result[] results)
    {
        return results.Any(r => !r.IsSuccess)
            ? Failure([.. results.Where(r => !r.IsSuccess).SelectMany(r => r.Errors)])
            : Success();
    }
}

public readonly record struct Result<T>
{
    public bool IsSuccess { get; }

    public bool IsFailure => !IsSuccess;

    public T? Value { get; }

    public Error[] Errors { get; }

    public Error FirstError => Errors.Length > 0 ? Errors[0] : Error.None;

    private Result(bool isSuccess, T? value, Error[] errors)
    {
        IsSuccess = isSuccess;
        Value = value;
        Errors = errors;
    }

    public static Result<T> Success(T value)
    {
        return new Result<T>(true, value, []);
    }

    public static Result<T> Failure(params Error[] errors)
    {
        return new Result<T>(false, default, errors);
    }

    public static Result<T> NotFound(params Error[] errors)
    {
        return new Result<T>(false, default, errors);
    }

    public static Result<T> BadRequest(params Error[] errors)
    {
        return new Result<T>(false, default, errors);
    }

    public static Result<T> Conflict(params Error[] errors)
    {
        return new Result<T>(false, default, errors);
    }

    public static Result<T> Unauthorized(params Error[] errors)
    {
        return new Result<T>(false, default, errors);
    }

    public Result<K> Map<K>(Func<T, K> map)
    {
        return IsSuccess
            ? Result<K>.Success(map(Value!))
            : Result<K>.Failure(Errors);
    }

    public Result<K> Bind<K>(Func<T, Result<K>> next)
    {
        return IsSuccess
            ? next(Value!)
            : Result<K>.Failure(Errors);
    }

    public Result<T> Ensure(Func<T, bool> predicate, Error error)
    {
        return IsSuccess && !predicate(Value!)
            ? Failure(error)
            : this;
    }
}