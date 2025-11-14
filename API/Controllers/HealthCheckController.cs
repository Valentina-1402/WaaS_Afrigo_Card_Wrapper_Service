using API.Services.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HealthCheckController(IAfrigoProxyService afrigoProxyService) : BaseController
{
    [HttpGet("health-check")]
    public async Task<IActionResult> HealthCheck(string message)
    {
        Response.BaseResponse result = await afrigoProxyService.ProxyGetRequestAsync<object>("WaasCore/api/v1/cms-health-check", message);
        return ResolveActionResult(result);
    }

}