namespace NextMoveApi.Models
{
    public class ServiceResult<T>
    {
        public bool Success { get; private set; }
        public T? Data { get; private set; }
        public string? ErrorCode { get; private set; }
        public string? ErrorMessage { get; private set; }

        public static ServiceResult<T> Ok(T data) => new()
        {
            Success = true,
            Data = data,
            ErrorCode = null,
            ErrorMessage = null
        };

        public static ServiceResult<T> Fail(string errorCode, string errorMessage) => new()
        {
            Success = false,
            Data = default,
            ErrorCode = errorCode,
            ErrorMessage = errorMessage
        };
    }

    public class ServiceResult
    {
        public bool Success { get; private set; }
        public string? ErrorCode { get; private set; }
        public string? ErrorMessage { get; private set; }

        public static ServiceResult Ok() => new()
        {
            Success = true,
            ErrorCode = null,
            ErrorMessage = null
        };

        public static ServiceResult Fail(string errorCode, string errorMessage) => new()
        {
            Success = false,
            ErrorCode = errorCode,
            ErrorMessage = errorMessage
        };
    }
}
