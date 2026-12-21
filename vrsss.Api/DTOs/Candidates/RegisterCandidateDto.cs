using System.ComponentModel.DataAnnotations;
using vrsss.Api.Common.Validation;
using vrsss.Api.Interfaces.Forms;

namespace vrsss.Api.DTOs.Candidates;

public class RegisterCandidateDto : IBotCheckedForm
{
    [Required(ErrorMessage = "Enter your full name.")]
    [MaxLength(150)]
    public string FullName { get; set; } = "";

    [Required(ErrorMessage = "Enter your email address.")]
    [EmailAddress(ErrorMessage = "Enter a valid email address.")]
    [MaxLength(200)]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Enter your mobile number.")]
    [RegularExpression("^[6-9][0-9]{9}$", ErrorMessage = "Enter a valid 10-digit mobile number.")]
    public string MobileNumber { get; set; } = "";

    [Required(ErrorMessage = "Choose a password.")]
    [StrongPassword]
    public string Password { get; set; } = "";

    public string? BotCheck { get; set; }
}
