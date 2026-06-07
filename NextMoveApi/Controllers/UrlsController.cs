using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NextMoveApi.DTOs;
using NextMoveApi.Extensions;
using NextMoveApi.Interfaces;
using NextMoveApi.Models;

namespace NextMoveApi.Controllers
{
    [Route("api/v1/urls")]
    [Authorize]
    public class UrlsController : ApiControllerBase
    {
        private readonly IUrlService _urlService;

        public UrlsController(IUrlService urlService)
        {
            _urlService = urlService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateUrl(CreateShortUrl dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _urlService.Create(dto, User.GetUserId(), BaseUrl);

            if (!result.Success)
                return BadRequestResponse(result.ErrorCode!, result.ErrorMessage!);

            return CreatedResponse(nameof(GetByShortCode), new { shortCode = result.Data!.ShortCode }, result.Data);
        }

        [HttpGet]
        public async Task<IActionResult> GetMyUrls([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
        {
            var pagination = new PaginationParams { Page = page, PageSize = pageSize };
            var result = await _urlService.GetMyUrls(User.GetUserId(), BaseUrl, pagination);

            return OkResponse(result.Data);
        }

        [HttpGet("{shortCode}")]
        public async Task<IActionResult> GetByShortCode(string shortCode)
        {
            var result = await _urlService.GetByShortCode(shortCode, User.GetUserId(), BaseUrl);

            if (!result.Success)
                return NotFoundResponse(result.ErrorCode!, result.ErrorMessage!);

            return OkResponse(result.Data);
        }

        [HttpPut("{shortCode}")]
        public async Task<IActionResult> UpdateUrl(string shortCode, UpdateShortUrl dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _urlService.Update(shortCode, dto, User.GetUserId(), BaseUrl);

            if (!result.Success)
            {
                if (result.ErrorCode == ErrorCodes.UrlNotFound)
                    return NotFoundResponse(result.ErrorCode, result.ErrorMessage!);
                
                return BadRequestResponse(result.ErrorCode!, result.ErrorMessage!);
            }

            return OkResponse(result.Data);
        }

        [HttpDelete("{shortCode}")]
        public async Task<IActionResult> DeleteUrl(string shortCode)
        {
            var result = await _urlService.Delete(shortCode, User.GetUserId());

            if (!result.Success)
                return NotFoundResponse(result.ErrorCode!, result.ErrorMessage!);

            return OkResponse(new { message = "Short URL deleted successfully." });
        }
    }
}

