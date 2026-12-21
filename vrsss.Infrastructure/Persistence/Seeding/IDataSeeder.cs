namespace vrsss.Infrastructure.Persistence.Seeding;

/// <summary>Adds records the site cannot start without. Does nothing when they exist.</summary>
public interface IDataSeeder
{
    Task SeedAsync();
}
