using vrsss.Domain.Entities;

namespace vrsss.Application.Interfaces.Repositories;

public interface IUserRepository : IRepository<User>
{
    Task<List<User>> ListAsync(CancellationToken ct);
    Task<User?> GetByEmailAsync(string email, CancellationToken ct);
}
