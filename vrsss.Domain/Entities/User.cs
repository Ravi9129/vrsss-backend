using vrsss.Domain.Common;
using vrsss.Domain.Enums;

namespace vrsss.Domain.Entities;

public class User : BaseEntity
{
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public UserRole Role { get; set; }
    public bool IsActive { get; set; } = true;
    public List<PageAccess> PageAccess { get; set; } = [];

    /// <summary>Emails are stored and compared in this form.</summary>
    public static string NormalizeEmail(string email) => email.Trim().ToLowerInvariant();

    public bool Can(string page, AccessAction action) =>
        Role == UserRole.Admin || PageAccess.Any(item => item.Page == page && item.Allows(action));
}
