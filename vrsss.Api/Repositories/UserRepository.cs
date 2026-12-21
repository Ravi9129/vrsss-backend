using Microsoft.EntityFrameworkCore;
using vrsss.Api.Data;
using vrsss.Api.Entities;
using vrsss.Api.Interfaces.Repositories;

namespace vrsss.Api.Repositories;

public class UserRepository : IUserRepository
{
    private readonly AppDbContext _db;

    public UserRepository(AppDbContext db)
    {
        _db = db;
    }

    public Task<List<User>> ListAsync(CancellationToken ct) =>
        _db.Users.AsNoTracking().OrderBy(user => user.FullName).ToListAsync(ct);

    public Task<User?> GetByEmailAsync(string email, CancellationToken ct) =>
        _db.Users.FirstOrDefaultAsync(user => user.Email.Trim().ToLower() == email, ct);

    public Task<User?> GetByIdAsync(int userId, CancellationToken ct) =>
        _db.Users.FirstOrDefaultAsync(user => user.UserId == userId, ct);

    public Task AddAsync(User user, CancellationToken ct)
    {
        _db.Users.Add(user);
        return _db.SaveChangesAsync(ct);
    }

    public Task UpdateAsync(User user, CancellationToken ct)
    {
        // Loaded with this context, only the changed columns are saved, so two people never undo each other's changes.
        if (_db.Entry(user).State == EntityState.Detached)
        {
            _db.Users.Update(user);
        }
        return _db.SaveChangesAsync(ct);
    }

    public Task DeleteAsync(User user, CancellationToken ct)
    {
        _db.Users.Remove(user);
        return _db.SaveChangesAsync(ct);
    }
}
