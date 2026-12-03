using Microsoft.AspNetCore.Mvc;

namespace AccountManagementService.Middleware;

public sealed class ExceptionHandlingMiddleware(
    RequestDelegate next,
    ILogger<ExceptionHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
        {
            logger.LogDebug("Request {TraceId} was cancelled by the client.", context.TraceIdentifier);
        }
        catch (Exception exception)
        {
            if (context.Response.HasStarted)
            {
                throw;
            }

            var statusCode = exception is ApiException apiException
                ? apiException.StatusCode
                : StatusCodes.Status500InternalServerError;
            if (statusCode >= StatusCodes.Status500InternalServerError)
            {
                logger.LogError(exception, "Request {TraceId} failed with status {StatusCode}.", context.TraceIdentifier, statusCode);
            }
            else
            {
                logger.LogWarning("Request {TraceId} returned status {StatusCode}: {Message}", context.TraceIdentifier, statusCode, exception.Message);
            }

            context.Response.Clear();
            context.Response.StatusCode = statusCode;
            context.Response.ContentType = "application/problem+json";

            var problem = new ProblemDetails
            {
                Status = statusCode,
                Title = statusCode >= StatusCodes.Status500InternalServerError
                    ? "An unexpected error occurred."
                    : exception.Message,
                Detail = statusCode >= StatusCodes.Status500InternalServerError
                    ? "The request could not be completed. Use the traceId to contact support."
                    : exception.Message,
                Instance = context.Request.Path
            };
            problem.Extensions["traceId"] = context.TraceIdentifier;

            await context.Response.WriteAsJsonAsync(problem, context.RequestAborted);
        }
    }
}
