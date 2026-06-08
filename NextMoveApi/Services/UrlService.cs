using Microsoft.EntityFrameworkCore;
using NextMoveApi.Data;
using NextMoveApi.DTOs;
using NextMoveApi.Entities;
using NextMoveApi.Helpers;
using NextMoveApi.Interfaces;
using NextMoveApi.Models;

namespace NextMoveApi.Services
{
    public class UrlService : IUrlService
    {
        private readonly AppDbContext _context;
        private readonly IShortCodeService _shortCodeService;

        public UrlService(AppDbContext context, IShortCodeService shortCodeService)
        {
            _context = context;
            _shortCodeService = shortCodeService;
        }

        public async Task<ServiceResult<ShortUrlResponse>> Create(CreateShortUrl dto, int userId, string baseUrl)
        {
            if (string.IsNullOrWhiteSpace(dto.OriginalUrl))
            {
                return ServiceResult<ShortUrlResponse>.Fail(
                    ErrorCodes.InvalidUrlOrAlias,
                    "Original URL is required.");
            }

            if (dto.OriginalUrl.Length > 2048)
            {
                return ServiceResult<ShortUrlResponse>.Fail(
                    ErrorCodes.InvalidUrlOrAlias,
                    "URL cannot exceed 2048 characters.");
            }

            if (!UrlValidator.IsValidUrl(dto.OriginalUrl))
            {
                return ServiceResult<ShortUrlResponse>.Fail(
                    ErrorCodes.InvalidUrlOrAlias,
                    "The URL format is invalid.");
            }

            // Dont allow shortening your own short URLs
            if (UrlValidator.IsRedirectLoop(dto.OriginalUrl, baseUrl))
            {
                return ServiceResult<ShortUrlResponse>.Fail(
                    ErrorCodes.InvalidUrlOrAlias,
                    "Cannot create a short URL that redirects to this service.");
            }

            if (dto.ExpiresAt.HasValue)
            {
                var expiresAtUtc = dto.ExpiresAt.Value.ToUniversalTime();
                if (expiresAtUtc <= DateTime.UtcNow)
                {
                    return ServiceResult<ShortUrlResponse>.Fail(
                        ErrorCodes.InvalidUrlOrAlias,
                        "Expiration date must be in the future.");
                }

                dto.ExpiresAt = expiresAtUtc;
            }

            string shortCode;

            if (!string.IsNullOrWhiteSpace(dto.CustomAlias))
            {
                if (dto.CustomAlias.Length < 3)
                {
                    return ServiceResult<ShortUrlResponse>.Fail(
                        ErrorCodes.InvalidUrlOrAlias,
                        "Custom alias must be at least 3 characters.");
                }

                if (dto.CustomAlias.Length > 50)
                {
                    return ServiceResult<ShortUrlResponse>.Fail(
                        ErrorCodes.InvalidUrlOrAlias,
                        "Custom alias cannot exceed 50 characters.");
                }

                if (!System.Text.RegularExpressions.Regex.IsMatch(dto.CustomAlias, @"^[a-zA-Z0-9-_]+$"))
                {
                    return ServiceResult<ShortUrlResponse>.Fail(
                        ErrorCodes.InvalidUrlOrAlias,
                        "Custom alias can only contain letters, numbers, hyphens and underscores.");
                }

                shortCode = UrlValidator.NormalizeAlias(dto.CustomAlias);

                if (UrlValidator.IsReservedWord(shortCode))
                {
                    return ServiceResult<ShortUrlResponse>.Fail(
                        ErrorCodes.InvalidUrlOrAlias,
                        "The custom alias is a reserved word.");
                }

                var aliasExists = await _context.ShortUrls
                    .AnyAsync(s => s.ShortCode.ToLower() == shortCode);

                if (aliasExists)
                {
                    return ServiceResult<ShortUrlResponse>.Fail(
                        ErrorCodes.InvalidUrlOrAlias,
                        "The custom alias already exists.");
                }
            }
            else
            {
                shortCode = await _shortCodeService.GenerateUniqueCode();
            }

            var shortUrl = new ShortUrl
            {
                UserId = userId,
                OriginalUrl = dto.OriginalUrl,
                ShortCode = shortCode,
                CreatedAt = DateTime.UtcNow,
                ExpiresAt = dto.ExpiresAt,
                IsActive = true,
                TotalClicks = 0
            };

            _context.ShortUrls.Add(shortUrl);
            await _context.SaveChangesAsync();

            return ServiceResult<ShortUrlResponse>.Ok(MapToDto(shortUrl, baseUrl));
        }

        public async Task<ServiceResult<PagedResult<ShortUrlResponse>>> GetMyUrls(int userId, string baseUrl, PaginationParams pagination)
        {
            var query = _context.ShortUrls
                .AsNoTracking()
                .Where(x => x.UserId == userId)
                .OrderByDescending(x => x.CreatedAt);

            var totalCount = await query.CountAsync();

            var items = await query
                .Skip((pagination.Page - 1) * pagination.PageSize)
                .Take(pagination.PageSize)
                .Select(x => MapToDto(x, baseUrl))
                .ToListAsync();

            var pagedResult = new PagedResult<ShortUrlResponse>
            {
                Items = items,
                Page = pagination.Page,
                PageSize = pagination.PageSize,
                TotalCount = totalCount
            };

            return ServiceResult<PagedResult<ShortUrlResponse>>.Ok(pagedResult);
        }

