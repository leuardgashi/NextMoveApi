using Microsoft.AspNetCore.Mvc;
using NextMoveApi.DTOs;
using NextMoveApi.Interfaces;
using NextMoveApi.Models;

namespace NextMoveApi.Controllers
{
    [Route("api/v1/auth")]
    public class AuthController : ApiControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto loginDto)
        {
            var result = await _authService.Login(loginDto);

            if (!result.Success)
                return UnauthorizedResponse(result.ErrorCode!, result.ErrorMessage!);

            return OkResponse(new { token = result.Data });
        }
    }
}
