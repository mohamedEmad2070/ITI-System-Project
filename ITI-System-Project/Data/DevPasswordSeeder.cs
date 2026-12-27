using ITI_System_Project.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ITI_System_Project.Data;

// Development only: gives a password to seed users whose password_hash is NULL.
public static class DevPasswordSeeder
{
    public static async Task SeedAsync(WebApplication app)
    {
        var password = app.Configuration["Seed:Password"];
        if (string.IsNullOrWhiteSpace(password))
        {
            app.Logger.LogWarning("Seed:Password is not set. No passwords were seeded.");
            return;
        }

        using var scope = app.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<User>>();

        var users = await db.Users.Where(u => u.PasswordHash == null).ToListAsync();
        foreach (var user in users)
        {
            user.PasswordHash = hasher.HashPassword(user, password);
        }

        await db.SaveChangesAsync();
        app.Logger.LogInformation("Seeded passwords for {Count} users.", users.Count);
    }
}
