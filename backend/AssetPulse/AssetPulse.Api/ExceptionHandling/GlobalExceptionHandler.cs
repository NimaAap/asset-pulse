using AssetPulse.Application.Common.Exceptions;
using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;

namespace AssetPulse.Api.ExceptionHandling
{
    public sealed class GlobalExceptionHandler(
     ILogger<GlobalExceptionHandler> logger)
     : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext,
            Exception exception,
            CancellationToken cancellationToken)
        {
            var traceId = httpContext.TraceIdentifier;

            var extensions = new Dictionary<string, object?>
            {
                ["traceId"] = traceId
            };

            if (exception is ValidationException validationException)
            {
                var errors = validationException.Errors
                    .GroupBy(x => x.PropertyName)
                    .ToDictionary(
                        x => x.Key,
                        x => x.Select(e => e.ErrorMessage)
                            .Distinct()
                            .ToArray());

                logger.LogDebug(
                    "Request validation failed. TraceId: {TraceId}",
                    traceId);

                await Results.ValidationProblem(
                    errors,
                    title: "Validation failed.",
                    extensions: extensions)
                    .ExecuteAsync(httpContext);

                return true;
            }

            if (exception is NotFoundException notFoundException)
            {
                await Results.Problem(
                    statusCode: StatusCodes.Status404NotFound,
                    title: "Resource not found.",
                    detail: notFoundException.Message,
                    extensions: extensions)
                    .ExecuteAsync(httpContext);

                return true;
            }

            logger.LogError(
                exception,
                "Unhandled exception. TraceId: {TraceId}",
                traceId);

            await Results.Problem(
                statusCode: StatusCodes.Status500InternalServerError,
                title: "An unexpected error occurred.",
                extensions: extensions)
                .ExecuteAsync(httpContext);

            return true;
        }
    }
}
