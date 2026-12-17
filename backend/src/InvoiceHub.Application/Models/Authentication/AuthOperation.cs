public sealed record AuthOperation<T>(int StatusCode, string? Message, T? Value)
{
    public bool Succeeded => StatusCode is >= 200 and < 300;
    public static AuthOperation<T> Success(T value, int statusCode = 200, string? message = null) => new(statusCode, message, value);
    public static AuthOperation<T> Failure(int statusCode, string message) => new(statusCode, message, default);
}