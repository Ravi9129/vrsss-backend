using vrsss.Api.DTOs.Users;

namespace vrsss.Api.DTOs.Auth;

public class LoginUserDto
{
    public int UserId { get; set; }
    public string FullName { get; set; } = "";
    public string RoleName { get; set; } = "";
    public bool MustChangePassword { get; set; }
    public List<PageAccessDto> PageAccess { get; set; } = [];
}
