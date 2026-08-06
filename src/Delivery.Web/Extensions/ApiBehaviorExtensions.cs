using Delivery.Web.Errors;
using Microsoft.AspNetCore.Mvc;

namespace Delivery.Web.Extensions;

public static class ApiBehaviorExtensions
{
    public static IMvcBuilder ConfigureApiErrorHandling(
        this IMvcBuilder builder)
    {
        builder.ConfigureApiBehaviorOptions(options =>
        {
            options.InvalidModelStateResponseFactory = context =>
            {
                var logger = context.HttpContext.RequestServices
                    .GetRequiredService<ILoggerFactory>()
                    .CreateLogger("Delivery.Web.Validation");

                var errors = context.ModelState
                    .Where(x => x.Value?.Errors.Count > 0)
                    .SelectMany(x => x.Value!.Errors.Select(error =>
                        new ApiErrorField
                        {
                            Field = x.Key,
                            Message = error.ErrorMessage
                        }))
                    .ToList();


                logger.LogWarning(
                    "Validation failed. Errors: {Count}",
                    errors.Count);


                return new BadRequestObjectResult(
                    new ApiErrorResponse(
                        400,
                        "Validation failed.",
                        "VALIDATION_ERROR",
                        errors));
            };
        });


        return builder;
    }
}