namespace NextMoveApi.DTOs
{
    public class CreateShortUrl
    {
        public string OriginalUrl { get; set; } = null!;
        public string? CustomAlias { get; set; }
        public DateTime? ExpiresAt { get; set; }
    }
}
