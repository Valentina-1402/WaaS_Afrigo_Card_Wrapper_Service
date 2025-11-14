using System.ComponentModel.DataAnnotations;
using API.DTOs;
using API.Response;
using API.Services.Contracts;
using API.Settings;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using RouteAttribute = Microsoft.AspNetCore.Mvc.RouteAttribute;

namespace API.Controllers;

[Route("api/v1/operations/cards/afrigo")]
[ApiController]

public class CardOperationController(IAfrigoProxyService afrigoProxy, IOptions<AfrigoSettings> afrigoSettings) : BaseController
{
    private readonly IAfrigoProxyService _afrigoProxy = afrigoProxy;
    private readonly AfrigoSettings _afrigoSettings = afrigoSettings.Value;

    [HttpPost("issue-card")]
    public async Task<IActionResult> IssueCard([FromBody] AdminCardIssueRequestDto dto)
    {
        BaseResponse result = await _afrigoProxy.ProxyRequestAsync<AdminCardIssueRequestDto, AfrigoCardIssueResponse>(_afrigoSettings.OperationIssueCardEndpoint, dto, GetApiKeyFromHeader());
        return ResolveActionResult(result);
    }

    [HttpPost("activate")]
    public async Task<IActionResult> ActivateCard([FromBody] AdminCardActivationRequestDto dto)
    {
        BaseResponse result = await _afrigoProxy.ProxyRequestAsync<AdminCardActivationRequestDto, CardActivationResponse>(_afrigoSettings.OperationActivateCardEndpoint, dto, GetApiKeyFromHeader());
        return ResolveActionResult(result);
    }

    // [HttpPost("reset-card-pin")]
    // public async Task<IActionResult> ResetCardPin([FromBody] CardResetPinRequestDto dto)
    // {
    //     BaseResponse result = await _afrigoProxy.ProxyRequestAsync<CardResetPinRequestDto, CardResetPwdResponse>(_afrigoSettings.ResetPinEndpoint, dto, GetApiKeyFromHeader());
    //     return ResolveActionResult(result);
    // }

    [HttpPost("change-card-pin")]
    public async Task<IActionResult> ChangeCardPin([FromBody] AdminCardUpdatePinRequestDto dto)
    {
        BaseResponse result = await _afrigoProxy.ProxyRequestAsync<AdminCardUpdatePinRequestDto, AfrigoCardIssueResponse>(_afrigoSettings.OperationChangePinEndpoint, dto, GetApiKeyFromHeader());
        return ResolveActionResult(result);
    }
    // [HttpPost("check-card-pin")]
    // public async Task<IActionResult> CheckCardPin([FromBody] PasswordCheckRequestDto dto)
    // {
    //     BaseResponse result = await _afrigoProxy.ProxyRequestAsync<PasswordCheckRequestDto, PasswordCheckResponse>(_afrigoSettings.CheckPinEndpoint, dto, GetApiKeyFromHeader());
    //     return ResolveActionResult(result);
    // }
    [HttpPost("update-card-info")]
    public async Task<IActionResult> UpdateCardInfo([FromBody] AdminUpdateCardInfoRequestDto dto)
    {
        BaseResponse result = await _afrigoProxy.ProxyRequestAsync<AdminUpdateCardInfoRequestDto, AfrigoCardIssueResponse>(_afrigoSettings.OperationUpdateCardEndpoint, dto, GetApiKeyFromHeader());
        return ResolveActionResult(result);
    }
    [HttpPost("block-card")]
    public async Task<IActionResult> BlockCard([FromBody] AdminCardBlockRequestDto dto)
    {
        BaseResponse result = await _afrigoProxy.ProxyRequestAsync<AdminCardBlockRequestDto, AfrigoCardIssueResponse>(_afrigoSettings.OperationBlockCardEndpoint, dto, GetApiKeyFromHeader());
        return ResolveActionResult(result);
    }
    [HttpPost("unblock-card")]
    public async Task<IActionResult> UnBlockCard([FromBody] AdminCardUnblockRequestDto dto)
    {
        BaseResponse result = await _afrigoProxy.ProxyRequestAsync<AdminCardUnblockRequestDto, AfrigoCardIssueResponse>(_afrigoSettings.OperationUnblockCardEndpoint, dto, GetApiKeyFromHeader());
        return ResolveActionResult(result);
    }

    [HttpPost("card-relink")]
    public async Task<IActionResult> RelinkCard([FromBody] AdminCardRelinkRequestDto dto)
    {
        BaseResponse result = await _afrigoProxy.ProxyRequestAsync<AdminCardRelinkRequestDto, AfrigoCardIssueResponse>(_afrigoSettings.OperationCardRelinkEndpoint, dto, GetApiKeyFromHeader());
        return ResolveActionResult(result);
    }

    [HttpPost("bulk-request/mock-data")]
    public async Task<IActionResult> RequestBulkCardDummy([FromBody] AdminBulkCardReqDto dto)
    {
        BaseResponse result = await _afrigoProxy.ProxyRequestAsync<AdminBulkCardReqDto, MerchantBulkCardResponse>(_afrigoSettings.OperationRequestBulkCardDummyEndpoint, dto, GetApiKeyFromHeader());
        return ResolveActionResult(result);
    }

    [HttpPost("bulk-request/real-data")]
    public async Task<IActionResult> RequestBulkCardRealData(IFormFile accountFile, [Required] Guid organizationId)
    {
        BaseResponse result = await _afrigoProxy.ProxyFormDataRequestAsync<MerchantBulkCardResponse>(_afrigoSettings.OperationRequestBulkCardRealDataEndpoint, accountFile, organizationId, GetApiKeyFromHeader());
        return ResolveActionResult(result);
    }


}