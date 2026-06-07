using NextMoveApi.Entities;

namespace NextMoveApi.Interfaces
{
    public interface ITokenService
    {
        string GenerateToken(User user);
    }
}
