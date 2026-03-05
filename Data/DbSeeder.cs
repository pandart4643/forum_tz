using ForumApi.Entities;
using Microsoft.EntityFrameworkCore;

namespace ForumApi.Data;

    public static class DbSeeder
    {
        public static async Task SeedAdminAsync(ForumDbContext db, IConfiguration cfg)
        {
            var email = cfg["AdminSeed:Email"];
            var password = cfg["AdminSeed:Password"];
            var name = cfg["AdminSeed:Name"];

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
                return;
            email = email.Trim().ToLowerInvariant();
            var exists = await db.Users.AnyAsync(x => x.Email == email);
            if (exists) return;

            var admin = new User
            {
                Id = Guid.NewGuid(),
                Email = email,
                Name = string.IsNullOrWhiteSpace(name) ? "Admin" : name.Trim(),
                Role = UserRole.Admin,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
                CreatedAt = DateTime.UtcNow
            };
        db.Users.Add(admin);
        await db.SaveChangesAsync();

        }
    }

