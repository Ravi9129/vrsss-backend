using vrsss.Api.Enums;

namespace vrsss.Api.Entities;

public class User
{
    public const int MaxFailedLogins = 5;
    public static readonly TimeSpan LockTime = TimeSpan.FromMinutes(15);

    public int UserId { get; set; }
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    /// <summary>As the user typed it, so the administrator can read it.</summary>
    public string Password { get; private set; } = "";
    public UserRole Role { get; set; }
    public UserStatus Status { get; set; } = UserStatus.Active;
    public List<PageAccess> PageAccess { get; set; } = [];

    /// <summary>True while the user still has a password that an admin chose.</summary>
    public bool MustChangePassword { get; private set; }
    public int FailedLogins { get; private set; }
    public DateTimeOffset? LockedUntil { get; private set; }
    public DateTimeOffset? LastLoginAt { get; private set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    /// <summary>Emails are stored and compared in this form.</summary>
    public static string NormalizeEmail(string email) => email.Trim().ToLowerInvariant();

    public bool Can(string page, AccessAction action) =>
        Role == UserRole.Admin || PageAccess.Any(item => item.Page == page && item.Allows(action));

    public bool IsLocked(DateTimeOffset now) => LockedUntil > now;

    public void RecordFailedLogin(DateTimeOffset now)
    {
        FailedLogins++;
        if (FailedLogins >= MaxFailedLogins)
        {
            LockedUntil = now + LockTime;
            FailedLogins = 0;
        }
    }

    public void RecordLogin(DateTimeOffset now)
    {
        LastLoginAt = now;
        ClearLock();
    }

    public void SetPassword(string password, bool mustChange)
    {
        Password = password;
        MustChangePassword = mustChange;
        ClearLock();
    }

    private void ClearLock()
    {
        FailedLogins = 0;
        LockedUntil = null;
    }
}
