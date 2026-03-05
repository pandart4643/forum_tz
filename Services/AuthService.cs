using ForumApi.Data;
using ForumApi.Entities;
using Microsoft.EntityFrameworkCore;

namespace ForumApi.Services;

public class AuthService
{
    private readonly ForumDbContext _db;
    public AuthService(ForumDbContext db) => _db = db;

    public async Task<User> Register(string email, string password, string name)
    {
        email = (email ?? "").Trim().ToLowerInvariant();
        name = (name ?? "").Trim();

        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
            throw new InvalidOperationException("Некорректный email");

        if (string.IsNullOrWhiteSpace(name))
            throw new InvalidOperationException("Имя не должно быть пустым");

        if (string.IsNullOrWhiteSpace(password) || password.Length < 6)
            throw new InvalidOperationException("Пароль должен быть не короче 6 символов");

        if (await _db.Users.AnyAsync(x => x.Email == email))
            throw new InvalidOperationException("Пользователь с таким email уже существует");

        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = email,
            Name = name,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
            Role = UserRole.User,
            CreatedAt = DateTime.UtcNow
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();
        return user;
    }

    public async Task<User> ValidateCredentials(string email, string password)
    {
        email = (email ?? "").Trim().ToLowerInvariant();

        var user = await _db.Users.SingleOrDefaultAsync(x => x.Email == email)
                   ?? throw new InvalidOperationException("Неверный email или пароль");

        if (!BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
            throw new InvalidOperationException("Неверный email или пароль");

        return user;
    }
}