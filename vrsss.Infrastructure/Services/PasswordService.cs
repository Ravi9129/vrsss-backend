using Microsoft.AspNetCore.Identity;
using vrsss.Application.Interfaces.External;

namespace vrsss.Infrastructure.Services;

public class PasswordService : IPasswordService
{
    private static readonly object NoUser = new();
    private readonly PasswordHasher<object> _hasher = new();

    public string Hash(string password) => _hasher.HashPassword(NoUser, password);

    public bool Verify(string hash, string password) =>
        _hasher.VerifyHashedPassword(NoUser, hash, password) != PasswordVerificationResult.Failed;
}
