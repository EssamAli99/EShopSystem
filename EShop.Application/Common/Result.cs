namespace EShop.Application.Common;

public class Result<T>
{
    public bool IsSuccess { get; init; }
    public T? Value { get; init; }
    public List<string>? Errors { get; init; }

    public static Result<T> Success(T value) => new() { IsSuccess = true, Value = value };
    public static Result<T> Failure(List<string> errors) => new() { IsSuccess = false, Errors = errors };
}
