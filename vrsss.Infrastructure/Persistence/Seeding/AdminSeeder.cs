using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using vrsss.Application.Interfaces.External;
using vrsss.Domain.Entities;
using vrsss.Domain.Enums;

namespace vrsss.Infrastructure.Persistence.Seeding;

/// <summary>Creates the first admin from the "Seed" settings.</summary>
public class AdminSeeder : IDataSeeder
{
    private readonly AppDbContext _db;
    private readonly IPasswordService _passwords;
    private readonly IConfiguration _configuration;

    public AdminSeeder(AppDbContext db, IPasswordService passwords, IConfiguration configuration)
    {
        _db = db;
        _passwords = passwords;
        _configuration = configuration;
    }

    public async Task SeedAsync()
    {
        var email = _configuration["Seed:AdminEmail"];
        var password = _configuration["Seed:AdminPassword"];
        if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password) || await _db.Users.AnyAsync())
        {
            return;
        }

        var admin = new User
        {
            FullName = "Admin",
            Email = User.NormalizeEmail(email),
            Role = UserRole.Admin
        };
        admin.SetPassword(_passwords.Hash(password), mustChange: false);
        _db.Users.Add(admin);
        await _db.SaveChangesAsync();
    }
}
