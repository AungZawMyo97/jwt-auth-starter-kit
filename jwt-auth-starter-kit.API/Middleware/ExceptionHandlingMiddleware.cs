namespace jwt_auth_starter_kit.API.Middleware;

using jwt_auth_starter_kit.API.Models;
using System.Net;
using System.Text.Json;

/// <summary>
/// Global exception handling middleware.
/// Catches unhandled exceptions and returns structured error responses.
/// </summary>
public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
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
        catch (Exception exception)
        {
            await HandleExceptionAsync(context, exception);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        _logger.LogError(
            exception,
            "Unhandled exception while processing {Method} {Path}. TraceId: {TraceId}",
            context.Request.Method,
            context.Request.Path,
            context.TraceIdentifier);

        context.Response.ContentType = "application/json";

        var response = new ApiErrorResponse();

        // Customize response based on exception type
        switch (exception)
        {
            case ArgumentNullException argNullEx:
                context.Response.StatusCode = StatusCodes.Status400BadRequest;
                response.Message = "Invalid request: Missing required field.";
                response.Errors.Add(argNullEx.ParamName ?? exception.Message);
                break;

            case ArgumentException argEx:
                context.Response.StatusCode = StatusCodes.Status400BadRequest;
                response.Message = "Invalid request: Invalid input provided.";
                response.Errors.Add(argEx.Message);
                break;

            case InvalidOperationException invalidOpEx:
                context.Response.StatusCode = StatusCodes.Status400BadRequest;
                response.Message = "Operation failed.";
                response.Errors.Add(invalidOpEx.Message);
                break;

            case KeyNotFoundException keyNotFoundEx:
                context.Response.StatusCode = StatusCodes.Status404NotFound;
                response.Message = "Resource not found.";
                response.Errors.Add(keyNotFoundEx.Message);
                break;

            default:
                context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                response.Message = "An unexpected error occurred.";
                response.Errors.Add("Please contact support if the problem persists.");
                break;
        }

        var jsonResponse = JsonSerializer.Serialize(response);
        await context.Response.WriteAsync(jsonResponse);
    }
}

/// <summary>
/// Extension method to use exception handling middleware.
/// </summary>
public static class ExceptionHandlingMiddlewareExtensions
{
    public static IApplicationBuilder UseExceptionHandling(
        this IApplicationBuilder app)
    {
        return app.UseMiddleware<ExceptionHandlingMiddleware>();
    }
}
