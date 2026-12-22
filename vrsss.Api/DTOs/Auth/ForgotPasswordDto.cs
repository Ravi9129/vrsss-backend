using System.ComponentModel.DataAnnotations;

namespace vrsss.Api.DTOs.Auth;

public class ForgotPasswordDto
{
    [Required(ErrorMessage = "Enter your email address.")]
    [EmailAddress(ErrorMessage = "Enter a valid email address.")]
    [MaxLength(200)]
    public string Email { get; set; } = "";
}
