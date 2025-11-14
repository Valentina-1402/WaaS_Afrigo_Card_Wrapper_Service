using API.Response;

namespace API.Services.Contracts;

public interface IAfrigoProxyService
{
    Task<BaseResponse> ProxyRequestAsync<TReq, TResp>(string path, TReq request, string? apiKey = null)
        where TReq : class
        where TResp : class;


    Task<BaseResponse> ProxyFormDataRequestAsync<TResp>(string path, IFormFile file, Guid organizationId, string? apiKey = null)
        where TResp : class;

    Task<BaseResponse> ProxyRequestWithParamsAsync<TReq, TResp>(HttpMethod method, string path, TReq request, string? apiKey = "")
        where TReq : class
        where TResp : class;

    Task<BaseResponse> ProxyGetRequestAsync<TResp>(string path, string? queryParam = null, string? apiKey = null)
         where TResp : class;


}