using Microsoft.EntityFrameworkCore;
using vrsss.Application.Interfaces.Repositories;
using vrsss.Domain.Entities;
using vrsss.Infrastructure.Persistence;

namespace vrsss.Infrastructure.Repositories;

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
