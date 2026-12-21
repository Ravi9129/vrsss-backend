using Microsoft.EntityFrameworkCore;
using vrsss.Application.Interfaces.Repositories;
using vrsss.Domain.Entities;
using vrsss.Infrastructure.Persistence;

namespace vrsss.Infrastructure.Repositories;

public class UserRepository(AppDbContext db) : Repository<User>(db), IUserRepository
{
    public Task<List<User>> ListAsync(CancellationToken ct) =>
        Set.AsNoTracking().OrderBy(user => user.FullName).ToListAsync(ct);

    public Task<User?> GetByEmailAsync(string email, CancellationToken ct) =>
        Set.AsNoTracking().FirstOrDefaultAsync(user => user.Email == email, ct);
}
