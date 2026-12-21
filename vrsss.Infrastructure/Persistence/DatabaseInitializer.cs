using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using vrsss.Application.Interfaces.External;
using vrsss.Domain.Entities;
using vrsss.Domain.Enums;

namespace vrsss.Infrastructure.Persistence;

/// <summary>Brings the database up to date and adds the records the site cannot start without.</summary>
public class DatabaseInitializer
{
    private readonly AppDbContext _db;
    private readonly IPasswordService _passwords;
    private readonly IConfiguration _configuration;

    public DatabaseInitializer(AppDbContext db, IPasswordService passwords, IConfiguration configuration)
    {
        _db = db;
        _passwords = passwords;
        _configuration = configuration;
    }

    private static readonly string[] StarterCities =
    [
        "Ahmedabad", "Bengaluru", "Chennai", "Delhi", "Faridabad", "Ghaziabad", "Gurugram", "Hyderabad",
        "Jaipur", "Kolkata", "Lucknow", "Mumbai", "Noida", "Pune", "Remote"
    ];

    public async Task RunAsync()
    {
        await _db.Database.MigrateAsync();

        if (!await _db.Cities.AnyAsync())
        {
            _db.Cities.AddRange(StarterCities.Select(name => new City { Name = name }));
        }

        var email = _configuration["Seed:AdminEmail"];
        var password = _configuration["Seed:AdminPassword"];
        if (!string.IsNullOrEmpty(email) && !string.IsNullOrEmpty(password) && !await _db.Users.AnyAsync())
        {
            var admin = new User
            {
                FullName = "Admin",
                Email = User.NormalizeEmail(email),
                Role = UserRole.Admin
            };
            admin.SetPassword(_passwords.Hash(password), mustChange: false);
            _db.Users.Add(admin);
        }

        await _db.SaveChangesAsync();
    }
}
