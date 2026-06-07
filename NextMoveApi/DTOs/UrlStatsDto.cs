namespace NextMoveApi.DTOs
{
    public class UrlStatsDto
    {
        public string ShortCode { get; set; } = null!;
        public string OriginalUrl { get; set; } = null!;
        public int TotalClicks { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? LastClickedAt { get; set; }

        public List<ClicksByDateDto> ClicksByDate { get; set; } = new();
        public List<TopReferrerDto> TopReferrers { get; set; } = new();
    }

    public class ClicksByDateDto
    {
        public DateTime Date { get; set; }
        public int Clicks { get; set; }
    }

    public class TopReferrerDto
    {
        public string Referrer { get; set; } = null!;
        public int Clicks { get; set; }
    }
}
