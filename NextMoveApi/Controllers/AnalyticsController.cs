using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NextMoveApi.Extensions;
using NextMoveApi.Interfaces;
using NextMoveApi.Models;

namespace NextMoveApi.Controllers
{
    [Route("api/v1/urls")]
    [Authorize]
    public class AnalyticsController : ApiControllerBase
    {
        private readonly IAnalyticsService _analyticsService;

        public AnalyticsController(IAnalyticsService analyticsService)
        {
            _analyticsService = analyticsService;
        }

        [HttpGet("{shortCode}/stats")]
        public async Task<IActionResult> GetStats(string shortCode)
        {
            var result = await _analyticsService.GetStats(shortCode, User.GetUserId());

            if (!result.Success)
                return NotFoundResponse(result.ErrorCode!, result.ErrorMessage!);

            return OkResponse(result.Data);
        }

        [HttpGet("{shortCode}/clicks")]
        public async Task<IActionResult> GetClicks(string shortCode, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
        {
            var pagination = new PaginationParams { Page = page, PageSize = pageSize };
            var result = await _analyticsService.GetClicks(shortCode, User.GetUserId(), pagination);

            if (!result.Success)
                return NotFoundResponse(result.ErrorCode!, result.ErrorMessage!);

            return OkResponse(result.Data);
        }
    }
}

