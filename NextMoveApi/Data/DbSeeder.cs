using Microsoft.EntityFrameworkCore;
using NextMoveApi.Entities;

namespace NextMoveApi.Data
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(AppDbContext context)
        {
            const int maxAttempts = 10;
            var delay = TimeSpan.FromSeconds(3);

            for (var attempt = 1; attempt <= maxAttempts; attempt++)
            {
                try
                {
                    await context.Database.EnsureCreatedAsync();
                    break;
                }
                catch (Exception) when (attempt < maxAttempts)
                {
                    await Task.Delay(delay);
                }
            }

            var seedUsers = new List<User>
            {
                new()
                {
                    Username = "marketer1",
                    Email = "marketer1@nextmove.local",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Password@123"),
                    CreatedAt = DateTime.UtcNow
                },
                new()
                {
                    Username = "creator1",
                    Email = "creator1@nextmove.local",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Password@123"),
                    CreatedAt = DateTime.UtcNow
                },
                new()
                {
                    Username = "analyst1",
                    Email = "analyst1@nextmove.local",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Password@123"),
                    CreatedAt = DateTime.UtcNow
                }
            };

            var existingUsernames = await context.Users
                .Select(u => u.Username.ToLower())
                .ToListAsync();

            var usersToInsert = seedUsers
                .Where(u => !existingUsernames.Contains(u.Username.ToLower()))
                .ToList();

            if (usersToInsert.Count == 0)
            {
                return;
            }

            await context.Users.AddRangeAsync(usersToInsert);
            await context.SaveChangesAsync();
        }
    }
}
