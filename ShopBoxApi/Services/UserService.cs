using Microsoft.EntityFrameworkCore;
using ShopBoxApi.Data;
using ShopBoxApi.DTOs;
using ShopBoxApi.Entities;
using System.Security.Cryptography;
using System.Text;
using ShopBoxApi.Logging;

namespace ShopBoxApi.Services;

public class UserService : IUserService
{
    private readonly AppDbContext _db;
    private readonly IJwtService _jwt;
    private readonly ILogService _log;

    public UserService(AppDbContext db, IJwtService jwt, ILogService log)
    {
        _db = db;
        _jwt = jwt;
        _log = log;
    }

    public async Task<UserResponseDTO> RegisterAsync(UserRegisterDTO dto)
    {
        if (await _db.Users.AnyAsync(u => u.Username == dto.Username))
            throw new Exception("Username already exists");

        var user = new User
        {
            Username = dto.Username,
            PasswordHash = Hash(dto.Password),
            Role = "Customer"
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        _log.Log($"User registered: {user.Username} ({user.Id})");

        return new UserResponseDTO(user.Id, user.Username, user.Role);
    }

    public async Task<string?> AuthenticateAsync(UserLoginDTO dto)
    {
        var hash = Hash(dto.Password);
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Username == dto.Username && u.PasswordHash == hash);
        if (user == null) return null;

        var token = _jwt.GenerateToken(user.Id, user.Username, user.Role);
        _log.Log($"User authenticated: {user.Username}");
        return token;
    }

    public async Task<UserResponseDTO?> GetByIdAsync(int id)
    {
        var u = await _db.Users.FindAsync(id);
        return u == null ? null : new UserResponseDTO(u.Id, u.Username, u.Role);
    }

    // Simple SHA256 hashing (demo only)
    private static string Hash(string input)
    {
        using var sha = SHA256.Create();
        var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(input));
        return Convert.ToBase64String(bytes);
    }
}