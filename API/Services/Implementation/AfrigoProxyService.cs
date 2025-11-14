using System.Net;
using System.Text;
using API.Constants;
using API.Helpers;
using API.Response;
using API.Services.Contracts;
using API.Settings;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;

namespace API.Services.Implementation;

public class AfrigoProxyService(IHttpClientFactory httpClientFactory, IOptions<AfrigoSettings> afrigoSettings, IWebHostEnvironment env) : IAfrigoProxyService
{
    private readonly HttpClient _httpClient = httpClientFactory.CreateClient(afrigoSettings.Value.ClientName);
    private readonly IWebHostEnvironment _env = env;

    public async Task<BaseResponse> ProxyRequestAsync<TReq, TResp>(string path, TReq request, string? apiKey = "")
    where TReq : class
    where TResp : class
    {

        if (_env.IsDevelopment())
        {
            // Remove "WaasCore/" prefix in development
            if (path.StartsWith("WaasCore/"))
            {
                path = path.Substring("WaasCore/".Length);
            }
            // Log the request details
            Console.WriteLine($"Requesting {path} with payload: {request.Serialize()}");
        }

        var content = new StringContent(request.Serialize(), Encoding.UTF8, "application/json");

        using var requestMessage = new HttpRequestMessage(HttpMethod.Post, path) { Content = content };
        if (!string.IsNullOrEmpty(apiKey)) requestMessage.Headers.Add("x-api-key", apiKey);

        HttpResponseMessage response = await _httpClient.SendAsync(requestMessage);
        var responseContent = await response.Content.ReadAsStringAsync();

        if (response.StatusCode == HttpStatusCode.Unauthorized)
        {
            UnauthorizedResponse errorResp = responseContent.DeserializeCaseInsensitive<UnauthorizedResponse>()!;
            return BaseHandler.HandleResponse(errorResp?.Message ?? "Unauthorized", response.StatusCode);
        }

        if (!response.IsSuccessStatusCode)
        {
            try
            {
                TResp errResp = responseContent.DeserializeCaseInsensitive<TResp>()!;
                if (errResp != null) return BaseHandler.HandleResponse(errResp, response.StatusCode);
                ErrorResponseDto? errorResponse = responseContent.DeserializeCaseInsensitive<ErrorResponseDto>();
                var errorMessage = errorResponse?.Data?.Message ?? errorResponse?.Message ?? AppConstants.UncaughtErrorMsg;
                return BaseHandler.HandleResponse(errorMessage, response.StatusCode);
            }
            catch
            {
                return BaseHandler.HandleResponse(responseContent, response.StatusCode);
            }
        }

        TResp data = responseContent.DeserializeCaseInsensitive<TResp>()!;
        return BaseHandler.HandleResponse(data, response.StatusCode);
    }

