namespace exam_system.Features.Shared;

// Keep the legacy HTTP fields for existing consumers; new handlers use error codes.
public class RequestResponse
{
    public bool Success { get; init; }
    public bool IsSuccess
    {
        get { return Success; }
    }
    public int StatusCode { get; init; }
    public ErrorCode ErrorCode { get; init; }
    public IDictionary<string, string[]>? Errors { get; init; }

    public static RequestResponse OK(int statusCode = 200)
    {
        return new()
        { StatusCode = statusCode, Success = true };
    }

    public static RequestResponse Fail(int statusCode = 400,
        IDictionary<string, string[]>? errors = null)
    {
        return new()
        { StatusCode = statusCode, Errors = errors };
    }
}

public class RequestResponse<T> : RequestResponse
{
    public T? Data { get; init; }

    public static RequestResponse<T> OK(T data, int statusCode = 200)
    {
        return new()
        { Data = data, StatusCode = statusCode, Success = true };
    }

    public static new RequestResponse<T> Fail(int statusCode = 400,
        IDictionary<string, string[]>? errors = null)
    {
        return new()
        { StatusCode = statusCode, Errors = errors };
    }

    public static RequestResponse<T> Succeed(T data)
    {
        return new()
        { Data = data, Success = true, ErrorCode = ErrorCode.None };
    }

    public static RequestResponse<T> Failure(ErrorCode errorCode,
        IDictionary<string, string[]>? errors = null)
    {
        if (errorCode == ErrorCode.None)
            throw new ArgumentException("A failure must have an error code.", nameof(errorCode));
        return new() { ErrorCode = errorCode, Errors = errors };
    }
}
