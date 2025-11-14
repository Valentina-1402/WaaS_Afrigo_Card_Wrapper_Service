using System.ComponentModel.DataAnnotations;
using API.DTOs;
using API.Response;
using API.Services.Contracts;
using API.Settings;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using RouteAttribute = Microsoft.AspNetCore.Mvc.RouteAttribute;

namespace API.Controllers;

[Route("api/v1/cards/afrigo")]
[ApiController]
public class CardController(IAfrigoProxyService afrigoProxy, IOptions<AfrigoSettings> afrigoSettings) : BaseController
{
    private readonly IAfrigoProxyService _afrigoProxy = afrigoProxy;
    private readonly AfrigoSettings _afrigoSettings = afrigoSettings.Value;

    // [HttpPost("issue-card")]
    // public async Task<IActionResult> IssueCard([FromBody] CardIssueRequestDto dto)
    // {
    //     BaseResponse result = await _afrigoProxy.ProxyRequestAsync<CardIssueRequestDto, AfrigoCardIssueResponse>(_afrigoSettings.IssueCardEndpoint, dto, GetApiKeyFromHeader());
    //     return ResolveActionResult(result);
    // }
    [HttpPost("activate")]
    public async Task<IActionResult> ActivateCard([FromBody] CardActivationRequestDto dto)
    {
        BaseResponse result = await _afrigoProxy.ProxyRequestAsync<CardActivationRequestDto, CardActivationResponse>(_afrigoSettings.ActivateCardEndpoint, dto, GetApiKeyFromHeader());
        return ResolveActionResult(result);
    }

    // [HttpPost("reset-card-pin")]
    // public async Task<IActionResult> ResetCardPin([FromBody] CardResetPinRequestDto dto)
    // {
    //     BaseResponse result = await _afrigoProxy.ProxyRequestAsync<CardResetPinRequestDto, CardResetPwdResponse>(_afrigoSettings.ResetPinEndpoint, dto, GetApiKeyFromHeader());
    //     return ResolveActionResult(result);
    // }

    [HttpPost("change-card-pin")]
    public async Task<IActionResult> ChangeCardPin([FromBody] CardUpdatePinRequestDto dto)
    {
        BaseResponse result = await _afrigoProxy.ProxyRequestAsync<CardUpdatePinRequestDto, AfrigoCardIssueResponse>(_afrigoSettings.ChangePinEndpoint, dto, GetApiKeyFromHeader());
        return ResolveActionResult(result);
    }
    // [HttpPost("check-card-pin")]
    // public async Task<IActionResult> CheckCardPin([FromBody] PasswordCheckRequestDto dto)
    // {
    //     BaseResponse result = await _afrigoProxy.ProxyRequestAsync<PasswordCheckRequestDto, PasswordCheckResponse>(_afrigoSettings.CheckPinEndpoint, dto, GetApiKeyFromHeader());
    //     return ResolveActionResult(result);
    // }
    // [HttpPost("update-card-info")]
    // public async Task<IActionResult> UpdateCardInfo([FromBody] UpdateCardInfoRequestDto dto)
    // {
    //     BaseResponse result = await _afrigoProxy.ProxyRequestAsync<UpdateCardInfoRequestDto, UpdateCardInfoResponse>(_afrigoSettings.UpdateCardEndpoint, dto, GetApiKeyFromHeader());
    //     return ResolveActionResult(result);
    // }
    [HttpPost("block-card")]
    public async Task<IActionResult> BlockCard([FromBody] CardBlockRequestDto dto)
    {
        BaseResponse result = await _afrigoProxy.ProxyRequestAsync<CardBlockRequestDto, CardBlockResponse>(_afrigoSettings.BlockCardEndpoint, dto, GetApiKeyFromHeader());
        return ResolveActionResult(result);
    }
    // [HttpPost("unblock-card")]
    // public async Task<IActionResult> UnBlockCard([FromBody] CardUnblockRequestDto dto)
    // {
    //     BaseResponse result = await _afrigoProxy.ProxyRequestAsync<CardUnblockRequestDto, CardUnblockResponse>(_afrigoSettings.UnblockCardEndpoint, dto, GetApiKeyFromHeader());
    //     return ResolveActionResult(result);
    // }

    // [HttpPost("card-relink")]
    // public async Task<IActionResult> RelinkCard([FromBody] CardRelinkRequestDto dto)
    // {
    //     BaseResponse result = await _afrigoProxy.ProxyRequestAsync<CardRelinkRequestDto, AfrigoCardIssueResponse>(_afrigoSettings.CardRelinkEndpoint, dto, GetApiKeyFromHeader());
    //     return ResolveActionResult(result);
    // }
    // [HttpPost("request-bulk-card-dummy")]
    // public async Task<IActionResult> RequestBulkCardDummy([FromBody] MerchantBulkCardReqDto dto)
    // {
    //     BaseResponse result = await _afrigoProxy.ProxyRequestAsync<MerchantBulkCardReqDto, MerchantBulkCardResponse>(_afrigoSettings.RequestBulkCardDummyEndpoint, dto, GetApiKeyFromHeader());
    //     return ResolveActionResult(result);
    // }



    // [HttpPost("bulk-request/real-data")]
    // public async Task<IActionResult> RequestBulkCardRealData([Required] IFormFile accountFile, [Required] Guid organizationId)
    // {
    //     BaseResponse result = await _afrigoProxy.ProxyFormDataRequestAsync<MerchantBulkCardResponse>(_afrigoSettings.RequestBulkCardRealDataEndpoint, accountFile, organizationId, GetApiKeyFromHeader());
    //     return ResolveActionResult(result);
    // }


}