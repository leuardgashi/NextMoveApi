using System.ComponentModel.DataAnnotations;

namespace NextMoveApi.DTOs
{
    public class UpdateShortUrl
    {
        [Required(ErrorMessage = "OriginalUrl is required")]
        [MaxLength(2048, ErrorMessage = "URL cannot exceed 2048 characters")]
        [Url(ErrorMessage = "Invalid URL format")]
        public string OriginalUrl { get; set; } = null!;

        public DateTime? ExpiresAt { get; set; }

        public bool IsActive { get; set; }
    }
}
