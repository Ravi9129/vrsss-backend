using Microsoft.EntityFrameworkCore;
using vrsss.Infrastructure.Persistence.Seeding;

namespace vrsss.Infrastructure.Persistence;

/// <summary>Brings the tables up to date, then runs every registered seeder.</summary>
public class DatabaseInitializer
{
    private readonly AppDbContext _db;
    private readonly IEnumerable<IDataSeeder> _seeders;

    public DatabaseInitializer(AppDbContext db, IEnumerable<IDataSeeder> seeders)
    {
        _db = db;
        _seeders = seeders;
    }

    public async Task RunAsync()
    {
        await _db.Database.MigrateAsync();
        foreach (var seeder in _seeders)
        {
            await seeder.SeedAsync();
        }
    }
}
