namespace NextMoveApi.Interfaces
{
    public interface IShortCodeService
    {
        Task<string> GenerateUniqueCode();
    }
}
