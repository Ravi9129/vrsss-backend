using vrsss.Api.Enums;

namespace vrsss.Api.Entities;

/// <summary>One "forgot password" request. The email holds the token, the database only its hash.</summary>
public class PasswordReset
{
    public static readonly TimeSpan ValidFor = TimeSpan.FromMinutes(30);

    public int PasswordResetId { get; set; }
    public AccountType AccountType { get; set; }

    /// <summary>UserId or CandidateId, depending on the account type.</summary>
    public int AccountId { get; set; }
    public string TokenHash { get; set; } = "";
    public DateTimeOffset ExpiresAt { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}
