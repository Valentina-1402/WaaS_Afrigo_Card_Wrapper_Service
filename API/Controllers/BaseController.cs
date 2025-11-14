using System.Net;
using API.Constants;
using API.Response;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Primitives;

namespace API.Controllers;


public class BaseController : ControllerBase
{



    [ApiExplorerSettings(IgnoreApi = true)]
    public Guid GetOrganizationIdFromApiKey()
    {
        if (User.Identity == null) throw new CustomException("401", "Unable to get organization from api key");
        var organizationIdInString = User.Identity.Name;
        return Guid.Parse(organizationIdInString!);
    }

    [ApiExplorerSettings(IgnoreApi = true)]

    public string GetApiKeyFromHeader()
    {
        if (!Request.Headers.TryGetValue(AppConstants.AfrigoCardServiceApiKey, out StringValues apiKey))
        {
            throw new CustomException("401", "API key is missing in the request header.");
        }
        return apiKey.ToString().Trim();
    }

    protected ActionResult ResolveActionResult(BaseResponse response)
    {
        try
        {
            ObjectResult result = response.Status switch
            {
                HttpStatusCode.OK => StatusCode(StatusCodes.Status200OK, response),
                HttpStatusCode.Created => StatusCode(StatusCodes.Status201Created, response),
                HttpStatusCode.NotFound => StatusCode(StatusCodes.Status404NotFound, response),
                HttpStatusCode.BadGateway => StatusCode(StatusCodes.Status502BadGateway, response),
                HttpStatusCode.Unauthorized => StatusCode(StatusCodes.Status401Unauthorized, response),
                HttpStatusCode.BadRequest => StatusCode(StatusCodes.Status400BadRequest, response),
                HttpStatusCode.Conflict => StatusCode(StatusCodes.Status409Conflict, response),
                HttpStatusCode.UnprocessableEntity => StatusCode(StatusCodes.Status422UnprocessableEntity, response),
                HttpStatusCode.Forbidden => StatusCode(StatusCodes.Status403Forbidden, response),
                HttpStatusCode.NoContent => StatusCode(StatusCodes.Status204NoContent, response),
                HttpStatusCode.Continue => StatusCode(StatusCodes.Status100Continue, response),
                _ => StatusCode(StatusCodes.Status500InternalServerError, response)
            };
            return result;
        }
        catch (CustomException customExeption)
        {
            return StatusCode(Convert.ToInt32(customExeption.Code), customExeption.Message);
        }
        catch (Exception)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, "Oops! Something went wrong. Please try again later.");
        }
    }

}
