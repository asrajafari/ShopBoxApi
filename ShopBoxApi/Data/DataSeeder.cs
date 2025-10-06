using ShopBoxApi.Entities;
using System.Security.Cryptography;
using System.Text;

namespace ShopBoxApi.Data;

public static class DataSeeder
{
    public static void Seed(AppDbContext db)
    {
        if (!db.Products.Any())
        {
            db.Products.AddRange(
                new Product { Name = "Coffee Beans 250g", Price = 9.99m, Stock = 50 },
                new Product { Name = "Espresso Maker", Price = 79.50m, Stock = 10 },
                new Product { Name = "Ceramic Cup", Price = 5.00m, Stock = 100 }
            );
        }

        if (!db.Users.Any())
        {
            var admin = new User
            {
                Username = "admin",
                Role = "Admin",
                PasswordHash = HashPassword("admin123")
            };
            db.Users.Add(admin);
        }

        db.SaveChanges();
    }

    // Simple hashing (for demo). Use a proper password hashing in prod (BCrypt/Argon2).
    private static string HashPassword(string password)
    {
        using var sha = SHA256.Create();
        var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
        return Convert.ToBase64String(bytes);
    }
}