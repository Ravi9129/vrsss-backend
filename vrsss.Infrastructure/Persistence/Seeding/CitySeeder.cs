using Microsoft.EntityFrameworkCore;
using vrsss.Domain.Entities;

namespace vrsss.Infrastructure.Persistence.Seeding;

public class CitySeeder : IDataSeeder
{
    private static readonly string[] StarterCities =
    [
        "Ahmedabad", "Bengaluru", "Chennai", "Delhi", "Faridabad", "Ghaziabad", "Gurugram", "Hyderabad",
        "Jaipur", "Kolkata", "Lucknow", "Mumbai", "Noida", "Pune", "Remote"
    ];

    private readonly AppDbContext _db;

    public CitySeeder(AppDbContext db)
    {
        _db = db;
    }

    public async Task SeedAsync()
    {
        if (await _db.Cities.AnyAsync())
        {
            return;
        }

        _db.Cities.AddRange(StarterCities.Select(name => new City { Name = name }));
        await _db.SaveChangesAsync();
    }
}
