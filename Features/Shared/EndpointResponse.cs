namespace exam_system.Features.Shared;

public class EndpointResponse
{
    public bool Success { get; init; }
    public int StatusCode { get; init; }
    public ErrorCode ErrorCode { get; init; }
    public IDictionary<string, string[]>? Errors { get; init; }
    public string? Message { get; init; } = "";
    public DateTime TimeStamp { get; init; } = DateTime.UtcNow;

    public static EndpointResponse OK(int statusCode = 200, string msg = "")
    {
        return new()
        { StatusCode = statusCode, Success = true, Message = msg };
    }

    public static EndpointResponse Fail(int statusCode = 400, string msg = "",
        IDictionary<string, string[]>? errors = null)
    {
        return new()
        { StatusCode = statusCode, Errors = errors, Message = msg };
    }
}

public class EndpointResponse<T> : EndpointResponse
{
    public T? Data { get; init; }

    public static EndpointResponse<T> OK(T data, int statusCode = 200, string msg = "")
    {
        return new()
        { Data = data, StatusCode = statusCode, Success = true, Message = msg };
    }

    public static new EndpointResponse<T> Fail(int statusCode = 400, string msg = "",
        IDictionary<string, string[]>? errors = null)
    {
        return new()
        { StatusCode = statusCode, Errors = errors, Message = msg };
    }
}
