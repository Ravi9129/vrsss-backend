using vrsss.Api.Entities;

namespace vrsss.Api.Interfaces.Repositories;

public interface IUserRepository : IRepository<User>
{
    Task<List<User>> ListAsync(CancellationToken ct);
    Task<User?> GetByEmailAsync(string email, CancellationToken ct);
}
