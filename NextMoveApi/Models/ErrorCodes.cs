namespace NextMoveApi.Models
{
    public static class ErrorCodes
    {
        public const string InvalidCredentials = "INVALID_CREDENTIALS";
        public const string InvalidUrlOrAlias  = "INVALID_URL_OR_ALIAS";
        public const string UrlNotFound        = "URL_NOT_FOUND";
        public const string UrlNotFoundOrInvalid = "URL_NOT_FOUND_OR_INVALID";
        public const string UrlExpired         = "URL_EXPIRED";
        public const string UrlDisabled        = "URL_DISABLED";
        public const string InternalServerError = "INTERNAL_SERVER_ERROR";
    }
}
