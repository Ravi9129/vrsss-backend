using System.ComponentModel.DataAnnotations;
using vrsss.Api.Common.Validation;

namespace vrsss.Api.DTOs.Auth;

public class ResetPasswordDto
{
    /// <summary>From the link in the email.</summary>
    [Required(ErrorMessage = "This link is not complete. Open it again from the email.")]
    [MaxLength(200)]
    public string Token { get; set; } = "";

    [Required(ErrorMessage = "Choose a password.")]
    [StrongPassword]
    public string NewPassword { get; set; } = "";
}
