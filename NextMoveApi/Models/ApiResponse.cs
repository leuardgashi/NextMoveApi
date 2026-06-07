namespace NextMoveApi.Models
{
    public class ApiResponse<T>
    {
        public bool Success { get; private set; }
        public T? Data { get; private set; }
        public List<ApiError>? Errors { get; private set; }

        public static ApiResponse<T> Ok(T data) => new()
        {
            Success = true,
            Data = data,
            Errors = null
        };

        public static ApiResponse<T> Fail(string code, string message) => new()
        {
            Success = false,
            Data = default,
            Errors = [new ApiError(code, message)]
        };
    }

    public record ApiError(string Code, string Message);
}
