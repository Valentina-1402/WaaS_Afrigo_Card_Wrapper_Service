using System.Net;

namespace API.Response;

public class BaseResponse
{
    public HttpStatusCode Status { get; set; }
    public string Message { get; set; } = string.Empty;

    public BaseResponse()
    {
        Status = HttpStatusCode.OK;
    }

    public BaseResponse(HttpStatusCode status)
    {
        Status = status;
    }

    public class BasicResponse
    {
        public bool IsSuccessful { get; set; }
        public FaultMode FaultType { get; set; }
        public ErrorResponse Error { get; set; }

        public BasicResponse()
        {
            IsSuccessful = false;
        }

        public BasicResponse(bool isSuccessful)
        {
            IsSuccessful = isSuccessful;
        }
    }

    public class ErrorResponse
    {
        public string ErrorCode { get; set; }
        public string Description { get; set; }
        public List<string> ErrorDetails { get; set; } = new List<string>();

        public static T Create<T>(FaultMode fault, string errorCode, string errorMessage)
            where T : BasicResponse, new()
        {
            var response = new T
            {
                IsSuccessful = false,
                FaultType = fault,
                Error = new ErrorResponse { ErrorCode = errorCode, Description = errorMessage }
            };
            return response;
        }
    }

    public enum FaultMode
    {
        CLIENT_INVALID_ARGUMENT,
        SERVER,
        TIMEOUT,
        REQUESTED_ENTITY_NOT_FOUND,
        INVALID_OBJECT_STATE,
        UNAUTHORIZED,
        GATEWAY_ERROR,
        LIMIT_EXCEEDED,
        BAD_REQUEST,
        SEARCH_PARAM_MISSING,
        RECORD_EMPTY,
        XSS_HIJACK
    }
}
