using System.ComponentModel.DataAnnotations;

namespace vrsss.Application.DTOs.Auth;

public class RefreshTokenDto
{
    [Required]
    public string RefreshToken { get; set; } = "";
}
