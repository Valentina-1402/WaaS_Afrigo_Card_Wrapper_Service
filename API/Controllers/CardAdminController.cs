using System.ComponentModel.DataAnnotations;
using API.DTOs;
using API.Response;
using API.Services.Contracts;
using API.Settings;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using RouteAttribute = Microsoft.AspNetCore.Mvc.RouteAttribute;

namespace API.Controllers;

[Route("api/v1/admin/cards/afrigo")]
[ApiController]

public class CardAdminController(IAfrigoProxyService afrigoProxy, IOptions<AfrigoSettings> afrigoSettings) : BaseController
{
    private readonly IAfrigoProxyService _afrigoProxy = afrigoProxy;
    private readonly AfrigoSettings _afrigoSettings = afrigoSettings.Value;

    [HttpPost("issue-card")]
    public async Task<IActionResult> IssueCard([FromBody] AdminCardIssueRequestDto dto)
    {
        BaseResponse result = await _afrigoProxy.ProxyRequestAsync<AdminCardIssueRequestDto, AfrigoCardIssueResponse>(_afrigoSettings.AdminIssueCardEndpoint, dto, GetApiKeyFromHeader());
        return ResolveActionResult(result);
    }

    [HttpPost("activate")]
    public async Task<IActionResult> ActivateCard([FromBody] AdminCardActivationRequestDto dto)
    {
        BaseResponse result = await _afrigoProxy.ProxyRequestAsync<AdminCardActivationRequestDto, CardActivationResponse>(_afrigoSettings.AdminActivateCardEndpoint, dto, GetApiKeyFromHeader());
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
        BaseResponse result = await _afrigoProxy.ProxyRequestAsync<AdminCardUpdatePinRequestDto, AfrigoCardIssueResponse>(_afrigoSettings.AdminChangePinEndpoint, dto, GetApiKeyFromHeader());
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
        BaseResponse result = await _afrigoProxy.ProxyRequestAsync<AdminUpdateCardInfoRequestDto, AfrigoCardIssueResponse>(_afrigoSettings.AdminUpdateCardEndpoint, dto, GetApiKeyFromHeader());
        return ResolveActionResult(result);
    }
    [HttpPost("block-card")]
    public async Task<IActionResult> BlockCard([FromBody] AdminCardBlockRequestDto dto)
    {
        BaseResponse result = await _afrigoProxy.ProxyRequestAsync<AdminCardBlockRequestDto, AfrigoCardIssueResponse>(_afrigoSettings.AdminBlockCardEndpoint, dto, GetApiKeyFromHeader());
        return ResolveActionResult(result);
    }
    [HttpPost("unblock-card")]
    public async Task<IActionResult> UnBlockCard([FromBody] AdminCardUnblockRequestDto dto)
    {
        BaseResponse result = await _afrigoProxy.ProxyRequestAsync<AdminCardUnblockRequestDto, AfrigoCardIssueResponse>(_afrigoSettings.AdminUnblockCardEndpoint, dto, GetApiKeyFromHeader());
        return ResolveActionResult(result);
    }

    // [HttpPost("card-relink")]
    // public async Task<IActionResult> RelinkCard([FromBody] CardRelinkRequestDto dto)
    // {
    //     BaseResponse result = await _afrigoProxy.ProxyRequestAsync<CardRelinkRequestDto, AfrigoCardIssueResponse>(_afrigoSettings.CardRelinkEndpoint, dto, GetApiKeyFromHeader());
    //     return ResolveActionResult(result);
    // }
    [HttpPost("bulk-request/mock-data")]
    public async Task<IActionResult> RequestBulkCardDummy([FromBody] AdminBulkCardReqDto dto)
    {
        BaseResponse result = await _afrigoProxy.ProxyRequestAsync<AdminBulkCardReqDto, MerchantBulkCardResponse>(_afrigoSettings.AdminRequestBulkCardDummyEndpoint, dto, GetApiKeyFromHeader());
        return ResolveActionResult(result);
    }

    [HttpPost("bulk-request/real-data")]
    public async Task<IActionResult> RequestBulkCardRealData(IFormFile accountFile, [Required] Guid organizationId)
    {
        BaseResponse result = await _afrigoProxy.ProxyFormDataRequestAsync<MerchantBulkCardResponse>(_afrigoSettings.AdminRequestBulkCardRealDataEndpoint, accountFile, organizationId, GetApiKeyFromHeader());
        return ResolveActionResult(result);
    }
    [HttpPost("bulk-request/update-afrigo-customer-number")]
    public async Task<IActionResult> RequestUpdateAfrigoCustomerNumberAsync(IFormFile accountFile, [Required] Guid organizationId)
    {
        BaseResponse result = await _afrigoProxy.ProxyFormDataRequestAsync<MerchantBulkCardResponse>(_afrigoSettings.AdminUpdateAfrigoCustomerNumberDataEndpoint, accountFile, organizationId, GetApiKeyFromHeader());
        return ResolveActionResult(result);
    }
    [HttpDelete("bulk-card/mock-data/delete")]
    public async Task<IActionResult> DeleteBulkCardMockData([Required][FromQuery] Guid organizationId, [Required][FromQuery] Guid batchId)
    {
        // Using a DTO to encapsulate the parameters
        var dto = new DeleteMockBulkCardBatchDto { organizationId = organizationId, batchId = batchId };
        BaseResponse result = await _afrigoProxy.ProxyRequestWithParamsAsync<DeleteMockBulkCardBatchDto, MerchantBulkCardResponse>(HttpMethod.Delete, _afrigoSettings.AdminDeleteBulkCardDummyDataEndpoint, dto, GetApiKeyFromHeader());
        return ResolveActionResult(result);
    }

}