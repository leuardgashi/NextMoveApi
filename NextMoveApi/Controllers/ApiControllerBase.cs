using Microsoft.AspNetCore.Mvc;
using NextMoveApi.Models;

namespace NextMoveApi.Controllers
{
    [ApiController]
    public abstract class ApiControllerBase : ControllerBase
    {
        protected string BaseUrl => $"{Request.Scheme}://{Request.Host}";

        protected IActionResult OkResponse<T>(T data)
            => Ok(ApiResponse<T>.Ok(data));

        protected IActionResult CreatedResponse<T>(string actionName, object routeValues, T data)
            => CreatedAtAction(actionName, routeValues, ApiResponse<T>.Ok(data));

        protected IActionResult NotFoundResponse(string code, string message)
            => NotFound(ApiResponse<object>.Fail(code, message));

        protected IActionResult BadRequestResponse(string code, string message)
            => BadRequest(ApiResponse<object>.Fail(code, message));

        protected IActionResult UnauthorizedResponse(string code, string message)
            => Unauthorized(ApiResponse<object>.Fail(code, message));

        protected IActionResult GoneResponse(string code, string message)
            => StatusCode(410, ApiResponse<object>.Fail(code, message));
    }
}
