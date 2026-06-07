namespace NextMoveApi.DTOs
{
    public class ClickEventDto
    {
        public DateTime ClickedAt { get; set; }
        public string? Referrer { get; set; }
        public string? UserAgent { get; set; }
    }
}
