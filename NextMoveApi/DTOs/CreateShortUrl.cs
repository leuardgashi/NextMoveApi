using System.ComponentModel.DataAnnotations;

namespace NextMoveApi.DTOs
{
    public class CreateShortUrl
    {
        [Required(ErrorMessage = "OriginalUrl is required")]
        [MaxLength(2048, ErrorMessage = "URL cannot exceed 2048 characters")]
        [Url(ErrorMessage = "Invalid URL format")]
        public string OriginalUrl { get; set; } = null!;

        [MinLength(3, ErrorMessage = "Custom alias must be at least 3 characters")]
        [MaxLength(50, ErrorMessage = "Custom alias cannot exceed 50 characters")]
        [RegularExpression(@"^[a-zA-Z0-9-_]+$", ErrorMessage = "Custom alias can only contain letters, numbers, hyphens and underscores")]
        public string? CustomAlias { get; set; }

        public DateTime? ExpiresAt { get; set; }
    }
}
