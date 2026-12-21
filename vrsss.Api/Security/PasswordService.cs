using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Identity;
using vrsss.Api.Interfaces.Security;

namespace vrsss.Api.Security;

public class PasswordService : IPasswordService
{
    /// <summary>Every hash of PasswordHasher starts like this and has this length.</summary>
    private const string HashStart = "AQAAAA";
    private const int HashLength = 84;

    private static readonly object NoUser = new();
    private readonly PasswordHasher<object> _hasher = new();

    public bool Matches(string stored, string password)
    {
        if (IsOldHash(stored))
        {
            return _hasher.VerifyHashedPassword(NoUser, stored, password) != PasswordVerificationResult.Failed;
        }
        return stored.Length > 0
            && CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(stored), Encoding.UTF8.GetBytes(password));
    }

    public bool IsOldHash(string stored) =>
        stored.Length == HashLength && stored.StartsWith(HashStart, StringComparison.Ordinal);
}
