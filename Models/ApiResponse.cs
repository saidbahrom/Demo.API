namespace Demo.API.Models;

public record ApiResponse<T>(
    bool success,
    T? data,
    string? message,
    string? traceId,
    IEnumerable<string>? errors)
{
    public static ApiResponse<T> Success(T data, string? message = null)
        => new(true, data, message, null, null);

    public static ApiResponse<T> Failure(
        string message,
        string? traceId = null,
        IEnumerable<string>? errors = null)
        => new(false, default, message, traceId, errors);
}

