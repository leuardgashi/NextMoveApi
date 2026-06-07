using NextMoveApi.DTOs;
using NextMoveApi.Models;

namespace NextMoveApi.Interfaces
{
    public interface IAuthService
    {
        Task<ServiceResult<string>> Login(LoginDto request);
    }
}
