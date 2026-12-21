using System.ComponentModel.DataAnnotations;
using vrsss.Api.Common.Validation;

namespace vrsss.Api.DTOs.Auth;

public class ChangePasswordDto
{
    [Required]
    public string CurrentPassword { get; set; } = "";

    [Required]
    [StrongPassword]
    public string NewPassword { get; set; } = "";
}
