namespace NextMoveApi.Helpers
{
    public static class UrlValidator
    {
        private static readonly HashSet<string> ReservedWords = new(StringComparer.OrdinalIgnoreCase)
        {
            "api", "admin", "health", "swagger", "auth", "login",
            "register", "user", "users", "url", "urls", "analytics",
            "stats", "clicks", "redirect", "v1", "v2", "test", "demo"
        };

        public static bool IsReservedWord(string alias)
        {
            return ReservedWords.Contains(alias);
        }

        public static bool IsValidUrl(string url)
        {
            if (string.IsNullOrWhiteSpace(url))
                return false;

            return Uri.TryCreate(url, UriKind.Absolute, out var uriResult) &&
                   (uriResult.Scheme == Uri.UriSchemeHttp || uriResult.Scheme == Uri.UriSchemeHttps);
        }

        public static bool IsRedirectLoop(string originalUrl, string baseUrl)
        {
            if (string.IsNullOrWhiteSpace(originalUrl) || string.IsNullOrWhiteSpace(baseUrl))
                return false;

            // Check if the original URL starts with the service base URL
            return originalUrl.StartsWith(baseUrl, StringComparison.OrdinalIgnoreCase);
        }

        public static string NormalizeAlias(string alias)
        {
            return alias.ToLowerInvariant().Trim();
        }
    }
}
