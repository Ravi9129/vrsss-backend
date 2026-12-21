using System.ComponentModel.DataAnnotations;
using vrsss.Application.Common.Validation;

namespace vrsss.Application.DTOs.Auth;

public class RegisterDto
{
    [Required]
    [MaxLength(150)]
    public string FullName { get; set; } = "";

    [Required]
    [EmailAddress]
    [MaxLength(200)]
    public string Email { get; set; } = "";

    [Required]
    [StrongPassword]
    public string Password { get; set; } = "";

    public string? BotCheck { get; set; }
}
