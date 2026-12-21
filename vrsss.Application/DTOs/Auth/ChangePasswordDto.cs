using System.ComponentModel.DataAnnotations;
using vrsss.Application.Common.Validation;

namespace vrsss.Application.DTOs.Auth;

public class ChangePasswordDto
{
    [Required]
    public string CurrentPassword { get; set; } = "";

    [Required]
    [StrongPassword]
    public string NewPassword { get; set; } = "";
}
