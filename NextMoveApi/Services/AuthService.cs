using Microsoft.EntityFrameworkCore;
using NextMoveApi.Data;
using NextMoveApi.DTOs;
using NextMoveApi.Interfaces;
using NextMoveApi.Models;

namespace NextMoveApi.Services
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _context;
        private readonly ITokenService _tokenService;

        public AuthService(AppDbContext context, ITokenService tokenService)
        {
            _context = context;
            _tokenService = tokenService;
        }

        public async Task<ServiceResult<string>> Login(LoginDto loginDto)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(x => x.Username == loginDto.Username);

            if (user == null)
                return ServiceResult<string>.Fail(
                    ErrorCodes.InvalidCredentials,
                    "Invalid username or password.");

            var isPasswordValid = BCrypt.Net.BCrypt.Verify(
                loginDto.Password,
                user.PasswordHash
            );

            if (!isPasswordValid)
                return ServiceResult<string>.Fail(
                    ErrorCodes.InvalidCredentials,
                    "Invalid username or password.");

            var token = _tokenService.GenerateToken(user);
            return ServiceResult<string>.Ok(token);
        }
    }
}
