using vrsss.Api.Data;

namespace vrsss.Api.Interfaces.Seeding;

/// <summary>Adds records that nobody can add by hand yet, such as the first admin. Does nothing when they exist.</summary>
public interface IDataSeeder
{
    void Seed(AppDbContext db);
}
