using System.Net;
using System.Text.Json;
using APPG.Api.Core.Exceptions;

namespace APPG.Api.Middleware;

public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;

    public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An unhandled exception has occurred.");
            await HandleExceptionAsync(context, ex);
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";

        var statusCode = (int)HttpStatusCode.InternalServerError;
        var errorType = "InternalServerError";
        var message = "An unexpected error occurred.";

        switch (exception)
        {
            case NotFoundException notFoundException:
                statusCode = (int)HttpStatusCode.NotFound;
                errorType = "NotFound";
                message = notFoundException.Message;
                break;
            case ForbiddenException forbiddenException:
                statusCode = (int)HttpStatusCode.Forbidden;
                errorType = "Forbidden";
                message = forbiddenException.Message;
                break;
            case UnauthorizedException unauthorizedException:
                statusCode = (int)HttpStatusCode.Unauthorized;
                errorType = "Unauthorized";
                message = unauthorizedException.Message;
                break;
            case ValidationException validationException:
                statusCode = (int)HttpStatusCode.BadRequest;
                errorType = "ValidationError";
                message = validationException.Message;
                break;
            default:
                message = exception.Message; // Should be generalized in production, left for developer visibility here
                break;
        }

        context.Response.StatusCode = statusCode;

        var result = JsonSerializer.Serialize(new
        {
            error = errorType,
            message = message,
            statusCode = statusCode
        });

        return context.Response.WriteAsync(result);
    }
}
