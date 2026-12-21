namespace vrsss.Application.DTOs.Auth;

public class LoginResultDto
{
    public string Token { get; set; } = "";
    public int ExpiresIn { get; set; }
    public string RefreshToken { get; set; } = "";
    public LoginUserDto User { get; set; } = null!;
}
