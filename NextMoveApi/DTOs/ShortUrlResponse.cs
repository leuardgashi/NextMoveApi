namespace NextMoveApi.DTOs
{
    public class ShortUrlResponse
    {
        public int Id { get; set; }
        public string ShortCode { get; set; } = null!;
        public string ShortUrl { get; set; } = null!;
        public string OriginalUrl { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
        public DateTime ExpiresAt { get; set; }
        public bool IsActive { get; set; }
    }
}
