using Microsoft.EntityFrameworkCore;
using NextMoveApi.Data;
using NextMoveApi.DTOs;
using NextMoveApi.Interfaces;
using NextMoveApi.Models;

namespace NextMoveApi.Services
{
    public class AnalyticsService : IAnalyticsService
    {
        private readonly AppDbContext _context;

        public AnalyticsService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<ServiceResult<UrlStatsDto>> GetStats(string shortCode, int userId)
        {
            var shortUrl = await _context.ShortUrls
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.ShortCode == shortCode && x.UserId == userId);

            if (shortUrl == null)
            {
                return ServiceResult<UrlStatsDto>.Fail(
                    ErrorCodes.UrlNotFound,
                    "Short URL was not found.");
            }

            var clicksByDate = await _context.ClickEvents
                .AsNoTracking()
                .Where(x => x.ShortUrlId == shortUrl.Id)
                .GroupBy(x => x.ClickedAt.Date)
                .Select(g => new ClicksByDateDto
                {
                    Date = g.Key,
                    Clicks = g.Count()
                })
                .OrderBy(x => x.Date)
                .ToListAsync();

            var topReferrers = await _context.ClickEvents
                .AsNoTracking()
                .Where(x => x.ShortUrlId == shortUrl.Id && x.Referrer != null)
                .GroupBy(x => x.Referrer!)
                .Select(g => new TopReferrerDto
                {
                    Referrer = g.Key,
                    Clicks = g.Count()
                })
                .OrderByDescending(x => x.Clicks)
                .Take(5).ToListAsync();

            var stats = new UrlStatsDto
            {
                ShortCode = shortUrl.ShortCode,
                OriginalUrl = shortUrl.OriginalUrl,
                TotalClicks = shortUrl.TotalClicks,
                CreatedAt = shortUrl.CreatedAt,
                LastClickedAt = shortUrl.LastClickedAt,
                ClicksByDate = clicksByDate,
                TopReferrers = topReferrers
            };

            return ServiceResult<UrlStatsDto>.Ok(stats);
        }

        public async Task<ServiceResult<PagedResult<ClickEventDto>>> GetClicks(string shortCode, int userId, PaginationParams pagination)
        {
            var shortUrl = await _context.ShortUrls
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.ShortCode == shortCode && x.UserId == userId);

            if (shortUrl == null)
            {
                return ServiceResult<PagedResult<ClickEventDto>>.Fail(
                    ErrorCodes.UrlNotFound,
                    "Short URL was not found.");
            }

            var query = _context.ClickEvents
                .AsNoTracking()
                .Where(x => x.ShortUrlId == shortUrl.Id)
                .OrderByDescending(x => x.ClickedAt);

            var totalCount = await query.CountAsync();

            var items = await query
                .Skip((pagination.Page - 1) * pagination.PageSize)
                .Take(pagination.PageSize)
                .Select(x => new ClickEventDto
                {
                    ClickedAt = x.ClickedAt,
                    Referrer = x.Referrer,
                    UserAgent = x.UserAgent
                })
                .ToListAsync();

            var pagedResult = new PagedResult<ClickEventDto>
            {
                Items = items,
                Page = pagination.Page,
                PageSize = pagination.PageSize,
                TotalCount = totalCount
            };

            return ServiceResult<PagedResult<ClickEventDto>>.Ok(pagedResult);
        }
    }
}
