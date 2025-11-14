using System.ComponentModel.DataAnnotations;
using API.DTOs;
using API.Response;
using API.Services.Contracts;
using API.Settings;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using RouteAttribute = Microsoft.AspNetCore.Mvc.RouteAttribute;

namespace API.Controllers;

[Route("api/v1/generic/cards/afrigo")]
[ApiController]

public class GenericCardController(IAfrigoProxyService afrigoProxy, IOptions<AfrigoSettings> afrigoSettings) : BaseController
{
    private readonly IAfrigoProxyService _afrigoProxy = afrigoProxy;
    private readonly AfrigoSettings _afrigoSettings = afrigoSettings.Value;


    [HttpPost("activate")]
    public async Task<IActionResult> ActivateCard([FromBody] CardActivationRequestDto dto)
    {
        BaseResponse result = await _afrigoProxy.ProxyRequestAsync<CardActivationRequestDto, CardActivationResponse>(_afrigoSettings.GenericActivateCardEndpoint, dto, GetApiKeyFromHeader());
        return ResolveActionResult(result);
    }



    [HttpPost("change-card-pin")]
    public async Task<IActionResult> ChangeCardPin([FromBody] CardUpdatePinRequestDto dto)
    {
        BaseResponse result = await _afrigoProxy.ProxyRequestAsync<CardUpdatePinRequestDto, AfrigoCardIssueResponse>(_afrigoSettings.GenericChangePinEndpoint, dto, GetApiKeyFromHeader());
        return ResolveActionResult(result);
    }

    [HttpPost("block-card")]
    public async Task<IActionResult> BlockCard([FromBody] CardBlockRequestDto dto)
    {
        BaseResponse result = await _afrigoProxy.ProxyRequestAsync<CardBlockRequestDto, AfrigoCardIssueResponse>(_afrigoSettings.GenericBlockCardEndpoint, dto, GetApiKeyFromHeader());
        return ResolveActionResult(result);
    }



}