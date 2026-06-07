using NextMoveApi.DTOs;
using NextMoveApi.Models;

namespace NextMoveApi.Interfaces
{
    public interface IUrlService
    {
        Task<ServiceResult<ShortUrlResponse>> Create(CreateShortUrl dto, int userId, string baseUrl);
        Task<ServiceResult<PagedResult<ShortUrlResponse>>> GetMyUrls(int userId, string baseUrl, PaginationParams pagination);
        Task<ServiceResult<ShortUrlResponse>> GetByShortCode(string shortCode, int userId, string baseUrl);
        Task<ServiceResult<ShortUrlResponse>> Update(string shortCode, UpdateShortUrl dto, int userId, string baseUrl);
        Task<ServiceResult> Delete(string shortCode, int userId);
        Task<RedirectResult> GetOriginalUrlForRedirect(
            string shortCode,
            string? referrer,
            string? userAgent);
    }
}
