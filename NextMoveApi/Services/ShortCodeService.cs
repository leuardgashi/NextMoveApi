using Microsoft.EntityFrameworkCore;
using NextMoveApi.Data;
using NextMoveApi.Interfaces;

namespace NextMoveApi.Services
{
    public class ShortCodeService : IShortCodeService
    {
        private readonly AppDbContext _context;
        private const string Characters = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";

        public ShortCodeService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<string> GenerateUniqueCode()
        {
            for (int attempt = 0; attempt < 5; attempt++)
            {
                var code = new string(Enumerable.Repeat(Characters, 6)
                    .Select(x => x[Random.Shared.Next(x.Length)])
                    .ToArray());

                var exists = await _context.ShortUrls.AnyAsync(s => s.ShortCode == code);

                if (!exists)
                    return code;
            }

            throw new InvalidOperationException("Could not generate a unique short code after 5 attempts.");
        }
    }
}
