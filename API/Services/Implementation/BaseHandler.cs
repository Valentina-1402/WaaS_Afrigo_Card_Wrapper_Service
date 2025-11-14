using System.Net;
using API.Response;
namespace API.Services.Implementation;

public static class BaseHandler
{
    public static ServiceResponse<T> HandleResponse<T>(T data, HttpStatusCode statusCode) where T : class
    {
        //if data is a string type then assign it to Message else assign to Data
        if (data is string message)
        {
            return new ServiceResponse<T> { Message = message, Status = statusCode };
        }
        return new ServiceResponse<T> { Data = data, Status = statusCode };
    }

    public static BaseResponse HandleResponse(HttpStatusCode statusCode)
    {
        return new BaseResponse(statusCode);
    }

    public static void LogAppException(ILogger logger, Exception ex)
    {
        logger.LogError($"Error message: {ex.Message}");
        if (ex.StackTrace == null)
        {
            logger.LogError("Stack trace is null");
            logger.LogError(ex, ex.Message);
        }
        else logger.LogError(ex.StackTrace);
        if (ex.InnerException == null) logger.LogError("Inner exception is null");
        else logger.LogError($"Inner exception: {ex.InnerException.Message}");
        if (ex.InnerException?.StackTrace == null) logger.LogError("Inner exception stack trace is null");
        else logger.LogError(ex.InnerException.StackTrace);
    }

    public static void LogAppInfo(ILogger logger, string message)
    {
        logger.LogInformation($"Information: {message}");
    }


}
