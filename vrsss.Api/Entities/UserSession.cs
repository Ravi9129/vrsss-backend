namespace vrsss.Api.Entities;

/// <summary>One sign-in on one browser. Deleting it signs that browser out at once.</summary>
public class UserSession
{
    public int UserSessionId { get; set; }
    public int UserId { get; set; }
    public User User { get; set; } = null!;

    /// <summary>Only hashes are stored, so the database never holds a usable token.</summary>
    public string TokenHash { get; set; } = "";

    /// <summary>The token replaced last. Seeing it again means it was copied.</summary>
    public string PreviousTokenHash { get; set; } = "";
    public DateTimeOffset ExpiresAt { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}
