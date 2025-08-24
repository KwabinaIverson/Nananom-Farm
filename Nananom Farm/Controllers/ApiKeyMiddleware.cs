using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Nananom_Farm.Controllers
{
    public class ApiKeyAuthFilter : IAsyncAuthorizationFilter
    {
        private readonly IConfiguration _config;
        private const string APIKEYNAME = "X-API-KEY";

        public ApiKeyAuthFilter(IConfiguration config)
        {
            _config = config;
        }

        public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
        {
            if (!context.HttpContext.Request.Headers.TryGetValue(APIKEYNAME, out var extractedApiKey))
            {
                context.Result = new UnauthorizedObjectResult("API Key is missing");
                return;
            }

            var apiKey = _config["ApiKey"];
            if (!apiKey.Equals(extractedApiKey))
            {
                context.Result = new ForbidResult();
                return;
            }
        }
    }
}
