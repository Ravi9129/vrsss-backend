using System.ComponentModel.DataAnnotations;

namespace vrsss.Api.DTOs.Candidates;

public class CandidateLoginDto
{
    [Required(ErrorMessage = "Enter your email address.")]
    [MaxLength(200)]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Enter your password.")]
    [MaxLength(100)]
    public string Password { get; set; } = "";
}
