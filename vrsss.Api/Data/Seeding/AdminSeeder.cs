using vrsss.Api.Entities;
using vrsss.Api.Enums;
using vrsss.Api.Interfaces.Seeding;

namespace vrsss.Api.Data.Seeding;

/// <summary>
/// Creates the first admin in a new database. An admin that exists is never changed.
/// A live server sets its own login with Seed__AdminEmail and Seed__AdminPassword.
/// </summary>
public class AdminSeeder : IDataSeeder
{
    private const string DefaultEmail = "admin@vrsss.local";
    private const string DefaultPassword = "Dev-f147ce097b17";

    private readonly IConfiguration _configuration;

    public AdminSeeder(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public void Seed(AppDbContext db)
    {
        if (db.Users.Any())
        {
            return;
        }

        var email = _configuration["Seed:AdminEmail"];
        var password = _configuration["Seed:AdminPassword"];
        var isDefaultPassword = string.IsNullOrEmpty(password);

        var admin = new User
        {
            FullName = "Admin",
            Email = User.NormalizeEmail(string.IsNullOrEmpty(email) ? DefaultEmail : email),
            Role = UserRole.Admin
        };
        // Everyone who sees the code knows the default password, so the first sign-in has to replace it.
        admin.SetPassword(isDefaultPassword ? DefaultPassword : password!, isDefaultPassword);
        db.Users.Add(admin);
        db.SaveChanges();
    }
}
