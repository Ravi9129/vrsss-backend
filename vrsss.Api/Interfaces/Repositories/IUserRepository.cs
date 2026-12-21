using vrsss.Api.Entities;

namespace vrsss.Api.Interfaces.Repositories;

public interface IUserRepository
{
    Task<List<User>> ListAsync(CancellationToken ct);

    /// <summary>Expects a normalized email. Also finds one that was typed into the database with capitals or spaces.</summary>
    Task<User?> GetByEmailAsync(string email, CancellationToken ct);
    Task<User?> GetByIdAsync(int userId, CancellationToken ct);
    Task AddAsync(User user, CancellationToken ct);
    Task UpdateAsync(User user, CancellationToken ct);
    Task DeleteAsync(User user, CancellationToken ct);
}
