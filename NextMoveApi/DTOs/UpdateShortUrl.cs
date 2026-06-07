namespace NextMoveApi.DTOs
{
    public class UpdateShortUrl
    {
        public string OriginalUrl { get; set; } = null!;
        public DateTime? ExpiresAt { get; set; }
        public bool IsActive { get; set; }
    }
}
