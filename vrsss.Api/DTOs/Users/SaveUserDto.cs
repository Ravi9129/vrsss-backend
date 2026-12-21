using System.ComponentModel.DataAnnotations;
using vrsss.Api.Common.Validation;
using vrsss.Api.Enums;

namespace vrsss.Api.DTOs.Users;

public class SaveUserDto
{
    [Required]
    [MaxLength(150)]
    public string FullName { get; set; } = "";

    [Required]
    [EmailAddress]
    [MaxLength(200)]
    public string Email { get; set; } = "";

    [StrongPassword]
    public string? Password { get; set; }

    [EnumDataType(typeof(UserRole))]
    public UserRole Role { get; set; }

    public bool IsActive { get; set; }
    public bool MustChangePassword { get; set; }
    /// <summary>Required, so that leaving it out never clears a user's access by accident.</summary>
    [Required]
    public List<PageAccessDto> PageAccess { get; set; } = null!;
}
