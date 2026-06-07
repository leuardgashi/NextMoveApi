using Microsoft.AspNetCore.Mvc;
using NextMoveApi.Interfaces;
using NextMoveApi.Models;

namespace NextMoveApi.Controllers
{
    [Route("")]
    public class RedirectController : ApiControllerBase
    {
        private readonly IUrlService _urlService;

        public RedirectController(IUrlService urlService)
        {
            _urlService = urlService;
        }

        [HttpGet("{shortCode}")]
        public async Task<IActionResult> RedirectToOriginalUrl(string shortCode)
        {
            var referrer  = Request.Headers.Referer.ToString();
            var userAgent = Request.Headers.UserAgent.ToString();

            var result = await _urlService.GetOriginalUrlForRedirect(
                shortCode,
                string.IsNullOrWhiteSpace(referrer)  ? null : referrer,
                string.IsNullOrWhiteSpace(userAgent) ? null : userAgent);

            if (!result.Success)
            {
                return result.Error switch
                {
                    RedirectError.Expired  => GoneResponse(ErrorCodes.UrlExpired,  "This short URL has expired."),
                    RedirectError.Inactive => NotFoundResponse(ErrorCodes.UrlDisabled, "This short URL has been disabled."),
                    _                      => NotFoundResponse(ErrorCodes.UrlNotFound,  "Short URL was not found.")
                };
            }

            return new Microsoft.AspNetCore.Mvc.RedirectResult(result.OriginalUrl!, permanent: false);
        }
    }
}