    public async Task<BaseResponse> ProxyFormDataRequestAsync<TResp>(string path, IFormFile file, Guid organizationId, string? apiKey = null)
        where TResp : class
    {
        if (_env.IsDevelopment())
        {
            if (path.StartsWith("WaasCore/"))
            {
                path = path.Substring("WaasCore/".Length);
            }
            Console.WriteLine($"Requesting {path} with form data file: {file.FileName}, organizationId: {organizationId}");
        }

        using var content = new MultipartFormDataContent();
        using var fileStream = file.OpenReadStream();
        using var streamContent = new StreamContent(fileStream);
        streamContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(file.ContentType);
        content.Add(streamContent, "accountFile", file.FileName);
        content.Add(new StringContent(organizationId.ToString()), "organizationId");

        path = path + "?organizationId=" + organizationId;
        using var requestMessage = new HttpRequestMessage(HttpMethod.Post, path) { Content = content };
        if (!string.IsNullOrEmpty(apiKey)) requestMessage.Headers.Add("x-api-key", apiKey);

        HttpResponseMessage response = await _httpClient.SendAsync(requestMessage);
        var responseContent = await response.Content.ReadAsStringAsync();

        if (response.StatusCode == HttpStatusCode.Unauthorized)
        {
            UnauthorizedResponse errorResp = responseContent.DeserializeCaseInsensitive<UnauthorizedResponse>()!;
            return BaseHandler.HandleResponse(errorResp?.Message ?? "Unauthorized", response.StatusCode);
        }

        if (!response.IsSuccessStatusCode)
        {
            try
            {
                ErrorResponseDto? errorResponse = responseContent.DeserializeCaseInsensitive<ErrorResponseDto>();
                var errorMessage = errorResponse?.Data?.Message ?? errorResponse?.Message ?? AppConstants.UncaughtErrorMsg;
                return BaseHandler.HandleResponse(errorMessage, response.StatusCode);
            }
            catch
            {
                return BaseHandler.HandleResponse(responseContent, response.StatusCode);
            }
        }

        TResp data = responseContent.DeserializeCaseInsensitive<TResp>()!;
        return BaseHandler.HandleResponse(data, response.StatusCode);
    }
    public async Task<BaseResponse> ProxyRequestWithParamsAsync<TReq, TResp>(HttpMethod method, string path, TReq request, string? apiKey = "")
        where TReq : class
        where TResp : class
    {
        if (_env.IsDevelopment())
        {
            if (path.StartsWith("WaasCore/"))
            {
                path = path.Substring("WaasCore/".Length);
            }
            Console.WriteLine($"Requesting {path} with parameters: {JsonConvert.SerializeObject(request)}, apiKey: {apiKey}");
        }

        var queryParams = request.GetType().GetProperties()
            .Where(prop => prop.GetValue(request) != null)
            .Select(prop => $"{Uri.EscapeDataString(prop.Name)}={Uri.EscapeDataString(prop.GetValue(request)?.ToString() ?? string.Empty)}");

        path = $"{path}?{string.Join("&", queryParams)}";

        var content = new StringContent(request.Serialize(), Encoding.UTF8, "application/json");

        using var requestMessage = new HttpRequestMessage(method, path) { Content = content };
        if (!string.IsNullOrEmpty(apiKey)) requestMessage.Headers.Add("x-api-key", apiKey);

        HttpResponseMessage response = await _httpClient.SendAsync(requestMessage);
        var responseContent = await response.Content.ReadAsStringAsync();

        if (response.StatusCode == HttpStatusCode.Unauthorized)
        {
            UnauthorizedResponse errorResp = responseContent.DeserializeCaseInsensitive<UnauthorizedResponse>()!;
            return BaseHandler.HandleResponse(errorResp?.Message ?? "Unauthorized", response.StatusCode);
        }

        if (!response.IsSuccessStatusCode)
        {
            try
            {
                ErrorResponseDto? errorResponse = responseContent.DeserializeCaseInsensitive<ErrorResponseDto>();
                var errorMessage = errorResponse?.Data?.Message ?? errorResponse?.Message ?? AppConstants.UncaughtErrorMsg;
                return BaseHandler.HandleResponse(errorMessage, response.StatusCode);
            }
            catch
            {
                return BaseHandler.HandleResponse(responseContent, response.StatusCode);
            }
        }

        TResp data = responseContent.DeserializeCaseInsensitive<TResp>()!;
        return BaseHandler.HandleResponse(data, response.StatusCode);
    }

    public async Task<BaseResponse> ProxyGetRequestAsync<TResp>(string path, string? queryParam = null, string? apiKey = null)
    where TResp : class
    {
        if (_env.IsDevelopment())
        {
            if (path.StartsWith("WaasCore/"))
            {
                path = path.Substring("WaasCore/".Length);
            }
            Console.WriteLine($"GET Request to {path} with query: {queryParam}");
        }

        var requestUri = string.IsNullOrEmpty(queryParam) ? path : $"{path}?msg={queryParam}";

        using var requestMessage = new HttpRequestMessage(HttpMethod.Get, requestUri);
        if (!string.IsNullOrEmpty(apiKey)) requestMessage.Headers.Add("x-api-key", apiKey);

        HttpResponseMessage response = await _httpClient.SendAsync(requestMessage);
        var responseContent = await response.Content.ReadAsStringAsync();

        if (response.StatusCode == HttpStatusCode.Unauthorized)
        {
            UnauthorizedResponse errorResp = responseContent.DeserializeCaseInsensitive<UnauthorizedResponse>()!;
            return BaseHandler.HandleResponse(errorResp?.Message ?? "Unauthorized", response.StatusCode);
        }

        if (!response.IsSuccessStatusCode)
        {
            try
            {
                ErrorResponseDto? errorResponse = responseContent.DeserializeCaseInsensitive<ErrorResponseDto>();
                var errorMessage = errorResponse?.Data?.Message ?? errorResponse?.Message ?? AppConstants.UncaughtErrorMsg;
                return BaseHandler.HandleResponse(errorMessage, response.StatusCode);
            }
            catch
            {
                return BaseHandler.HandleResponse(responseContent, response.StatusCode);
            }
        }

        TResp data = responseContent.DeserializeCaseInsensitive<TResp>()!;
        return BaseHandler.HandleResponse(data, response.StatusCode);
    }
}