using Delivery.Web.Errors.Exceptions;
using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;

namespace Delivery.Web.Errors;

public class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger = logger;

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var response = exception switch
        {
            ValidationException validationException => HandleValidation(validationException),
            OrderNotFoundException => HandleOrderNotFound(),
            InvalidOrderNumberException => HandleInvalidOrderNumber(),
            _ => HandleUnexpected(exception),
        };

        httpContext.Response.StatusCode = response.StatusCode;
        await httpContext.Response.WriteAsJsonAsync(response, cancellationToken);

        return true;
    }

    private ApiErrorResponse HandleValidation(ValidationException exception)
    {
        _logger.LogWarning(
            "Validation failed: {ErrorCount} error(s).",
            exception.Errors.Count());

        var errors = exception.Errors
            .Select(e => new ApiErrorField
            {
                Field = ToCamelCasePath(e.PropertyName),
                Message = e.ErrorMessage
            })
            .ToList();

        return new ApiErrorResponse(400, "Validation failed.", "VALIDATION_ERROR", errors);
    }

    private ApiErrorResponse HandleOrderNotFound()
    {
        _logger.LogInformation("Order not found: the requested order number does not exist.");

        return new ApiErrorResponse(404, "Order not found.", "ORDER_NOT_FOUND");
    }

    private ApiErrorResponse HandleInvalidOrderNumber()
    {
        _logger.LogInformation("Invalid order number format: the request was rejected.");

        return new ApiErrorResponse(400, "Invalid order number format.", "INVALID_ORDER_NUMBER");
    }

    private ApiErrorResponse HandleUnexpected(Exception exception)
    {
        _logger.LogError(exception, "An unexpected error occurred while processing the request.");

        return new ApiErrorResponse(
            500,
            "An unexpected error occurred.",
            "INTERNAL_SERVER_ERROR");
    }

    private static string ToCamelCasePath(string propertyName)
    {
        return string.Join(
            ".",
            propertyName.Split('.').Select(segment =>
                char.ToLowerInvariant(segment[0]) + segment.Substring(1)));
    }
}