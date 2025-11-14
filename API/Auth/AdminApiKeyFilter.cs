// using System.Security.Claims;
// using API.DTOs;
// using Microsoft.AspNetCore.Authorization;
// using Microsoft.AspNetCore.Mvc;
// using Microsoft.AspNetCore.Mvc.Filters;

// namespace API.Auth;

// public class AdminApiKeyFilter : Attribute, IAsyncAuthorizationFilter
// {
//     private readonly ILogger<AdminApiKeyFilter> _logger;
//     private readonly IConfiguration _configuration;
//     public AdminApiKeyFilter(ILogger<AdminApiKeyFilter> logger, IServiceProvider provider, IConfiguration config)
//     {
//         var scope = provider.CreateScope();
//         _logger = logger;
//         _configuration = config;
//     }
//     public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
//     {
//         // Check if the action has AllowAnonymous attribute
//         var allowAnonymous = context.ActionDescriptor.EndpointMetadata
//             .Any(em => em.GetType() == typeof(AllowAnonymousAttribute));

//         if (allowAnonymous)
//         {
//             return; // Skip authentication for this endpoint
//         }
//         if (!context.HttpContext.Request.Headers.TryGetValue(AuthConstant.ApiKeyHeaderName, out var apiKey) || apiKey.Count != 1)
//         {
//             _logger.LogWarning("An API request was received without the x-api-key header");
//             context.Result = new UnauthorizedObjectResult(new FailureResponse<object?>("401", "x-api-key is missing in the header", null));
//             return;
//         }

//         if (string.IsNullOrEmpty(apiKey))
//         {
//             _logger.LogWarning("The API key is missing");
//             context.Result = new UnauthorizedObjectResult(new FailureResponse<object?>("401", "api key cannot be null or empty", null));
//             return;
//         }

//         var theApiKey = _configuration.GetValue<string>(AuthConstant.ApiKeySectionName);
//         if (!apiKey.Equals(theApiKey))
//         {
//             _logger.LogWarning("The API key {ApiKey} cannot be found", apiKey);
//             context.Result = new UnauthorizedObjectResult(new FailureResponse<object?>("401", "Invalid Key for admin APIs", null));
//             return;
//         }
//         var claims = new[] { new Claim(ClaimTypes.Name, "-5") };
//         var identity = new ClaimsIdentity(claims, AuthConstant.DefaultScheme);
//         var identities = new List<ClaimsIdentity> { identity };
//         var principal = new ClaimsPrincipal(identities);
//         context.HttpContext.User = principal;
//     }
// }