using Microsoft.EntityFrameworkCore;
using vrsss.Api.Data;
using vrsss.Api.Entities;
using vrsss.Api.Interfaces.Repositories;

namespace vrsss.Api.Repositories;

public class UserRepository : Repository<User>, IUserRepository
{
    public UserRepository(AppDbContext db)
        : base(db)
    {
    }

    public Task<List<User>> ListAsync(CancellationToken ct) =>
        Set.AsNoTracking().OrderBy(user => user.FullName).ToListAsync(ct);

    public Task<User?> GetByEmailAsync(string email, CancellationToken ct) =>
        Set.FirstOrDefaultAsync(user => user.Email == email, ct);
}
