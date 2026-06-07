using NextMoveApi.DTOs;
using NextMoveApi.Models;

namespace NextMoveApi.Interfaces
{
    public interface IAnalyticsService
    {
        Task<ServiceResult<UrlStatsDto>> GetStats(string shortCode, int userId);
        Task<ServiceResult<PagedResult<ClickEventDto>>> GetClicks(string shortCode, int userId, PaginationParams pagination);
    }
}
