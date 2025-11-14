using System.Net;
namespace API.Response;

public class ServiceResponse<T> : BaseResponse
    where T : class
{
    public T? Data { get; set; }

    public ServiceResponse()
    {
        Status = Status;
    }

    public ServiceResponse(HttpStatusCode status)
        : base(status)
    {
        Status = HttpStatusCode.OK;
    }
}