namespace Delivery.Web.Errors;

public class ApiErrorResponse
{
    public ApiErrorResponse(
        int statusCode,
        string message,
        string errorCode,
        IReadOnlyList<ApiErrorField>? errors = null)
    {
        StatusCode = statusCode;
        Message = message;
        ErrorCode = errorCode;
        Errors = errors;
    }

    public int StatusCode { get; }

    public string Message { get; }

    public string ErrorCode { get; }

    public IReadOnlyList<ApiErrorField>? Errors { get; }
}
