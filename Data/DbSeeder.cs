using RestaurantCRM.Auth.Models;
using BCrypt.Net;

namespace RestaurantCRM.Auth.Data;

public static class DbSeeder
{
    public static void Seed(AuthDbContext context)
    {
        if (context.Users.Any())
            return;

        var users = new List<User>
        {
            new User
            {
                Username = "user",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("user123"),
                Role = "User",
                CreatedAt = DateTime.UtcNow
            },
            new User
            {
                Username = "cook",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("cook1234"),
                Role = "Cook",
                CreatedAt = DateTime.UtcNow
            },
            new User
            {
                Username = "admin",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123"),
                Role = "Admin",
                CreatedAt = DateTime.UtcNow
            }
        };

        context.Users.AddRange(users);
        context.SaveChanges();
    }
}
