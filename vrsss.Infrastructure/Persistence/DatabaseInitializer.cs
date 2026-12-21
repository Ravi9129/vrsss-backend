using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using vrsss.Application.Interfaces.External;
using vrsss.Domain.Entities;
using vrsss.Domain.Enums;

namespace vrsss.Infrastructure.Persistence;

/// <summary>Brings the database up to date and adds the records the site cannot start without.</summary>
public class DatabaseInitializer(AppDbContext db, IPasswordService passwords, IConfiguration configuration)
{
    private static readonly string[] StarterCities =
    [
        "Ahmedabad", "Bengaluru", "Chennai", "Delhi", "Faridabad", "Ghaziabad", "Gurugram", "Hyderabad",
        "Jaipur", "Kolkata", "Lucknow", "Mumbai", "Noida", "Pune", "Remote"
    ];

    public async Task RunAsync()
    {
        await db.Database.MigrateAsync();

        if (!await db.Cities.AnyAsync())
        {
            db.Cities.AddRange(StarterCities.Select(name => new City { Name = name }));
        }

        var email = configuration["Seed:AdminEmail"];
        var password = configuration["Seed:AdminPassword"];
        if (!string.IsNullOrEmpty(email) && !string.IsNullOrEmpty(password) && !await db.Users.AnyAsync())
        {
            var admin = new User
            {
                FullName = "Admin",
                Email = User.NormalizeEmail(email),
                Role = UserRole.Admin
            };
            admin.SetPassword(passwords.Hash(password), mustChange: false);
            db.Users.Add(admin);
        }

        await db.SaveChangesAsync();
    }
}
