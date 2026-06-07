namespace NextMoveApi.Models
{
    public class RedirectResult
    {
        public bool Success { get; set; }
        public string? OriginalUrl { get; set; }
        public RedirectError? Error { get; set; }

        public static RedirectResult SuccessResult(string originalUrl) => new()
        {
            Success = true,
            OriginalUrl = originalUrl
        };

        public static RedirectResult ErrorResult(RedirectError error) => new()
        {
            Success = false,
            Error = error
        };
    }

    public enum RedirectError
    {
        NotFound,
        Expired,
        Inactive
    }
}