        public async Task<ServiceResult<ShortUrlResponse>> GetByShortCode(string shortCode, int userId, string baseUrl)
        {
            var shortUrl = await _context.ShortUrls
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.ShortCode == shortCode && x.UserId == userId);

            if (shortUrl == null)
            {
                return ServiceResult<ShortUrlResponse>.Fail(
                    ErrorCodes.UrlNotFound,
                    "The short URL was not found.");
            }

            return ServiceResult<ShortUrlResponse>.Ok(MapToDto(shortUrl, baseUrl));
        }

        public async Task<ServiceResult<ShortUrlResponse>> Update(
            string shortCode,
            UpdateShortUrl dto,
            int userId,
            string baseUrl)
        {
            var shortUrl = await _context.ShortUrls
                .FirstOrDefaultAsync(x => x.ShortCode == shortCode && x.UserId == userId);

            if (shortUrl == null)
            {
                return ServiceResult<ShortUrlResponse>.Fail(
                    ErrorCodes.UrlNotFound,
                    "Short URL was not found.");
            }

            if (string.IsNullOrWhiteSpace(dto.OriginalUrl))
            {
                return ServiceResult<ShortUrlResponse>.Fail(
                    ErrorCodes.InvalidUrlOrAlias,
                    "Original URL is required.");
            }

            if (dto.OriginalUrl.Length > 2048)
            {
                return ServiceResult<ShortUrlResponse>.Fail(
                    ErrorCodes.InvalidUrlOrAlias,
                    "URL cannot exceed 2048 characters.");
            }

            if (!UrlValidator.IsValidUrl(dto.OriginalUrl))
            {
                return ServiceResult<ShortUrlResponse>.Fail(
                    ErrorCodes.InvalidUrlOrAlias,
                    "The URL format is invalid.");
            }

            if (UrlValidator.IsRedirectLoop(dto.OriginalUrl, baseUrl))
            {
                return ServiceResult<ShortUrlResponse>.Fail(
                    ErrorCodes.InvalidUrlOrAlias,
                    "Cannot update URL to redirect to this service.");
            }

            if (dto.ExpiresAt.HasValue)
            {
                var expiresAtUtc = dto.ExpiresAt.Value.ToUniversalTime();
                if (expiresAtUtc <= DateTime.UtcNow)
                {
                    return ServiceResult<ShortUrlResponse>.Fail(
                        ErrorCodes.InvalidUrlOrAlias,
                        "Expiration date must be in the future.");
                }

                dto.ExpiresAt = expiresAtUtc;
            }

            shortUrl.OriginalUrl = dto.OriginalUrl;
            shortUrl.ExpiresAt   = dto.ExpiresAt;
            shortUrl.IsActive    = dto.IsActive;

            await _context.SaveChangesAsync();

            return ServiceResult<ShortUrlResponse>.Ok(MapToDto(shortUrl, baseUrl));
        }

        public async Task<ServiceResult> Delete(string shortCode, int userId)
        {
            var shortUrl = await _context.ShortUrls
                .FirstOrDefaultAsync(x => x.ShortCode == shortCode && x.UserId == userId);

            if (shortUrl == null)
            {
                return ServiceResult.Fail(
                    ErrorCodes.UrlNotFound,
                    "The short URL was not found.");
            }

            _context.ShortUrls.Remove(shortUrl);
            await _context.SaveChangesAsync();

            return ServiceResult.Ok();
        }

        public async Task<RedirectResult> GetOriginalUrlForRedirect(
            string shortCode,
            string? referrer,
            string? userAgent)
        {
            var shortUrl = await _context.ShortUrls
                .FirstOrDefaultAsync(x => x.ShortCode == shortCode);

            if (shortUrl == null)
            {
                return RedirectResult.ErrorResult(RedirectError.NotFound);
            }

            if (!shortUrl.IsActive)
            {
                return RedirectResult.ErrorResult(RedirectError.Inactive);
            }

            if (shortUrl.ExpiresAt.HasValue)
            {
                var expiresAtUtc = shortUrl.ExpiresAt.Value.Kind == DateTimeKind.Unspecified
                    ? DateTime.SpecifyKind(shortUrl.ExpiresAt.Value, DateTimeKind.Utc)
                    : shortUrl.ExpiresAt.Value.ToUniversalTime();

                if (expiresAtUtc <= DateTime.UtcNow)
                {
                    return RedirectResult.ErrorResult(RedirectError.Expired);
                }
            }

            var clickEvent = new ClickEvent
            {
                ShortUrlId = shortUrl.Id,
                ClickedAt = DateTime.UtcNow,
                Referrer = referrer,
                UserAgent = userAgent
            };

            _context.ClickEvents.Add(clickEvent);

            shortUrl.TotalClicks += 1;
            shortUrl.LastClickedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return RedirectResult.SuccessResult(shortUrl.OriginalUrl);
        }

        public static ShortUrlResponse MapToDto(ShortUrl shortUrl, string baseUrl)
        {
            return new ShortUrlResponse
            {
                Id = shortUrl.Id,
                ShortCode = shortUrl.ShortCode,
                ShortUrl = $"{baseUrl}/{shortUrl.ShortCode}",
                OriginalUrl = shortUrl.OriginalUrl,
                CreatedAt = shortUrl.CreatedAt,
                ExpiresAt = shortUrl.ExpiresAt ?? DateTime.MaxValue,
                IsActive = shortUrl.IsActive
            };
        }
    }
}
