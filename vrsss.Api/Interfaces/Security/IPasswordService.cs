namespace vrsss.Api.Interfaces.Security;

/// <summary>
/// Passwords are stored as typed, so the administrator can read the team's passwords.
/// Accounts made before that still hold a hash until their next sign-in.
/// </summary>
public interface IPasswordService
{
    /// <summary>True when the typed password matches the stored one, plain or an old hash.</summary>
    bool Matches(string stored, string password);

    /// <summary>True for a hash from before passwords were stored as typed.</summary>
    bool IsOldHash(string stored);
}
