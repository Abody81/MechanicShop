#pragma warning disable

using System.Diagnostics;

namespace MechanicShop.Domain.Results;

[DebuggerStepThrough]

public class Result : IResult, IValidationResult<Result>
{
    public bool IsSuccess { get; protected set; } = true;
    public List<Error> Errors { get; protected set; } = [];
    public bool IsFailure => !IsSuccess;

    protected Result() { }

    public static Result Success() => new() { IsSuccess = true };

    public static Result Failure(Error error) =>
       new()
       {
           IsSuccess = false,
           Errors = [new(error.ErrorType, error.ErrorCode, error.Message, error.Metadata)],
       };

    public static Result Failure(Result failedResult) => new() { IsSuccess = false, Errors = failedResult.Errors };

    public static Result Failure(List<Error> errors) => new() { IsSuccess = false, Errors = errors };

    public static Result Failure(ErrorType errorType, string errorCode, string message,
        Dictionary<string, object>? metadata = default) =>
        new()
        {
            IsSuccess = false,
            Errors = [new(errorType, errorCode, message, metadata)],
        };


    public void AddError(Error error)
    {
        IsSuccess = false;
        Errors.Add(new(error.ErrorType, error.ErrorCode, error.Message, error.Metadata));
    }

    public static implicit operator Result(Error error)
    => Failure(error);

    public static implicit operator Result(List<Error> errors)
    => Failure(errors);
}

[DebuggerStepThrough]
public class Result<T> : IResult<T>, IValidationResult<Result<T>>
{
    public T Value { get; private set; }
    public List<Error> Errors { get; protected set; } = [];
    public bool IsSuccess { get; protected set; } = true;
    public bool IsFailure => !IsSuccess;

    public static Result<T> Success(T data)
    => new() { IsSuccess = true, Value = data };

   
    public static Result<T> Failure(Error error) =>
     new()
     {
         IsSuccess = false,
         Errors = [new(error.ErrorType, error.ErrorCode, error.Message, error.Metadata)]
     };


    public static Result<T> Failure(Result<T> failedResult) 
    => new() {IsSuccess = false, Errors = failedResult.Errors };

    public static Result<T> Failure(Result failedResult) => new() { IsSuccess = false, Errors = failedResult.Errors };

    public static Result<T> Failure(List<Error> errors) => new() { IsSuccess = false, Errors = errors };


    public new static Result<T> Failure(ErrorType errorType, string errorCode, string message,
        Dictionary<string, object>? metadata = default)
        => new()
        {
            IsSuccess = false,
            Errors = [new(errorType, errorCode, message, metadata)]
        };


    public static Result<T> Failure(Error error, Dictionary<string, object>? additionalMetadata = default)
    {
        var mergedMetadata = error.Metadata is not null
            ? new Dictionary<string, object>(error.Metadata)
            : new Dictionary<string, object>();

        if (additionalMetadata is not null)
        {
            foreach (var kvp in additionalMetadata)
            {
                mergedMetadata.TryAdd(kvp.Key, kvp.Value);
            }
        }

        return new Result<T>
        {
            IsSuccess = false,
            Errors = [new(error.ErrorType, error.ErrorCode, error.Message, mergedMetadata)],
        };
    }

    public TResult Match<TResult>(Func<T, TResult> onSuccess, Func<List<Error>, TResult> onFailure)
    {
        if (IsSuccess)
            return onSuccess(Value!);
        else
            return onFailure(Errors);
    }

    public static implicit operator Result<T>(T value)
    => Success(value);

    public static implicit operator Result<T>(Error value)
    => Failure(value);

    public static implicit operator Result<T>(List<Error> value)
    => Failure(value);

}

public interface IValidationResult<TSelf>
{
    static abstract TSelf Failure(List<Error> errors);
}
