
using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Text.Json;
using API.Constants;
using API.Response;
using API.Services.Implementation;


namespace API.Helpers;

public class GlobalExceptionHandlingMiddleware(RequestDelegate next, ILogger<GlobalExceptionHandlingMiddleware> logger, bool isDevEnv)
{
    private readonly RequestDelegate _next = next;
    private readonly ILogger<GlobalExceptionHandlingMiddleware> _logger = logger;

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            // Log the exception using your existing LogAppException method
            BaseHandler.LogAppException(_logger, ex);

            // Handle the exception and generate an appropriate response
            await HandleExceptionAsync(isDevEnv, context, ex);
        }
    }
    private static async Task HandleExceptionAsync(bool isDevEnv, HttpContext context, Exception exception)
    {
        context.Response.ContentType = AppConstants.MediaTypeJson;
        var response = new BaseResponse.ErrorResponse
        {
            Description = AppConstants.UncaughtErrorMsg
        };
        // Set appropriate status code based on exception type
        context.Response.StatusCode = exception switch
        {
            ArgumentException => (int)HttpStatusCode.BadRequest,
            KeyNotFoundException => (int)HttpStatusCode.NotFound,
            UnauthorizedAccessException => (int)HttpStatusCode.Unauthorized,
            ValidationException => (int)HttpStatusCode.BadRequest,
            InvalidOperationException => (int)HttpStatusCode.BadRequest,
            // Add more exception types as needed
            _ => (int)HttpStatusCode.InternalServerError
        };
        // In development, include more details
        response.ErrorCode = context.Response.StatusCode.ToString();
        response.Description = exception.Message.Contains(AppConstants.ObjectReferenceNotSetToInstanceOfObject) ? AppConstants.UncaughtErrorMsg : exception.Message;
        if (isDevEnv)
        {
            if (exception.StackTrace != null)
            {
                response.ErrorDetails.Add(exception.StackTrace);
            }
        }
        var result = JsonSerializer.Serialize(response);
        await context.Response.WriteAsync(result);
    }
}

public static class ExceptionHandlingMiddlewareExtensions
{
    public static IApplicationBuilder UseGlobalExceptionHandler(this IApplicationBuilder app, bool isDevEnv)
    {
        return app.UseMiddleware<GlobalExceptionHandlingMiddleware>(isDevEnv);
    }
}

